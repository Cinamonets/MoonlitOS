using Cosmos.HAL;
using Cosmos.System;
using Cosmos.System.Graphics;
using Cosmos.System.Graphics.Fonts;
using Moonlit.Apps;
using Moonlit.System;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Moonlit.Graphics
{
    public static class GUI
    {
        public static int ScreenSizeX = 1920, ScreenSizeY = 1080; //1920 x 1080
        public static SVGAIICanvas MainCanvas;
        public static Bitmap Wallpaper, Cursor;
        public static Colors colors = new Colors();
        public static bool Clicked;
        public static Process currentProcess;
        public static int MX, MY;
        static int oldX, oldY;
        public static PCScreenFont FontDefault = PCScreenFont.Default;

        public static void Update()
        {
            MX = (int)MouseManager.X;
            MY = (int)MouseManager.Y;
            MainCanvas.DrawImage(Wallpaper, 0, 0);
            Move();
            ProcessManager.Update();
            Appbar.Draw();
            Taskbar.Draw();
            MainCanvas.DrawImageAlpha(Cursor, (int)MouseManager.X, (int)MouseManager.Y);
            if (MouseManager.MouseState == MouseState.Left)
                Clicked = true;
            else if(MouseManager.MouseState == MouseState.None && Clicked)
            {
                Clicked = false;
                currentProcess = null;
            }
                MainCanvas.Display();
                Thread.Sleep(16);
        }
        public static void Move()
        {
            if(currentProcess != null)
            {
                currentProcess.WindowData.WinPos.X = (int)MouseManager.X - oldX;

                currentProcess.WindowData.WinPos.Y = (int)MouseManager.Y - oldY;
            }
            else if(MouseManager.MouseState == MouseState.Left && !Clicked)
            {
                foreach (var proc in ProcessManager.ProcessList)
                {
                    if (!proc.WindowData.MoveAble)
                        continue;
                    if(MX > proc.WindowData.WinPos.X && MX < proc.WindowData.WinPos.X + proc.WindowData.WinPos.Width)
                    {
                        if(MY > proc.WindowData.WinPos.Y && MY < proc.WindowData.WinPos.Y + Window.TopSize)
                        {
                            currentProcess = proc;
                            oldX = MX - proc.WindowData.WinPos.X;
                            oldY = MY - proc.WindowData.WinPos.Y;
                            Thread.Sleep(16);
                        }

                    }
                }
            }
        }
        public static void StartGUI()
        {
            MainCanvas = new SVGAIICanvas(new Mode((uint)ScreenSizeX, (uint)ScreenSizeY, ColorDepth.ColorDepth32));
            MouseManager.ScreenWidth = (uint)ScreenSizeX;
            MouseManager.ScreenHeight = (uint)ScreenSizeY;
            MouseManager.X = (uint)ScreenSizeX / 2;
            MouseManager.Y = (uint)ScreenSizeY / 2;
            // testables
            // ProcessManager.Start(new Messagebox { WindowData = new WindowData { WinPos = new Rectangle(300, 300, 750, 600) }, Name = "Terminal" }); // 100, 100, 350, 200
            // ProcessManager.Start(new CalculatorApp { WindowData = new WindowData { WinPos = new Rectangle(300, 200, 200, 300) }, Name = "Calculator" });
            // ProcessManager.Start(new FileExplorer { WindowData = new WindowData { WinPos = new Rectangle(300, 200, 200, 300) }, Name = "Calculator" });
            
        }
    }
}