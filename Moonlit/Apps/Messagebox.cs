using Moonlit.Graphics;
using Moonlit.System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Moonlit.Apps
{
    public class Messagebox : Process
    {
        public string Message = "Messagebox";

        public override void Run()
        {
            Window.DrawTop(this);
            int x = WindowData.WinPos.X;
            int y = WindowData.WinPos.Y;
            int sizeX = WindowData.WinPos.Width;
            int sizeY = WindowData.WinPos.Height;
            GUI.MainCanvas.DrawFilledRectangle(GUI.colors.ColorMain, x, y + Window.TopSize, sizeX, sizeY - Window.TopSize);
            GUI.MainCanvas.DrawString(Message, GUI.FontDefault, GUI.colors.ColorText, x + 10, y + 40);
        }
    }
}
