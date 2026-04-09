using System;
using System.Threading;
using System.Media;

namespace CyberSecurityChatbot
{
    class Program
    {
        static void Main(string[] args)
        {   
            ChatApp app = new ChatApp();
            app.PlayGreeting();
            app.DisplayLogo();
            string userName = app.GetUserName();
            app.WelcomeUser(userName);
            app.StartChat(userName);

        }


    }
}
