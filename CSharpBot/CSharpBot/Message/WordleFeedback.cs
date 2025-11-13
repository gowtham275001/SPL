using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBot.Message
{
    public static class WordleFeedback
    {
        public static string MapFeedbackToken(string token)
        {
            string cleaned = token.Trim().ToLower();
            return cleaned switch
            {
                "correct" or "green" or "g" => "c",
                "present" or "yellow" or "y" => "p",
                "absent" or "gray" or "grey" or "a" => "a",
                _ => "?"
            };
        }
    }
}
