using System.Net.WebSockets;
using System.Text.Json;
using System.Text;
using CSharpBot.Message;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System;
using CSharpBot.AI;

namespace CSharpBot
{
    class Program
    {
        private static readonly string WS_URL = "ws://localhost:2025";
        private static readonly int CONNECT_TIMEOUT = 10;
        private static readonly int RECV_TIMEOUT = 2;
        private static readonly bool KEEP_ALIVE = true;
        private static readonly bool DEBUG = true;

        private static Dictionary<string, List<string>> history = new Dictionary<string, List<string>>();

        static async Task Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            //Env.Load();
            //string? apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
            //if (string.IsNullOrEmpty(apiKey))
            //    Console.WriteLine($"[{DateTime.UtcNow:HH:mm:ss}] ⚠️ OPENAI_API_KEY was not found in the environment.");

            Console.WriteLine($"[{DateTime.UtcNow:HH:mm:ss}] ✅ Configured Wordle listener → {WS_URL}");

            try
            {
                await ConnectAndListenAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{DateTime.UtcNow:HH:mm:ss}] ❌ Exception: {ex.Message}");
            }
        }

        static async Task ConnectAndListenAsync()
        {
            using var ws = new ClientWebSocket();
            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(CONNECT_TIMEOUT));

            Console.WriteLine($"[{DateTime.UtcNow:HH:mm:ss}] 🔗 Connecting...");
            await ws.ConnectAsync(new Uri(WS_URL), cts.Token);

            Console.WriteLine($"[{DateTime.UtcNow:HH:mm:ss}] ✅ Connected.");

            var buffer = new byte[4096];
            while (ws.State == WebSocketState.Open)
            {
                try
                {
                    var result = await ReciveMessage(ws);

                    string message = result;

                    if (DEBUG)
                    {
                        Console.WriteLine($"[{DateTime.UtcNow:HH:mm:ss}] 🔹 Received: {message}");
                    }

                    await HandleMessageAsync(ws, message);
                }
                catch (TaskCanceledException)
                {
                    if (KEEP_ALIVE)
                        continue;

                    Console.WriteLine($"[{DateTime.UtcNow:HH:mm:ss}] ⏹️ No messages within {RECV_TIMEOUT}s; closing connection.");
                    break;
                }
                catch (WebSocketException ex) when (ex.WebSocketErrorCode == WebSocketError.Success)
                {
                    Console.WriteLine($"[{DateTime.UtcNow:HH:mm:ss}] 🔒 Connection closed by server (OK).");
                    break;
                }
                catch (WebSocketException ex)
                {
                    Console.WriteLine($"[{DateTime.UtcNow:HH:mm:ss}] ❌ Connection closed with error: {ex.Message}");
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[{DateTime.UtcNow:HH:mm:ss}] ⚠️ Unexpected error while listening: {ex.Message}");
                    break;
                }
            }
        }

        private static async Task<string> ReciveMessage(ClientWebSocket ws)
        {
            var buffer = new byte[4096];
            var result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
            string message = string.Empty;

            using (var ms = new MemoryStream())
            {
                ms.Write(buffer, 0, result.Count);

                // Continue reading until the message is fully received
                while (!result.EndOfMessage)
                {
                    result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
                    ms.Write(buffer, 0, result.Count);
                }

                ms.Seek(0, SeekOrigin.Begin);

                // Decode text messages
                if (result.MessageType == WebSocketMessageType.Text)
                {
                    message = Encoding.UTF8.GetString(ms.ToArray());
                    Console.WriteLine($"Received full message: {message}");
                }
            }
            return message;
        }

        static async Task HandleMessageAsync(ClientWebSocket ws, string message)
        {
            try
            {
                var msg = MessageParser.ParseMessage(message);
                string? type = msg?.Type;
                string? command = msg?.Command;
                if (type == "game result")
                {
                    var outcome = msg?.Result ?? "no outcome provided";
                    var correct_word = msg.Word;
                    Console.WriteLine($"🎯 Game result : {outcome}. Correct Word: {correct_word}");

                    ClearHistory();
                }
                else if (command == "guess")
                {
                    history[msg.LastGuess] =  msg.LastResult;
                    var guess = await MakeGuess();
                    Console.WriteLine($"[{DateTime.UtcNow:HH:mm:ss}] 🧠 Proposed guess: {guess}");

                    var response = BuildResponse(msg, guess);
                    Console.WriteLine($"[{DateTime.UtcNow:HH:mm:ss}] ⚙️ Processing message type: {type}");

                    if(response != null)
                    {
                        string json = MessageParser.SerializeMessage(response, true);
                        byte[] data = Encoding.UTF8.GetBytes(json);
                        await ws.SendAsync(data, WebSocketMessageType.Text, true, CancellationToken.None);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{DateTime.UtcNow:HH:mm:ss}] ⚠️ Failed to parse message: {ex.Message}");
                throw ex;
            }
        }

        private static MessageDTO BuildResponse(MessageDTO? msg, string? guess)
        {
            if (msg == null || msg.Command != "guess" || string.IsNullOrWhiteSpace(guess))
                return null;

            if (string.IsNullOrEmpty(msg.MatchId) ||
                string.IsNullOrEmpty(msg.GameId) ||
                string.IsNullOrEmpty(msg.Otp))
                return null;

            return new MessageDTO()
            {
                MatchId = msg.MatchId,
                GameId = msg.GameId,
                Otp = msg.Otp,
                Guess = guess,
            };
        }

        private static async Task<string> MakeGuess()
        {
            string previousGuess = string.Empty;
            foreach (var item in history) {
                var position = "[";
                foreach (var item2 in item.Value) {
                    position += $" {item2}, ";
                }
                position += "]";

                previousGuess += $"guess {item.Key}, position status {position}";
            }
            return await AIClient.AiGuessSimpleAsync(5, previousGuess);
        }

        private static void ClearHistory()
        {
            history.Clear();
        }
    }
}
