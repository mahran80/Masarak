using System.Security.Claims;
using System.Collections.Concurrent;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Masarak.Domain.Constants;
using Masarak.Domain.Enums;
using Masarak.Infrastructure.Persistence;

namespace Masarak.API.Hubs
{
    [Authorize]
    public class LiveSessionHub : Hub
    {
        private readonly Context _db;
        private static readonly ConcurrentDictionary<string, LiveSessionRoomState> _rooms = new(StringComparer.Ordinal);
        private static readonly ConcurrentDictionary<string, ConcurrentDictionary<LiveSessionRoomState, byte>> _connectionRooms = new(StringComparer.Ordinal);
        private static long _generationCounter;

        public LiveSessionHub(Context db)
        {
            _db = db;
        }

        private static string GetRoomKey(int sessionId) => $"session:{sessionId}";

        internal static void ResetTrackerForTesting()
        {
            _connectionRooms.Clear();
            foreach (var kvp in _rooms)
            {
                if (_rooms.TryRemove(kvp.Key, out var room))
                {
                    room.ForceCloseForReset();
                }
            }
        }

        internal static LiveSessionRoomState? GetRoomStateForTesting(string roomKey)
            => _rooms.TryGetValue(roomKey, out var room) ? room : null;

        internal static long GetRoomGenerationForTesting(string roomKey)
            => _rooms.TryGetValue(roomKey, out var room) ? room.Generation : 0;

        internal static int GetRoomLockCountForTesting() => _rooms.Count;

        internal static int GetActiveSessionRoomCountForTesting() => _rooms.Count;

        internal static int GetActiveRoomCountForTesting() => _rooms.Count;

        internal static int GetRoomParticipantCountForTesting(string roomKey)
            => _rooms.TryGetValue(roomKey, out var room) ? room.Participants.Count : 0;

        public async Task JoinSession(int sessionId)
        {
            var userIdStr = Context.User?.FindFirstValue("userid")
                            ?? Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out var userId))
                throw new HubException("Invalid user identity.");

            var name = Context.User?.FindFirstValue("name") ?? Context.User?.FindFirstValue(ClaimTypes.Name);
            var role = Context.User?.FindFirstValue(ClaimTypes.Role) ?? Context.User?.FindFirstValue("role");

            if (role == AppRoles.Teacher)
            {
                if (!await IsSessionTeacherAsync(sessionId, userId))
                    throw new HubException("Forbidden: You are not assigned to teach this session.");
            }
            else if (role == AppRoles.Student)
            {
                if (!await IsStudentAuthorizedForSessionAsync(sessionId, userId))
                    throw new HubException("Forbidden: You are not enrolled in this session or lack an active subscription.");
            }
            else
            {
                throw new HubException("Forbidden: Your role is not authorized to join live classroom sessions.");
            }

            var roomKey = GetRoomKey(sessionId);

            while (true)
            {
                var room = _rooms.GetOrAdd(roomKey, key => new LiveSessionRoomState(key, Interlocked.Increment(ref _generationCounter)));
                if (!room.TryAcquire())
                {
                    _rooms.TryRemove(new KeyValuePair<string, LiveSessionRoomState>(roomKey, room));
                    continue;
                }

                bool joined = false;
                try
                {
                    bool isFirstUserConnection;
                    string transportGroup;
                    object[] existingParticipants;

                    await room.Gate.WaitAsync();
                    try
                    {
                        if (room.IsClosed)
                        {
                            _rooms.TryRemove(new KeyValuePair<string, LiveSessionRoomState>(roomKey, room));
                            continue;
                        }

                        isFirstUserConnection = room.AddParticipant(Context.ConnectionId, userIdStr!, name, role);
                        TrackConnectionRoom(Context.ConnectionId, room);
                        joined = true;
                        transportGroup = room.TransportGroupName;
                        existingParticipants = room.GetDistinctParticipantsForWire();
                    }
                    finally
                    {
                        room.Gate.Release();
                    }

                    try
                    {
                        await Groups.AddToGroupAsync(Context.ConnectionId, transportGroup);
                        await Clients.Caller.SendAsync("ExistingParticipants", existingParticipants);
                        if (isFirstUserConnection)
                        {
                            await Clients.OthersInGroup(transportGroup).SendAsync("UserJoined", new
                            {
                                Uid = userIdStr!,
                                Name = name,
                                Role = role
                            });
                        }

                        return;
                    }
                    catch
                    {
                        if (joined)
                        {
                            await RollbackJoinAsync(room, Context.ConnectionId);
                        }

                        throw;
                    }
                }
                finally
                {
                    room.ReleaseLease();
                }
            }
        }

        public async Task LeaveSession(int sessionId)
        {
            var roomKey = GetRoomKey(sessionId);
            if (!_rooms.TryGetValue(roomKey, out var room))
            {
                return;
            }

            await RemoveConnectionFromRoomAsync(room, Context.ConnectionId, removeFromSignalRGroup: true);
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            if (_connectionRooms.TryRemove(Context.ConnectionId, out var rooms))
            {
                foreach (var room in rooms.Keys)
                {
                    await RemoveConnectionFromRoomAsync(room, Context.ConnectionId, removeFromSignalRGroup: false);
                }
            }

            await base.OnDisconnectedAsync(exception);
        }

        // --- Whiteboard Sync ---
        public async Task DrawWhiteboard(int sessionId, object drawData)
        {
            var userIdStr = Context.User?.FindFirstValue("userid")
                            ?? Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out var userId))
                throw new HubException("Forbidden: Invalid user identity.");

            var role = Context.User?.FindFirstValue(ClaimTypes.Role) ?? Context.User?.FindFirstValue("role");

            var roomKey = GetRoomKey(sessionId);
            LiveSessionRoomState? room = null;
            if (_rooms.TryGetValue(roomKey, out var activeRoom) && activeRoom.TryAcquire())
            {
                room = activeRoom;
            }

            try
            {
                if (role == AppRoles.Teacher)
                {
                    if (!await IsSessionTeacherAsync(sessionId, userId))
                        throw new HubException("Forbidden: Only the assigned instructor may draw on the whiteboard.");
                }
                else if (role == AppRoles.Student)
                {
                    if (!await IsStudentAuthorizedForSessionAsync(sessionId, userId))
                        throw new HubException("Forbidden: You do not have permission to draw on the whiteboard.");
                }
                else
                {
                    throw new HubException("Forbidden: Your role is not authorized to draw on the whiteboard.");
                }

                if (room == null)
                    throw new HubException("Forbidden: You do not have permission to draw on the whiteboard.");

                string transportGroup;
                await room.Gate.WaitAsync();
                try
                {
                    if (room.IsClosed || !room.HasConnection(Context.ConnectionId))
                        throw new HubException("Forbidden: You do not have permission to draw on the whiteboard.");

                    if (role == AppRoles.Student && !room.HasWhiteboardPermission(userIdStr!))
                        throw new HubException("Forbidden: You do not have permission to draw on the whiteboard.");

                    transportGroup = room.TransportGroupName;
                }
                finally
                {
                    room.Gate.Release();
                }

                await Clients.GroupExcept(transportGroup, Context.ConnectionId)
                             .SendAsync("OnWhiteboardDraw", drawData);
            }
            finally
            {
                room?.ReleaseLease();
            }
        }

        public async Task ClearWhiteboard(int sessionId)
        {
            await ExecuteTeacherRoomOperationAsync(
                sessionId,
                "Forbidden: Only the assigned instructor may clear the whiteboard.",
                transportGroup => Clients.OthersInGroup(transportGroup).SendAsync("OnWhiteboardClear"));
        }

        public async Task ToggleWhiteboard(int sessionId, bool isActive)
        {
            await ExecuteTeacherRoomOperationAsync(
                sessionId,
                "Forbidden: Only the assigned instructor may toggle the whiteboard.",
                transportGroup => Clients.OthersInGroup(transportGroup).SendAsync("OnWhiteboardToggled", isActive),
                room =>
                {
                    if (!isActive)
                    {
                        room.ClearWhiteboardPermissions();
                    }
                });
        }

        // --- Permissions ---
        public async Task GrantWhiteboardAccess(int sessionId, string targetUserId)
        {
            await ExecuteTeacherRoomOperationAsync(
                sessionId,
                "Forbidden: Only the assigned instructor may grant whiteboard access.",
                transportGroup => Clients.Group(transportGroup).SendAsync("WhiteboardAccessGranted", targetUserId),
                room => room.GrantWhiteboardPermission(targetUserId));
        }

        public async Task RevokeWhiteboardAccess(int sessionId, string targetUserId)
        {
            await ExecuteTeacherRoomOperationAsync(
                sessionId,
                "Forbidden: Only the assigned instructor may revoke whiteboard access.",
                transportGroup => Clients.Group(transportGroup).SendAsync("WhiteboardAccessRevoked", targetUserId),
                room => room.RevokeWhiteboardPermission(targetUserId));
        }

        private async Task ExecuteTeacherRoomOperationAsync(
            int sessionId,
            string forbiddenMessage,
            Func<string, Task> broadcastAsync,
            Action<LiveSessionRoomState>? mutateUnderGate = null)
        {
            LiveSessionRoomState? room = null;
            if (_rooms.TryGetValue(GetRoomKey(sessionId), out var activeRoom) && activeRoom.TryAcquire())
            {
                room = activeRoom;
            }

            try
            {
                var userIdStr = Context.User?.FindFirstValue("userid") ?? Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!int.TryParse(userIdStr, out var userId) || !await IsSessionTeacherAsync(sessionId, userId))
                    throw new HubException(forbiddenMessage);

                if (room == null)
                    return;

                string transportGroup;
                await room.Gate.WaitAsync();
                try
                {
                    if (room.IsClosed || !room.HasConnection(Context.ConnectionId))
                        return;

                    mutateUnderGate?.Invoke(room);
                    transportGroup = room.TransportGroupName;
                }
                finally
                {
                    room.Gate.Release();
                }

                await broadcastAsync(transportGroup);
            }
            finally
            {
                room?.ReleaseLease();
            }
        }

        private static void TrackConnectionRoom(string connectionId, LiveSessionRoomState room)
        {
            var rooms = _connectionRooms.GetOrAdd(connectionId, _ => new ConcurrentDictionary<LiveSessionRoomState, byte>());
            rooms[room] = 1;
        }

        private static void UntrackConnectionRoom(string connectionId, LiveSessionRoomState room)
        {
            if (_connectionRooms.TryGetValue(connectionId, out var rooms))
            {
                rooms.TryRemove(room, out _);
                if (rooms.IsEmpty)
                {
                    _connectionRooms.TryRemove(new KeyValuePair<string, ConcurrentDictionary<LiveSessionRoomState, byte>>(connectionId, rooms));
                }
            }
        }

        private static async Task RollbackJoinAsync(LiveSessionRoomState room, string connectionId)
        {
            await room.Gate.WaitAsync();
            try
            {
                if (room.IsClosed)
                {
                    return;
                }

                room.RemoveParticipant(connectionId);
                UntrackConnectionRoom(connectionId, room);

                if (room.IsEmpty)
                {
                    room.Close();
                    _rooms.TryRemove(new KeyValuePair<string, LiveSessionRoomState>(room.RoomKey, room));
                }
            }
            finally
            {
                room.Gate.Release();
            }
        }

        private async Task RemoveConnectionFromRoomAsync(LiveSessionRoomState room, string connectionId, bool removeFromSignalRGroup)
        {
            if (!room.TryAcquire())
            {
                return;
            }

            try
            {
                string? transportGroup;
                string? departedUserId;
                bool shouldBroadcastUserLeft;

                await room.Gate.WaitAsync();
                try
                {
                    if (room.IsClosed)
                    {
                        return;
                    }

                    var (removed, userId, isLastConnectionForUser) = room.RemoveParticipant(connectionId);
                    if (!removed)
                    {
                        return;
                    }

                    UntrackConnectionRoom(connectionId, room);
                    transportGroup = room.TransportGroupName;
                    departedUserId = userId;
                    shouldBroadcastUserLeft = isLastConnectionForUser;

                    if (room.IsEmpty)
                    {
                        room.Close();
                        _rooms.TryRemove(new KeyValuePair<string, LiveSessionRoomState>(room.RoomKey, room));
                    }
                }
                finally
                {
                    room.Gate.Release();
                }

                if (removeFromSignalRGroup)
                {
                    await Groups.RemoveFromGroupAsync(connectionId, transportGroup);
                }

                if (shouldBroadcastUserLeft && !string.IsNullOrEmpty(departedUserId))
                {
                    await Clients.Group(transportGroup).SendAsync("UserLeft", departedUserId);
                }
            }
            finally
            {
                room.ReleaseLease();
            }
        }

        private bool IsTeacher()
        {
            var role = Context.User?.FindFirstValue(ClaimTypes.Role) ?? Context.User?.FindFirstValue("role");
            return role == AppRoles.Teacher;
        }

        private async Task<bool> IsSessionTeacherAsync(int sessionId, int userId)
        {
            var teacher = await _db.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);
            if (teacher == null) return false;

            return await _db.Sessions.AnyAsync(s => s.SessionId == sessionId &&
                s.TeachingAssignment != null && s.TeachingAssignment.TeacherId == teacher.TeacherId);
        }

        private async Task<bool> IsStudentAuthorizedForSessionAsync(int sessionId, int userId)
        {
            var student = await _db.Students.FirstOrDefaultAsync(st => st.UserId == userId);
            if (student == null) return false;

            var session = await _db.Sessions
                .Include(s => s.TeachingAssignment)
                .FirstOrDefaultAsync(s => s.SessionId == sessionId);
            if (session == null || session.TeachingAssignment == null) return false;

            var subjectId = session.TeachingAssignment.SubjectId;

            // 1. Mandatory Academic Assignment to specific class section
            var studentClass = await _db.StudentClasses
                .Include(sc => sc.StudentClassSubjects)
                .FirstOrDefaultAsync(sc => sc.StudentId == student.StudentId && sc.ClassId == session.ClassId && sc.IsActive);
            if (studentClass == null) return false;

            // 2. Hybrid Per-Subject check
            if (studentClass.EnrollmentType == EnrollmentType.PerSubject)
            {
                var isSubjectEnrolled = studentClass.StudentClassSubjects.Any(scs => scs.SubjectId == subjectId);
                if (!isSubjectEnrolled) return false;
            }

            // 3. Mandatory Financial Entitlement: ANY active, qualifying subscription covering subject
            var now = DateTime.UtcNow;
            return await _db.Subscriptions
                .AnyAsync(s => s.UserId == userId &&
                               s.Status == SubscriptionStatus.Active &&
                               s.StartDate <= now &&
                               s.EndDate >= now &&
                               s.Plan.IsActive &&
                               s.Plan.HasLiveClass &&
                               (s.Plan.Type == PlanType.FullCurriculum ||
                                s.Plan.Type == PlanType.Monthly ||
                                (s.Plan.Type == PlanType.PerSubject &&
                                 (!s.SubscriptionSubjects.Any() || s.SubscriptionSubjects.Any(ss => ss.SubjectId == subjectId)))));
        }
    }
}
