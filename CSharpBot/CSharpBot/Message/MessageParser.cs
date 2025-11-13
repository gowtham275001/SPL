using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CSharpBot.Message
{
    public static class MessageParser
    {
        /// <summary>
        /// Deserialize JSON text into a ParsedMessage, normalizing lastResult tokens.
        /// Returns null if input is invalid or not JSON.
        /// </summary>
        public static MessageDTO? ParseMessage(string text)
        {
            try
            {
                var jsonObj = JsonConvert.DeserializeObject<JObject>(text);
                if (jsonObj == null)
                    return null;

                var parsed = jsonObj.ToObject<MessageDTO>() ?? new MessageDTO();
                parsed.Raw = text;

                // Normalize lastResult if present
                if (jsonObj.TryGetValue("lastResult", out var lr) && lr is JArray arr)
                {
                    parsed.LastResult.Clear();
                    foreach (var token in arr)
                    {
                        string? mapped = MapWordleFeedbackToken(token?.ToString());
                        if (mapped != null)
                            parsed.LastResult.Add(mapped);
                    }
                }

                return parsed;
            }
            catch (JsonReaderException)
            {
                // Not valid JSON
                return null;
            }
            catch (Exception)
            {
                // Unexpected structure
                return null;
            }
        }

        /// <summary>
        /// Serialize ParsedMessage into a JSON string (useful for outgoing messages).
        /// </summary>
        public static string SerializeMessage(MessageDTO message, bool indented = false)
        {
            var settings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            };

            return JsonConvert.SerializeObject(message, indented ? Formatting.Indented : Formatting.None, settings);
        }

        /// <summary>
        /// Normalize Wordle feedback tokens:
        ///  "correct", "green", "g" → "correct"
        ///  "present", "yellow", "y" → "present"
        ///  otherwise → "absent"
        /// </summary>
        private static string MapWordleFeedbackToken(string? token)
        {
            string cleaned = (token ?? "").Trim().ToLowerInvariant();
            if (cleaned == "correct" || cleaned == "green" || cleaned == "g")
                return "correct";
            if (cleaned == "present" || cleaned == "yellow" || cleaned == "y")
                return "present";
            return "absent";
        }

    }
}
