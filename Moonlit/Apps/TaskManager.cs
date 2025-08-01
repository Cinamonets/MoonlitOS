using Cosmos.Core;
using Cosmos.System.FileSystem.VFS;
using Moonlit.Graphics;
using Moonlit.System;
using System;

namespace Moonlit.Apps
{
    public class TaskManager : Process
    {
        public override void Run()
        {
            Window.DrawTop(this);

            int x = WindowData.WinPos.X;
            int y = WindowData.WinPos.Y + Window.TopSize;
            int width = WindowData.WinPos.Width;
            int height = WindowData.WinPos.Height - Window.TopSize;

            GUI.MainCanvas.DrawFilledRectangle(GUI.colors.ColorMain, x, y, width, height);

            // Real memory info
            uint totalRam = CPU.GetAmountOfRAM(); // MB
            uint usedRamBytes = GCImplementation.GetUsedRAM(); // bytes
            uint usedRamMB = usedRamBytes / 1024 / 1024;
            long total = Kernel.fs.GetAvailableFreeSpace(Kernel.Path);
            long free = Kernel.fs.GetAvailableFreeSpace(Kernel.Path);

            string diskInfo = $"Disk: {free / 1024 / 1024} MB / {total / 1024 / 1024} MB Free";
            GUI.MainCanvas.DrawString(diskInfo, GUI.FontDefault, GUI.colors.ColorText, x + 10, y + 90);
            GUI.MainCanvas.DrawString($"System Memory Usage:", GUI.FontDefault, GUI.colors.ColorText, x + 10, y + 10);
            GUI.MainCanvas.DrawString($"• Total RAM: {totalRam} MB", GUI.FontDefault, GUI.colors.ColorText, x + 20, y + 30);
            GUI.MainCanvas.DrawString($"• Used RAM: {usedRamMB} MB", GUI.FontDefault, GUI.colors.ColorText, x + 20, y + 50);
            GUI.MainCanvas.DrawString($"• Free RAM: {totalRam - usedRamMB} MB", GUI.FontDefault, GUI.colors.ColorText, x + 20, y + 70);

            GUI.MainCanvas.DrawString($"Running Apps:", GUI.FontDefault, GUI.colors.ColorText, x + 10, y + 100);

            int startY = y + 120;
            int lineHeight = 18;
            var processes = ProcessManager.ProcessList;

            for (int i = 0; i < processes.Count; i++)
            {
                var p = processes[i];
                GUI.MainCanvas.DrawString($"• {p.Name}", GUI.FontDefault, GUI.colors.ColorText, x + 20, startY + i * lineHeight);
            }

            GUI.MainCanvas.DrawRectangle(GUI.colors.ColorDark, x, y, width, height);
        }
    }
}
