using System;
using System.Collections.Generic;
using System.Text;
using System.Media;

namespace CyberSecurityChatbot
{
     class ChatApp

    {
        public void PlayGreeting()
        {
            // Use the file name directly if it is in the output directory
            using (SoundPlayer player = new SoundPlayer("C:\\Users\\lwand\\source\\repos\\CyberSecurityChatbot\\CyberSecurityChatbot\\WelcomVid.wav"))
            {
                Console.WriteLine("Playing sound...");

                // Use PlaySync() in console apps to prevent the program 
                // from closing before the sound finishes.
                player.PlaySync();
            }

        }

        public void DisplayLogo()
        {
            Console.WriteLine(@"
 ____ ___  _ ____  _____ ____    ____  _     ____ _____ ____  ____  ____ _____ 
/   _\\  \///  _ \/  __//  __\  /   _\/ \ /|/  _ Y__ __Y  _ \/  _ \/  _ Y__ __\
|  /   \  / | | //|  \  |  \/|  |  /  | |_||| / \| / \ | / \|| | //| / \| / \  
|  \__ / /  | |_\\|  /_ |    /  |  \__| | ||| |-|| | | | |-||| |_\\| \_/| | |  
\____//_/   \____/\____\\_/\_\  \____/\_/ \|\_/ \| \_/ \_/ \|\____/\____/ \_/  
                                                                                   
                                                                                                                                                                          
            ");
        }

        public string GetUserName()
        {
            Console.Write("Please enter your name: ");
            string name = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(name))
            {
                Console.Write("Name cannot be empty. Please enter your name: ");
                name = Console.ReadLine();
            }
            return name;
        }

        public void WelcomeUser(string userName)
        {
            Console.WriteLine($"\nWelcome, {userName}! I'm your friendly Cyber Security Chatbot.");
            Thread.Sleep(1000);
        }

        public void StartChat(string userName)
        {
            string userInput;
            do
            {
                Console.Write("\nYou: ");
                userInput = Console.ReadLine();
                RespondToUser(userInput, userName);
            } while (!string.IsNullOrWhiteSpace(userInput));
        }

        public void RespondToUser(string input, string userName)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Chatbot: I do not understand that, could you rephrase?");
                return;
            }

            switch (input.ToLower())
            {
                case "how are you":
                    Console.WriteLine("Chatbot: I'm just a program, but I'm here to help you!");
                    break;
                case "what is your purpose":
                    Console.WriteLine("Chatbot: My purpose is to assist you with cyber security questions.");
                    break;
                case "what can i ask you about":
                    Console.WriteLine("Chatbot: You can ask me about password safety, phishing, and safe browsing.");
                    break;
                default:
                    Console.WriteLine("Chatbot: I do not understand that, could you rephrase?");
                    break;
            }
        }
    }



}

