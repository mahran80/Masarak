using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Masarak.API.Hubs
{
    /// <summary>
    /// Represents a single active participant connection within a live session room generation.
    /// </summary>
    internal sealed record LiveSessionParticipant(
        string ConnectionId,
        string Uid,
        string? Name,
        string? Role);

    /// <summary>
    /// Generation-scoped state, semaphore gate, and lease lifecycle for a single live classroom room.
    /// </summary>
    internal sealed class LiveSessionRoomState
    {
        private readonly object _leaseSync = new();
        private readonly Dictionary<string, LiveSessionParticipant> _participants = new(StringComparer.Ordinal);
        private readonly HashSet<string> _whiteboardPermissions = new(StringComparer.Ordinal);
        private int _refCount;
        private bool _isClosed;
        private bool _gateDisposed;

        public LiveSessionRoomState(string roomKey, long generation)
        {
            RoomKey = roomKey;
            Generation = generation;
            TransportGroupName = $"{roomKey}:gen:{generation}";
            Gate = new SemaphoreSlim(1, 1);
        }

        public string RoomKey { get; }

        public long Generation { get; }

        /// <summary>
        /// Private, generation-specific SignalR group name used to isolate broadcasts across room recreations.
        /// </summary>
        public string TransportGroupName { get; }

        /// <summary>
        /// Serializes mutations to this room generation's membership and whiteboard permissions.
        /// </summary>
        public SemaphoreSlim Gate { get; }

        public bool IsClosed
        {
            get
            {
                lock (_leaseSync)
                {
                    return _isClosed;
                }
            }
        }

        public int RefCount
        {
            get
            {
                lock (_leaseSync)
                {
                    return _refCount;
                }
            }
        }

        /// <summary>
        /// Snapshot of active connection memberships in this room generation.
        /// </summary>
        public IReadOnlyCollection<LiveSessionParticipant> Participants
        {
            get
            {
                lock (_leaseSync)
                {
                    return _participants.Values.ToArray();
                }
            }
        }

        /// <summary>
        /// Snapshot of user IDs currently granted whiteboard drawing permission in this room generation.
        /// </summary>
        public IReadOnlyCollection<string> WhiteboardPermissions
        {
            get
            {
                lock (_leaseSync)
                {
                    return _whiteboardPermissions.ToArray();
                }
            }
        }

        /// <summary>
        /// Atomically acquires a lease on this room generation if it has not been logically closed.
        /// </summary>
        public bool TryAcquire()
        {
            lock (_leaseSync)
            {
                if (_isClosed)
                {
                    return false;
                }

                _refCount++;
                return true;
            }
        }

        /// <summary>
        /// Releases a previously acquired lease and disposes the gate once the room is closed and all leases are released.
        /// </summary>
        public void ReleaseLease()
        {
            bool shouldDisposeGate = false;
            lock (_leaseSync)
            {
                if (_refCount > 0)
                {
                    _refCount--;
                }

                if (_isClosed && _refCount == 0 && !_gateDisposed)
                {
                    _gateDisposed = true;
                    shouldDisposeGate = true;
                }
            }

            if (shouldDisposeGate)
            {
                Gate.Dispose();
            }
        }

        /// <summary>
        /// Marks this room generation as logically closed so no new leases or joins can enter it.
        /// </summary>
        public void Close()
        {
            lock (_leaseSync)
            {
                _isClosed = true;
            }
        }

        /// <summary>
        /// Forces closure and gate disposal during test-only tracker resets.
        /// </summary>
        public void ForceCloseForReset()
        {
            bool shouldDisposeGate = false;
            lock (_leaseSync)
            {
                _isClosed = true;
                _participants.Clear();
                _whiteboardPermissions.Clear();
                if (_refCount == 0 && !_gateDisposed)
                {
                    _gateDisposed = true;
                    shouldDisposeGate = true;
                }
            }

            if (shouldDisposeGate)
            {
                Gate.Dispose();
            }
        }

        /// <summary>
        /// Adds a connection to the room under <see cref="Gate"/>. Returns true if this is the user's first active connection in the room.
        /// </summary>
        public bool AddParticipant(string connectionId, string userId, string? name, string? role)
        {
            lock (_leaseSync)
            {
                bool hadUserBefore = _participants.Values.Any(p => string.Equals(p.Uid, userId, StringComparison.Ordinal));
                _participants[connectionId] = new LiveSessionParticipant(connectionId, userId, name, role);
                return !hadUserBefore;
            }
        }

        /// <summary>
        /// Removes a connection from the room under <see cref="Gate"/>.
        /// </summary>
        public (bool Removed, string? UserId, bool IsLastConnectionForUser) RemoveParticipant(string connectionId)
        {
            lock (_leaseSync)
            {
                if (!_participants.Remove(connectionId, out var removedParticipant))
                {
                    return (false, null, false);
                }

                bool stillPresent = _participants.Values.Any(p => string.Equals(p.Uid, removedParticipant.Uid, StringComparison.Ordinal));
                if (!stillPresent)
                {
                    _whiteboardPermissions.Remove(removedParticipant.Uid);
                }

                return (true, removedParticipant.Uid, !stillPresent);
            }
        }

        public bool IsEmpty
        {
            get
            {
                lock (_leaseSync)
                {
                    return _participants.Count == 0;
                }
            }
        }

        public bool HasConnection(string connectionId)
        {
            lock (_leaseSync)
            {
                return _participants.ContainsKey(connectionId);
            }
        }

        public object[] GetDistinctParticipantsForWire()
        {
            lock (_leaseSync)
            {
                return _participants.Values
                    .GroupBy(p => p.Uid, StringComparer.Ordinal)
                    .Select(g => g.First())
                    .Select(p => (object)new
                    {
                        Uid = p.Uid,
                        Name = p.Name,
                        Role = p.Role
                    })
                    .ToArray();
            }
        }

        public bool HasWhiteboardPermission(string userId)
        {
            lock (_leaseSync)
            {
                return _whiteboardPermissions.Contains(userId);
            }
        }

        public void GrantWhiteboardPermission(string userId)
        {
            lock (_leaseSync)
            {
                _whiteboardPermissions.Add(userId);
            }
        }

        public void RevokeWhiteboardPermission(string userId)
        {
            lock (_leaseSync)
            {
                _whiteboardPermissions.Remove(userId);
            }
        }

        public void ClearWhiteboardPermissions()
        {
            lock (_leaseSync)
            {
                _whiteboardPermissions.Clear();
            }
        }
    }
}
