using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mini_Task_Manager_App
{
    //display the process data in the ui
    public class ProcessInfo
    {
        public int Id { get; set; }
        public string ProcessName { get; set; } = string.Empty;
        public double MemoryMB { get; set; }
        public ProcessInfo BaseProcess { get; set; } = null;
    }
}
