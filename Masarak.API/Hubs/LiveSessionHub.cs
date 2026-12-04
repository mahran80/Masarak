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
        // Simple in-memory tracker for active session participants
        private static readonly ConcurrentDictionary<string, List<object>> _activeSessions = new();
        // Server-side whiteboard drawing authorization grants: session:{id} -> set of granted student UserIds
        private static readonly ConcurrentDictionary<string, ConcurrentDictionary<string, byte>> _whiteboardPermissions = new();

        public LiveSessionHub(Context db)
        {
            _db = db;
        }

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
                    throw new HubException("Forbidden: Only the assigned instructor may start or teach this session.");
            }
            else if (role == AppRoles.Student)
            {
                if (!await IsStudentAuthorizedForSessionAsync(sessionId, userId))
                    throw new HubException("Forbidden: You are not authorized to join this session or lack entitlement to its subject.");
            }
            else
            {
                throw new HubException("Forbidden: Your role is not authorized to join live classroom sessions.");
            }

            var groupName = $"session:{sessionId}";

            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);

            var participant = new {
                Uid = userId.ToString(),
                Name = name,
                Role = role
            };

            // Add to tracker
            var participants = _activeSessions.GetOrAdd(groupName, _ => new List<object>());
            lock (participants)
            {
                // Remove existing if reconnecting
                participants.RemoveAll(p => ((dynamic)p).Uid == userId.ToString());
                participants.Add(participant);
            }

            // Send existing participants to the user who just joined
            await Clients.Caller.SendAsync("ExistingParticipants", participants);

            // Broadcast that a user joined to everyone else in the room
            await Clients.OthersInGroup(groupName).SendAsync("UserJoined", participant);
        }

        public async Task LeaveSession(int sessionId)
        {
            var userId = Context.User?.FindFirstValue("userid") ?? Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            var groupName = $"session:{sessionId}";

            if (_activeSessions.TryGetValue(groupName, out var participants))
            {
                lock (participants)
                {
                    participants.RemoveAll(p => ((dynamic)p).Uid == userId);
                }
            }

            if (!string.IsNullOrEmpty(userId) && _whiteboardPermissions.TryGetValue(groupName, out var perms))
            {
                perms.TryRemove(userId, out _);
            }

            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
            await Clients.Group(groupName).SendAsync("UserLeft", userId);
        }

        // --- Whiteboard Sync ---
        public async Task DrawWhiteboard(int sessionId, object drawData)
        {
            var userIdStr = Context.User?.FindFirstValue("userid")
                            ?? Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out var userId))
                throw new HubException("Forbidden: Invalid user identity.");

            var role = Context.User?.FindFirstValue(ClaimTypes.Role) ?? Context.User?.FindFirstValue("role");
            var groupName = $"session:{sessionId}";

            if (role == AppRoles.Teacher)
            {
                if (!await IsSessionTeacherAsync(sessionId, userId))
                    throw new HubException("Forbidden: Only the assigned session instructor may draw on the whiteboard.");
            }
            else if (role == AppRoles.Student)
            {
                if (!await IsStudentAuthorizedForSessionAsync(sessionId, userId))
                    throw new HubException("Forbidden: You are not enrolled or entitled to this session's subject.");

                if (!_whiteboardPermissions.TryGetValue(groupName, out var granted) || !granted.ContainsKey(userIdStr!))
                    throw new HubException("Forbidden: Student does not have explicit whiteboard drawing permission.");
            }
            else
            {
                throw new HubException("Forbidden: Your role is not authorized to draw on the whiteboard.");
            }

            await Clients.GroupExcept(groupName, Context.ConnectionId)
                         .SendAsync("OnWhiteboardDraw", drawData);
        }

        public async Task ClearWhiteboard(int sessionId)
        {
            var userIdStr = Context.User?.FindFirstValue("userid") ?? Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userIdStr, out var userId) && await IsSessionTeacherAsync(sessionId, userId))
            {
                await Clients.OthersInGroup($"session:{sessionId}").SendAsync("OnWhiteboardClear");
            }
            else
            {
                throw new HubException("Forbidden: Only the assigned session instructor may clear the whiteboard.");
            }
        }

        public async Task ToggleWhiteboard(int sessionId, bool isActive)
        {
            var userIdStr = Context.User?.FindFirstValue("userid") ?? Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userIdStr, out var userId) && await IsSessionTeacherAsync(sessionId, userId))
            {
                if (!isActive && _whiteboardPermissions.TryGetValue($"session:{sessionId}", out var perms))
                {
                    perms.Clear();
                }
                await Clients.OthersInGroup($"session:{sessionId}").SendAsync("OnWhiteboardToggled", isActive);
            }
            else
            {
                throw new HubException("Forbidden: Only the assigned session instructor may toggle the whiteboard.");
            }
        }

        // --- Permissions ---
        public async Task GrantWhiteboardAccess(int sessionId, string targetUserId)
        {
            var userIdStr = Context.User?.FindFirstValue("userid") ?? Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userIdStr, out var userId) && await IsSessionTeacherAsync(sessionId, userId))
            {
                var perms = _whiteboardPermissions.GetOrAdd($"session:{sessionId}", _ => new ConcurrentDictionary<string, byte>());
                perms[targetUserId] = 1;
                await Clients.Group($"session:{sessionId}").SendAsync("WhiteboardAccessGranted", targetUserId);
            }
            else
            {
                throw new HubException("Forbidden: Only the assigned session instructor may grant whiteboard permissions.");
            }
        }

        public async Task RevokeWhiteboardAccess(int sessionId, string targetUserId)
        {
            var userIdStr = Context.User?.FindFirstValue("userid") ?? Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userIdStr, out var userId) && await IsSessionTeacherAsync(sessionId, userId))
            {
                if (_whiteboardPermissions.TryGetValue($"session:{sessionId}", out var perms))
                {
                    perms.TryRemove(targetUserId, out _);
                }
                await Clients.Group($"session:{sessionId}").SendAsync("WhiteboardAccessRevoked", targetUserId);
            }
            else
            {
                throw new HubException("Forbidden: Only the assigned session instructor may revoke whiteboard permissions.");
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
