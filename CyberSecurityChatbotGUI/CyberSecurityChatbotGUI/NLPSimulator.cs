using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberSecurityChatbotGUI
{
    // Add this class for NLP simulation
    public class NLPSimulator
    {
        public (string intent, Dictionary<string, string> entities) ProcessInput(string input)
        {
            input = input.ToLower();
            var entities = new Dictionary<string, string>();

            // Task related intents
            if (input.Contains("add task") || input.Contains("create task") ||
                input.Contains("new task") || input.Contains("set task"))
            {
                entities = ExtractTaskDetails(input);
                return ("add_task", entities);
            }

            // Reminder related intents
            if (input.Contains("remind me") || input.Contains("set reminder") ||
                input.Contains("alert me"))
            {
                entities = ExtractReminderDetails(input);
                return ("set_reminder", entities);
            }

            // Quiz related intents
            if (input.Contains("start quiz") || input.Contains("take test") ||
                input.Contains("cybersecurity quiz") || input.Contains("play game"))
            {
                return ("start_quiz", entities);
            }

            // Activity log intents
            if (input.Contains("activity log") || input.Contains("what have you done") ||
                input.Contains("show history") || input.Contains("recent actions"))
            {
                return ("show_activity", entities);
            }

            // Default to general chat if no specific intent found
            return ("general_chat", entities);
        }

        private Dictionary<string, string> ExtractTaskDetails(string input)
        {
            var details = new Dictionary<string, string>();

            // Extract task title (simplified)
            int start = input.IndexOf("to ") + 3;
            if (start >= 3)
            {
                details["title"] = input.Substring(start).TrimEnd('.', '?', '!');
                details["description"] = $"Complete the task: {details["title"]}";
            }

            return details;
        }

        private Dictionary<string, string> ExtractReminderDetails(string input)
        {
            var details = new Dictionary<string, string>();

            // Extract time references (simplified)
            if (input.Contains("tomorrow"))
            {
                details["reminder_date"] = DateTime.Now.AddDays(1).ToShortDateString();
            }
            else if (input.Contains("in ") && input.Contains("day"))
            {
                int daysIndex = input.IndexOf("in ") + 3;
                if (daysIndex < input.Length && char.IsDigit(input[daysIndex]))
                {
                    int days = int.Parse(input.Substring(daysIndex, 1));
                    details["reminder_date"] = DateTime.Now.AddDays(days).ToShortDateString();
                }
            }

            // Extract reminder text
            int remindIndex = input.IndexOf("to ");
            if (remindIndex > 0)
            {
                details["title"] = input.Substring(remindIndex + 3).TrimEnd('.', '?', '!');
                details["description"] = $"Reminder: {details["title"]}";
            }

            return details;
        }
    }
}
