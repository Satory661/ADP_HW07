namespace ADP_HW07.ChatService
{
    public class ChatRoom : IMediator
    {
        private readonly HashSet<User> _users = new();

        public void Register(User user)
        {
            _users.Add(user);
            BroadcastSystem($"{user.Name} joined the chat.");
        }

        public void Unregister(User user)
        {
            if (_users.Remove(user))
                BroadcastSystem($"{user.Name} left the chat.");
        }

        public void Send(string message, User from)
        {
            if (!_users.Contains(from)) throw new InvalidOperationException("User is not in the chat.");
            foreach (var u in _users)
                if (!ReferenceEquals(u, from))
                    u.Receive(message, from.Name);
        }

        public void SendPrivate(string message, User from, User to)
        {
            if (!_users.Contains(from) || !_users.Contains(to)) throw new InvalidOperationException("Sender or recipient is not in the chat.");
            to.Receive($"[PM] {message}", from.Name);
        }

        private void BroadcastSystem(string msg)
        {
            foreach (var u in _users) u.ReceiveSystem(msg);
        }
    }
}