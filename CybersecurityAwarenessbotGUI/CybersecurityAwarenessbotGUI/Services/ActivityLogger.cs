using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CybersecurityAwarenessbotGUI.Services
{
    class ActivityLogger
    {
        private List<string> logEntries = new List<string>();
        private int showCount = 10;

        public void Log(string entry)
        {
            logEntries.Insert(0, $"{DateTime.Now:g} - {entry}"); // latest on top
        }

        public List<string> GetRecentActivities()
        {
            return logEntries.GetRange(0, Math.Min(showCount, logEntries.Count));
        }

        public void ShowMore()
        {
            showCount += 5;
        }
    }
}
