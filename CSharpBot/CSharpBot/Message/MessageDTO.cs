using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBot.Message
{
    public class MessageDTO
    {
        [JsonIgnore]
        public string Raw { get; set; } = string.Empty;

        [JsonProperty("type")]
        public string? Type { get; set; }

        [JsonProperty("command")]
        public string? Command { get; set; }

        [JsonProperty("matchId")]
        public string? MatchId { get; set; }

        [JsonProperty("gameId")]
        public string? GameId { get; set; }

        [JsonProperty("yourId")]
        public string? YourId { get; set; }

        [JsonProperty("otp")]
        public string? Otp { get; set; }

        [JsonProperty("wordLength")]
        public int? WordLength { get; set; }

        [JsonProperty("maxAttempts")]
        public int? MaxAttempts { get; set; }

        [JsonProperty("lastGuess")]
        public string LastGuess { get; set; } = string.Empty; 
        
        [JsonProperty("guess")]
        public string Guess { get; set; } = string.Empty;

        [JsonProperty("lastResult")]
        public List<string> LastResult { get; set; } = new();

        [JsonProperty("currentAttempt")]
        public int? CurrentAttempt { get; set; }

        [JsonProperty("ackFor")]
        public string? AckFor { get; set; }

        [JsonProperty("ackData")]
        public string? AckData { get; set; }

        [JsonProperty("result")]
        public string? Result { get; set; }

        [JsonProperty("word")]
        public string? Word { get; set; }
    }
}
