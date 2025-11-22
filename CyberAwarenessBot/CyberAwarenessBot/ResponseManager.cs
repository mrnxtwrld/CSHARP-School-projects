using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberAwarenessBot
{
    class ResponseManager
    {
        private readonly Dictionary<string, List<string>> keywordResponses;

        public ResponseManager()
        {
            keywordResponses = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
            {
                { "password", new List<string> {
                    "Use strong, unique passwords for every account.",
                    "Avoid using personal information in passwords.",
                    "Consider using a password manager to generate secure passwords."
                }},
                { "scam", new List<string> {
                    "Never share personal info via email or unknown links.",
                    "Watch out for messages that pressure you to act quickly.",
                    "Verify suspicious messages by contacting the source directly."
                }},
                { "privacy", new List<string> {
                    "Adjust your social media privacy settings regularly.",
                    "Avoid sharing sensitive data online.",
                    "Use encrypted messaging apps for private conversations."
                }},
                { "phishing", new List<string> {
                    "Don’t click on suspicious links or attachments.",
                    "Check the sender's email for typos or strange formatting.",
                    "Legit companies won’t ask for your password via email."
                }},
            };
        }

        public string GetKeywordResponse(string input)
        {
            foreach (var keyword in keywordResponses.Keys)
            {
                if (input.Contains(keyword))
                {
                    List<string> responses = keywordResponses[keyword];
                    Random rnd = new Random();
                    return responses[rnd.Next(responses.Count)];
                }
            }
            return null;
        }
    }
}
/*Online site
        Title: C# Dictionary
Author: GeeksforGeeks
Date: 2025
URL: https://www.geeksforgeeks.org/c-sharp-dictionary-with-examples/
Accessed: 21 May 2025.*/