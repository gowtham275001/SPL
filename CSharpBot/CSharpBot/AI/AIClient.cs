using OpenAI.Chat;
using OpenAI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CSharpBot.AI
{
    public static class AIClient
    {
        private static OpenAIClient? _client;
        private static readonly string Model = "gpt-5-nano";

        public static ChatClient? OpenAIChatClient => GetClient()?.GetChatClient(Model);

        static AIClient()
        {
            GetClient();
        }

        private static OpenAIClient? GetClient()
        {
            if (_client != null) return _client;

            var key = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
            //var key = "";
            if (string.IsNullOrEmpty(key))
            {
                Console.WriteLine($"[{DateTime.UtcNow:HH:mm:ss}] ⚠️ OPENAI_API_KEY not set.");
                return null;
            }

            _client = new OpenAIClient(key);
            return _client;
        }

        public static async Task<string> GenerateGuessAsync(string prompt)
        {
            var client = GetClient();
            if (client == null) return string.Empty;

            var chat = new ChatMessage[]
                {
                    new SystemChatMessage("You are a Wordle solver."),
                    new UserChatMessage(prompt)
                };

            var chatOptions = new ChatCompletionOptions()
            {
                Temperature = 0.5f,
                MaxOutputTokenCount = 10
            };

            try
            {
                var response = await OpenAIChatClient.CompleteChatAsync(chat,chatOptions);
                var text = response?.Value?.Content[0]?.Text ?? "";
                Console.WriteLine($"[{DateTime.UtcNow:HH:mm:ss}] 💬 AI Guess: {text}");
                return text.Trim();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{DateTime.UtcNow:HH:mm:ss}] ⚠️ AI error: {ex.Message}");
                return "";
            }
        }



        public static async Task<string?> AiGuessSimpleAsync(int length, string previousGuesses )
        {
            var client = GetClient();
            if (client == null)
                return null;

            string systemPrompt = "You are playing a word guessing game.";
            previousGuesses = string.IsNullOrEmpty(previousGuesses) ? "None" : previousGuesses;
            string userPrompt = $"Return only one lowercase {length}-letter guess. Previous guesses {previousGuesses}";

            var chat = new ChatMessage[]
                {
                    new SystemChatMessage(systemPrompt),
                    new UserChatMessage(userPrompt)
                };

            var chatOptions = new ChatCompletionOptions()
            {
                Temperature = 1,
                MaxOutputTokenCount = 10
            };

            try
            {
                var response = await OpenAIChatClient.CompleteChatAsync(chat);
                var rawText = response?.Value?.Content[0]?.Text ?? "";
                if (string.IsNullOrEmpty(rawText))
                {
                    Console.WriteLine($"[{Timestamp()}] ⚠️ AI response was empty; using fallback.");
                    return null;
                }

                string guess = rawText.Split(' ')[0].ToLowerInvariant();
                return guess;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{Timestamp()}] ⚠️ AI guess failed: {ex.Message}");
                return null;
            }
        }

        private static string Timestamp()
        {
            return DateTime.Now.ToString("HH:mm:ss");
        }
    }

}
