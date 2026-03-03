using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ChatMediatorApp
{
    public partial class MainForm : Form
    {
        private ChatMediator mediator;
        private List<User> users;

        public MainForm()
        {
            InitializeComponent();
            SetupChat();
        }

        private void SetupChat()
        {
            mediator = new ChatMediator();
            users = new List<User>
            {
                new User("Alice", mediator),
                new User("Bob", mediator),
                new User("Charlie", mediator)
            };

            mediator.RegisterUser(users[0]);
            mediator.RegisterUser(users[1]);
            mediator.RegisterUser(users[2]);

            // Додаємо користувачів в ComboBox
            comboBoxFrom.Items.AddRange(new object[] { "Alice", "Bob", "Charlie" });
            comboBoxTo.Items.AddRange(new object[] { "Alice", "Bob", "Charlie" });

            comboBoxFrom.SelectedIndex = 0;
            comboBoxTo.SelectedIndex = 1;

            // Підписка на подію отримання повідомлень
            foreach (var user in users)
            {
                user.MessageReceived += User_MessageReceived;
            }
        }

        private void User_MessageReceived(object sender, string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => textBoxChat.AppendText(message + Environment.NewLine)));
            }
            else
            {
                textBoxChat.AppendText(message + Environment.NewLine);
            }
        }

        private void buttonSend_Click(object sender, EventArgs e)
        {
            string fromName = comboBoxFrom.SelectedItem.ToString();
            string toName = comboBoxTo.SelectedItem.ToString();
            string message = textBoxMessage.Text.Trim();

            if (string.IsNullOrEmpty(message))
                return;

            User fromUser = users.Find(u => u.Name == fromName);
            User toUser = users.Find(u => u.Name == toName);

            if (fromUser != null && toUser != null)
            {
                fromUser.SendMessage(message, toUser);
                textBoxMessage.Clear();
            }
        }
    }
}