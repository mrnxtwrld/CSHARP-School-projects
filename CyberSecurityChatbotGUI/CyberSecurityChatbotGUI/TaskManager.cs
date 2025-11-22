using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberSecurityChatbotGUI
{
    public class CyberSecurityTask
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime? ReminderDate { get; set; }
        public bool IsCompleted { get; set; }
    }
    public class TaskManager
    {
        private List<CyberSecurityTask> tasks = new List<CyberSecurityTask>();

        public void AddTask(string title, string description, DateTime? reminderDate = null)
        {
            tasks.Add(new CyberSecurityTask
            {
                Title = title,
                Description = description,
                ReminderDate = reminderDate,
                IsCompleted = false
            });
        }

        public List<CyberSecurityTask> GetTasks() => tasks;

        public void MarkTaskComplete(int index)
        {
            if (index >= 0 && index < tasks.Count)
            {
                tasks[index].IsCompleted = true;
            }
        }

        public void DeleteTask(int index)
        {
            if (index >= 0 && index < tasks.Count)
            {
                tasks.RemoveAt(index);
            }
        }

        public List<CyberSecurityTask> GetPendingReminders()
        {
            return tasks.Where(t => t.ReminderDate.HasValue &&
                                   t.ReminderDate.Value.Date == DateTime.Now.Date &&
                                   !t.IsCompleted).ToList();
        }
    }
}
