using Cosmos.Core.Memory;
using Cosmos.System.FileSystem;
using Moonlit.Graphics;
using Moonlit.System;
using System;
using System.IO;
using Sys = Cosmos.System;

namespace Moonlit
{
    public class Kernel : Sys.Kernel
    {
        public static DateTime BootTime = DateTime.Now;
        public static string Version  = "1.0.0";
        public static string Edition  = "Moonlit Developer";
        public static string Path = @"0:\\";
        public static CosmosVFS fs;
        public static bool RunGui;
        int lastHeapCollect;
        protected override void BeforeRun()
        {
            Console.SetWindowSize(90, 30);
            Console.OutputEncoding = Cosmos.System.ExtendedASCII.CosmosEncodingProvider.Instance.GetEncoding(437);
            fs = new Cosmos.System.FileSystem.CosmosVFS();
            Cosmos.System.FileSystem.VFS.VFSManager.RegisterVFS(fs);
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("Booting Moonlit... " + Version);
            WriteMessage.WriteOK("Loading Kernel");
            WriteMessage.WriteOK("Boot");
            Console.ForegroundColor = ConsoleColor.White;
        }

        protected override void Run()
        {
            if (!RunGui)
            {
                Console.Write(Path + ">");
                var command = Console.ReadLine();
                System.ConsoleCommands.RunCommand(command);
                Console.ForegroundColor = ConsoleColor.White;
            }
            else
            {
                GUI.Update();
            }
            if (lastHeapCollect >= 20)
            {
                Heap.Collect();
                lastHeapCollect = 20;
            }
            else
                lastHeapCollect++;
        }
    }
}
