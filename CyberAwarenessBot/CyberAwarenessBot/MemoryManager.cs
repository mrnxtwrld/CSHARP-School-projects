using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberAwarenessBot
{
    class MemoryManager
    {
        private string userName;
        private string userInterest;

        public void StoreName(string name)
        {
            userName = name;
        }

        public string GeneratePersonalisedResponse(string input)
        {
            if (input.Contains("interested in"))
            {
                userInterest = input.Split("interested in")[1].Trim();
                return $"Great! I'll remember that you're interested in {userInterest}. It's a crucial topic.";
            }

            if (!string.IsNullOrEmpty(userInterest) && input.Contains("privacy") || input.Contains("tips"))
            {
                return $"As someone interested in {userInterest}, you might want to explore your account privacy settings and review app permissions.";
            }

            return null;
        }
    }
}
