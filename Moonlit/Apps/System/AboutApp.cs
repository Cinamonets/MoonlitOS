using Cosmos.Core;
using Moonlit.Graphics;
using Moonlit.System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Moonlit.Apps
{
    public class AboutApp : Process
    {
        public override void Run()
        {
            Window.DrawTop(this);
            int x = WindowData.WinPos.X;
            int y = WindowData.WinPos.Y;
            int sizeX = WindowData.WinPos.Width;
            int sizeY = WindowData.WinPos.Height;
            GUI.MainCanvas.DrawFilledRectangle(GUI.colors.ColorMain, x, y + Window.TopSize, sizeX, sizeY - Window.TopSize);

            uint totalRam = CPU.GetAmountOfRAM(); // MB
            uint usedRamBytes = GCImplementation.GetUsedRAM(); // bytes
            uint usedRamMB = usedRamBytes / 1024 / 1024;
            long freemb = Kernel.fs.GetAvailableFreeSpace(Kernel.Path) / 1024 / 1024;

            GUI.MainCanvas.DrawString("Moonlit" + Kernel.Version + Kernel.Edition, GUI.FontDefault, GUI.colors.ColorText, x + 10, y + 30);
            GUI.MainCanvas.DrawString($"Moonlit is an Open Source", GUI.FontDefault, GUI.colors.ColorText, x + 10, y + 60);
            GUI.MainCanvas.DrawString($"Operating System made in Cosmos", GUI.FontDefault, GUI.colors.ColorText, x + 10, y + 80);
            GUI.MainCanvas.DrawString($"Specs", GUI.FontDefault, GUI.colors.ColorText, x + 10, y + 100);
            GUI.MainCanvas.DrawString($"RAM", GUI.FontDefault, GUI.colors.ColorText, x + 10, y + 110);
            GUI.MainCanvas.DrawString($"• Total RAM: {totalRam} MB", GUI.FontDefault, GUI.colors.ColorText, x + 20, y + 130);
            GUI.MainCanvas.DrawString($"• Used RAM: {usedRamMB} MB", GUI.FontDefault, GUI.colors.ColorText, x + 20, y + 150);
            GUI.MainCanvas.DrawString($"• Free RAM: {totalRam - usedRamMB} MB", GUI.FontDefault, GUI.colors.ColorText, x + 20, y + 170);
            GUI.MainCanvas.DrawString($"DISK", GUI.FontDefault, GUI.colors.ColorText, x + 10, y + 170);
            GUI.MainCanvas.DrawString($"• Free Disk Space: {freemb} MB", GUI.FontDefault, GUI.colors.ColorText, x + 20, y + 190);
        }
    }
}
