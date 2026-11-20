using System.Security.Claims;
using System.Collections.Concurrent;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Masarak.Domain.Constants;
using Masarak.Domain.Entities;
using Masarak.Domain.Enums;
using Masarak.Infrastructure.Persistence;

namespace Masarak.API.Hubs
{
    [Authorize]
    public class LiveSessionHub : Hub
    {
        private readonly Context _db;

        // In-memory tracker for active session participants
        private static readonly ConcurrentDictionary<string, List<object>> _activeSessions = new();
        // In-memory tracker for granted student whiteboard permissions (Key: groupName, Value: set of student userIds)
        private static readonly ConcurrentDictionary<string, HashSet<string>> _whiteboardPermissions = new();

        public LiveSessionHub(Context db)
        {
            _db = db;
        }

        public async Task JoinSession(int sessionId)
        {
            var userIdClaim = Context.User?.FindFirstValue("userid")
                ?? Context.User?.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? Context.User?.FindFirstValue(ClaimTypes.Sid);

            if (!int.TryParse(userIdClaim, out var userId))
            {
                throw new HubException("Invalid or missing user identity.");
            }

            var name = Context.User?.FindFirstValue("name") ?? Context.User?.FindFirstValue(ClaimTypes.Name) ?? "User";
            var role = Context.User?.FindFirstValue(ClaimTypes.Role) ?? Context.User?.FindFirstValue("role");

            // SEC-01C: Enforce session-scoped authorization
            var session = await _db.Sessions
                .Include(s => s.TeachingAssignment)
                    .ThenInclude(ta => ta.Teacher)
                .FirstOrDefaultAsync(s => s.SessionId == sessionId);

            if (session == null)
            {
                throw new HubException("Session not found.");
            }

            if (role == AppRoles.Admin)
            {
                // Admin permitted as supervisor/auditor
            }
            else if (role == AppRoles.Teacher)
            {
                var teacher = await _db.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);
                var isAssignedTeacher = teacher != null &&
                    session.TeachingAssignment != null &&
                    session.TeachingAssignment.TeacherId == teacher.TeacherId;

                if (!isAssignedTeacher)
                {
                    throw new HubException("Forbidden: You are not assigned to instruct this live session.");
                }
            }
            else if (role == AppRoles.Student)
            {
                var isEnrolled = await IsStudentEnrolledInSessionAsync(sessionId, userId);
                if (!isEnrolled)
                {
                    throw new HubException("Forbidden: You are not enrolled in the class or subject for this session.");
                }
            }
            else
            {
                throw new HubException("Forbidden: Unauthorized role to join live session.");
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
            var userId = Context.User?.FindFirstValue("userid")
                ?? Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return;

            var groupName = $"session:{sessionId}";
            bool wasParticipant = false;

            if (_activeSessions.TryGetValue(groupName, out var participants))
            {
                lock (participants)
                {
                    int removed = participants.RemoveAll(p => ((dynamic)p).Uid == userId);
                    wasParticipant = removed > 0;
                }
            }

            if (wasParticipant)
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
                await Clients.Group(groupName).SendAsync("UserLeft", userId);
            }
        }

        // --- Whiteboard Sync ---
        public async Task DrawWhiteboard(int sessionId, object drawData)
        {
            var userIdStr = Context.User?.FindFirstValue("userid")
                ?? Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out var userId))
                throw new HubException("Invalid user identity.");

            var isTeacher = await IsSessionTeacherAsync(sessionId, userId);
            var hasAccess = isTeacher;

            if (!hasAccess)
            {
                bool isGranted = false;
                if (_whiteboardPermissions.TryGetValue($"session:{sessionId}", out var perms))
                {
                    lock (perms) { isGranted = perms.Contains(userId.ToString()); }
                }

                if (isGranted)
                {
                    hasAccess = await IsStudentEnrolledInSessionAsync(sessionId, userId);
                }
            }

            if (!hasAccess)
            {
                throw new HubException("Forbidden: You do not have permission to draw on the whiteboard.");
            }

            // Broadcast drawing action to others (exclude sender to prevent double drawing)
            await Clients.GroupExcept($"session:{sessionId}", Context.ConnectionId)
                         .SendAsync("OnWhiteboardDraw", drawData);
        }

        public async Task ClearWhiteboard(int sessionId)
        {
            var userIdStr = Context.User?.FindFirstValue("userid")
                ?? Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out var userId) || !await IsSessionTeacherAsync(sessionId, userId))
            {
                throw new HubException("Forbidden: Only the assigned instructor may clear the whiteboard.");
            }

            await Clients.OthersInGroup($"session:{sessionId}")
                         .SendAsync("OnWhiteboardClear");
        }

        public async Task ToggleWhiteboard(int sessionId, bool isActive)
        {
            var userIdStr = Context.User?.FindFirstValue("userid")
                ?? Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out var userId) || !await IsSessionTeacherAsync(sessionId, userId))
            {
                throw new HubException("Forbidden: Only the assigned instructor may toggle the whiteboard.");
            }

            await Clients.OthersInGroup($"session:{sessionId}")
                         .SendAsync("OnWhiteboardToggled", isActive);
        }

        // --- Permissions ---
        public async Task GrantWhiteboardAccess(int sessionId, string targetUserId)
        {
            var userIdStr = Context.User?.FindFirstValue("userid")
                ?? Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out var userId) || !await IsSessionTeacherAsync(sessionId, userId))
            {
                throw new HubException("Forbidden: Only the assigned instructor may grant whiteboard access.");
            }

            var perms = _whiteboardPermissions.GetOrAdd($"session:{sessionId}", _ => new HashSet<string>());
            lock (perms) { perms.Add(targetUserId); }

            await Clients.Group($"session:{sessionId}").SendAsync("WhiteboardAccessGranted", targetUserId);
        }

        public async Task RevokeWhiteboardAccess(int sessionId, string targetUserId)
        {
            var userIdStr = Context.User?.FindFirstValue("userid")
                ?? Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out var userId) || !await IsSessionTeacherAsync(sessionId, userId))
            {
                throw new HubException("Forbidden: Only the assigned instructor may revoke whiteboard access.");
            }

            var perms = _whiteboardPermissions.GetOrAdd($"session:{sessionId}", _ => new HashSet<string>());
            lock (perms) { perms.Remove(targetUserId); }

            await Clients.Group($"session:{sessionId}").SendAsync("WhiteboardAccessRevoked", targetUserId);
        }

        private async Task<bool> IsSessionTeacherAsync(int sessionId, int userId)
        {
            var role = Context.User?.FindFirstValue(ClaimTypes.Role) ?? Context.User?.FindFirstValue("role");
            if (role != AppRoles.Teacher) return false;

            var teacher = await _db.Teachers.FirstOrDefaultAsync(t => t.UserId == userId);
            if (teacher == null) return false;

            return await _db.Sessions.AnyAsync(s => s.SessionId == sessionId &&
                s.TeachingAssignment != null && s.TeachingAssignment.TeacherId == teacher.TeacherId);
        }

        private async Task<bool> IsStudentEnrolledInSessionAsync(int sessionId, int userId)
        {
            var student = await _db.Students.FirstOrDefaultAsync(st => st.UserId == userId);
            if (student == null) return false;

            var session = await _db.Sessions
                .Include(s => s.TeachingAssignment)
                .FirstOrDefaultAsync(s => s.SessionId == sessionId);
            if (session == null) return false;

            var isEnrolled = await _db.StudentClasses
                .AnyAsync(sc => sc.StudentId == student.StudentId && sc.ClassId == session.ClassId && sc.IsActive);

            if (!isEnrolled && session.TeachingAssignment != null)
            {
                isEnrolled = await _db.Subscriptions
                    .AnyAsync(sub => sub.UserId == userId &&
                                     sub.Status == SubscriptionStatus.Active &&
                                     sub.EndDate >= DateTime.UtcNow &&
                                     sub.SubscriptionSubjects.Any(ss => ss.SubjectId == session.TeachingAssignment.SubjectId));
            }

            return isEnrolled;
        }
    }
}
