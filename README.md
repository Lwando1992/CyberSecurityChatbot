# CyberSecurityChataBot

The Cyber Security Chatbot Application is designed to assist users with inquiries related to cyber security. The application is structured into several classes, primarily ChatApp, Program, and Form1, each serving distinct roles in the overall functionality.

Initialization: The Program class serves as the entry point of the application. It initializes the graphical user interface (GUI) by enabling visual styles and setting up the main chat application instance. Upon execution, it plays a greeting sound, displays a logo, prompts the user for their name, and welcomes them.

## User Interaction
The ChatApp class manages the core functionalities of the chatbot. It contains a dictionary, keywordResponses, which maps specific keywords (e.g., "password", "privacy", "phishing") to a list of relevant responses. The StartChat method initiates a loop where the user can input queries, and the chatbot responds based on the input.

## Response Mechanism
The RespondToUser method processes user input. If the input matches a keyword in the dictionary, a random response is selected and displayed. If the input does not match any keywords, the chatbot provides predefined responses or prompts the user to rephrase their question.

## Graphical User Interface
The Form1 class defines the GUI components, including a text box for user input, a button to send messages, and a list box to display chat history. The SendButton_Click event handler captures user input, adds it to the chat history, and is intended to invoke the chatbot's response logic.

## User Interest Storage
The application also allows users to express interests, which can be stored for future reference, enhancing the personalized experience.

In summary, the Cyber Security Chatbot Application effectively combines user interaction, response generation, and a user-friendly interface to provide assistance on cyber security topics, making it a valuable tool for users seeking guidance in this domain.
