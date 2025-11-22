using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CybersecurityAwarenessbotGUI.Models;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace CybersecurityAwarenessbotGUI.Services
{
   class TaskManager
    {
        public List<TaskItem> Tasks { get; private set; }

    public TaskManager()
    {
        Tasks = new List<TaskItem>();
    }

    public void AddTask(TaskItem task)
    {
        Tasks.Add(task);
    }

    public void MarkAsCompleted(TaskItem task)
    {
        task.IsCompleted = true;
    }

    public void DeleteTask(TaskItem task)
    {
        Tasks.Remove(task);
    }
}
}
