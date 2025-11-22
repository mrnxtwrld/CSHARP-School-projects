using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CybersecurityAwarenessbotGUI.Services
{
    class NLPProcessor
    {
        
        private Dictionary<string, string> responseMap;

        public NLPProcessor()
        {
            responseMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                // Keywords and common questions
                { "phishing", "Phishing is when someone tries to trick you into giving up personal info by pretending to be someone else." },
                { "password", "Always use a strong and unique password. Avoid using '123456' or 'password'." },
                { "firewall", "A firewall protects your system by blocking unauthorized access." },
                { "antivirus", "Antivirus software helps detect and remove malware." },
                { "vpn", "A VPN encrypts your internet connection and helps protect your privacy online." },
                { "two factor", "Two-factor authentication adds an extra layer of security." },
                { "social engineering", "Social engineering involves manipulating people to reveal confidential info." },
                { "malware", "Malware is software designed to harm or exploit devices." },
                { "hello", "Hi there! How can I assist you with cybersecurity today?" },
                { "hi", "Hello! Need help with something specific?" }
            };
        }

        public string GetResponse(string input)
        {
            input = input.ToLower();

            foreach (var keyword in responseMap.Keys)
            {
                if (input.Contains(keyword))
                {
                    return responseMap[keyword];
                }
            }

            return "I'm not sure how to answer that. Try asking about phishing, passwords, malware, etc.";
        }
    }
}

