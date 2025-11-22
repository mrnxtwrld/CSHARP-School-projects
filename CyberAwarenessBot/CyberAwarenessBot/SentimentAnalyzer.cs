using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberAwarenessBot
{
    class SentimentAnalyzer
    {
        public string AnalyzeSentiment(string input)
        {
            if (input.Contains("worried") || input.Contains("scared") || input.Contains("anxious"))
                return "It's completely understandable to feel that way. Cyber threats can be scary. I'm here to help.";
            else if (input.Contains("curious") || input.Contains("interested"))
                return "Curiosity is great! Let's explore how to protect yourself online.";
            else if (input.Contains("frustrated") || input.Contains("annoyed"))
                return "I get that this can be frustrating. Cybersecurity can be complex, but you're doing great!";
            return null;
        }
    }
}
