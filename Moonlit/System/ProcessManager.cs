using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Moonlit.System
{
    public static class ProcessManager
    {
        public static List<Process> ProcessList = new List<Process>();

        public static void Update()
        {
            foreach (Process process in ProcessList)
            {
                process.Run();
            }
        }

        public static void Start(Process process)
        {
            ProcessList.Add(process);
            process.Start();
        }

        public static void Stop(Process process)
        {
            ProcessList.Remove(process);
        }

        // Make this method static and remove virtual keyword
        public static void Stop1(Process process)
        {
            ProcessList.Remove(process);
        }
    }

}

