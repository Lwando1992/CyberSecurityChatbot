This application serves as a conversational agent, designed to assist users with inquiries related to cyber security. The following sections will delve into the key concepts, code structure, and practical examples that illustrate the functionality of this chatbot.

Key Concepts
The Cyber Security Chatbot application is structured around several core functionalities:

Greeting and User Interaction: The application begins by greeting the user with a sound and a visual logo, enhancing the user experience.
User Input Handling: It prompts the user for their name and ensures that valid input is received.
Conversational Logic: The chatbot responds to user queries based on predefined responses, demonstrating basic natural language processing capabilities.
Looping Interaction: The application allows for continuous interaction until the user decides to exit by providing an empty input.
Code Structure
The code is organized into two primary classes: ChatApp and Program. The ChatApp class encapsulates the functionalities of the chatbot, while the Program class serves as the entry point for the application. Below is a breakdown of the key components within the ChatApp class:

PlayGreeting: Plays a welcome sound to the user.
DisplayLogo: Outputs a stylized logo to the console.
GetUserName: Prompts the user for their name and validates the input.
WelcomeUser: Welcomes the user by name.
StartChat: Initiates the chat loop, allowing the user to input queries.
RespondToUser: Processes user input and provides appropriate responses.
Code Examples
Here is a detailed examination of the code segments:

1. Greeting and Logo Display
language-csharp
 Copy code
public void PlayGreeting()
{
    using (SoundPlayer player = new SoundPlayer("C:\\Users\\lwand\\source\\repos\\CyberSecurityChatbot\\CyberSecurityChatbot\\WelcomVid.wav"))
    {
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
In the above code, the PlayGreeting method utilizes the SoundPlayer class to play a welcome sound file, ensuring that the application does not terminate before the sound finishes by using PlaySync(). The DisplayLogo method outputs a stylized ASCII logo to the console, enhancing the visual appeal of the application.

2. User Interaction
language-csharp
 Copy code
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
The GetUserName method prompts the user for their name and ensures that the input is not empty or whitespace. The WelcomeUser method then greets the user by name, creating a personalized experience.

3. Chat Functionality
language-csharp
 Copy code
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
The StartChat method initiates a loop where the user can input queries. The RespondToUser method processes the input and provides responses based on predefined cases, demonstrating basic conversational capabilities.
