using System;
using System.ClientModel;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Import the OpenAI.Chat namespace, to use the OpenAI API.
using OpenAI.Chat;

namespace World_Of_Zuul___Base_Code.Game {
    // Singleton class to handle communication between the AI library and the program itself.
    internal class AIManager {
        // Variable to hold the single instance of the class.
        private static AIManager? _instance = null;
        // Variable to hold the OpenAI.Chat.ChatClient object, which is used to communicate with the OpenAI API.
        ChatClient client;
        // Add cache dictionary to store responses
        private Dictionary<string, string> responseCache = new Dictionary<string, string>();
        // Private constructor, to prevent instantiation from outside the class.
        private AIManager() {
            // Get the API key from the environment variables.
            string? apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
            if (apiKey == null) {
                // If the API key is not found, print a warning message and return.
                throw new Exception("API key not found. Please set the OPENAI_API_KEY environment variable.");
            }

            // Initialize the OpenAI API with the API key.
            client = new(model: "gpt-4o-mini", apiKey: Environment.GetEnvironmentVariable("OPENAI_API_KEY"));
        }

        // Method to get the AIManager, as an alternative to the constructor.
        public static AIManager GetInstance() {
            if (_instance == null) {
                _instance = new AIManager();
            }

            return _instance;
        }

        // Use AI to generate some text, from a specific prompt.
        public string Generate(string prompt) {
            if (client == null) {
                return "AIManager not initialized. PROMPT: " + prompt;
            }

            GenerateStream(prompt).Wait();
            return "";

            // Generate the text using the OpenAI API.
            // ChatCompletion completion = client.CompleteChat(prompt);
            // return completion.Content[0].Text;
        }

        public async Task GenerateStream(string prompt) {
            if (client == null) {
                Console.WriteLine("AIManager not initialized. PROMPT: " + prompt);
                return;
            }

            // Check if response is in cache
            if (responseCache.ContainsKey(prompt)) {
                foreach (char c in responseCache[prompt]) {
                    Console.Write(c);
                    await Task.Delay(5);
                }
                Console.WriteLine();
                return;
            }

            StringBuilder responseBuilder = new StringBuilder();
            AsyncCollectionResult<StreamingChatCompletionUpdate> completionUpdates = client.CompleteChatStreamingAsync(prompt);
            
            await foreach (StreamingChatCompletionUpdate update in completionUpdates) {
                if (update.ContentUpdate.Count > 0) {
                    foreach (char c in update.ContentUpdate[0].Text) {
                        Console.Write(c);
                        responseBuilder.Append(c);
                        await Task.Delay(15);
                    }
                }
            }   

            // Store the complete response in cache
            responseCache[prompt] = responseBuilder.ToString();
            Console.WriteLine();
        }
    }
}
