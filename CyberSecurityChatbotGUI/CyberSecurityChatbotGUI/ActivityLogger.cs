using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberSecurityChatbotGUI
{
    // Add this class for activity logging
    public class ActivityLogger
    {
        private List<string> activities = new List<string>();

        public void LogActivity(string activity)
        {
            activities.Add($"{DateTime.Now:yyyy-MM-dd HH:mm}: {activity}");
            // Keep only the last 10 activities
            if (activities.Count > 10)
            {
                activities.RemoveAt(0);
            }
        }

        public List<string> GetRecentActivities(int count = 5)
        {
            int start = Math.Max(0, activities.Count - count);
            return activities.Skip(start).Take(count).ToList();
        }
    }
}
