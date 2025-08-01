using Moonlit.Graphics;
using Moonlit.System;
using System;

namespace Moonlit.Apps
{
    public class NotesApp : Process
    {
        public override void Run()
        {
            Window.DrawTop(this);
            int x = WindowData.WinPos.X;
            int y = WindowData.WinPos.Y;
            int sizeX = WindowData.WinPos.Width;
            int sizeY = WindowData.WinPos.Height;

            GUI.MainCanvas.DrawFilledRectangle(GUI.colors.ColorMain, x, y + Window.TopSize, sizeX, sizeY - Window.TopSize);
            GUI.MainCanvas.DrawString("My Notes:", GUI.FontDefault, GUI.colors.ColorText, x + 10, y + Window.TopSize + 10);
            GUI.MainCanvas.DrawString("- Build GUI", GUI.FontDefault, GUI.colors.ColorText, x + 10, y + Window.TopSize + 30);
            GUI.MainCanvas.DrawString("- Fix Appbar", GUI.FontDefault, GUI.colors.ColorText, x + 10, y + Window.TopSize + 50);
        }
    }
}
