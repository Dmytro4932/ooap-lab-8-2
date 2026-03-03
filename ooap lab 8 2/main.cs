using System;
using System.Collections.Generic;

namespace ChatMediatorApp
{
    // Mediator
    public class ChatMediator
    {
        private List<User> users = new List<User>();

        public void RegisterUser(User user)
        {
            if (!users.Contains(user))
                users.Add(user);
        }

        public void SendMessage(string message, User from, User to)
        {
            to.ReceiveMessage($"{from.Name} to {to.Name}: {message}");
        }
    }

    // User (Participant)
    public class User
    {
        public string Name { get; private set; }
        private ChatMediator mediator;

        public event EventHandler<string> MessageReceived;

        public User(string name, ChatMediator mediator)
        {
            this.Name = name;
            this.mediator = mediator;
        }

        public void SendMessage(string message, User to)
        {
            mediator.SendMessage(message, this, to);
        }

        public void ReceiveMessage(string message)
        {
            MessageReceived?.Invoke(this, message);
        }
    }
}