using Cosmos.System;
using Cosmos.System.Graphics;
using Cosmos.System.Graphics.Fonts;
using Moonlit.Graphics;
using Moonlit.System;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace Moonlit.Apps
{
    public class Apppad : Process
    {
        private class AppEntry
        {
            public Bitmap Icon;
            public string AppName;
            public Action Launch;
            public int X;
            public int Y;
        }

        private List<AppEntry> Apps = new List<AppEntry>();
        private int IconSize = 48;
        private int Padding = 20;
        private int CooldownTicks = 20;
        private int cooldown = 0;

        public override void Run()
        {
            Window.DrawTop(this);
            var pos = WindowData.WinPos;
            GUI.MainCanvas.DrawImage(GUI.Wallpaper, pos.X, pos.Y + Window.TopSize);

            if (Apps.Count == 0)
                LoadApps();

            DrawApps();

            if (cooldown > 0)
                cooldown--;
        }

        private void LoadApps()
        {
            Apps.Add(new AppEntry { Icon = LoadBitmap("terminal.bmp"), AppName = "Terminal", Launch = () => ProcessManager.Start(new TerminalApp()) });
            Apps.Add(new AppEntry { Icon = LoadBitmap("calculator.bmp"), AppName = "Calculator", Launch = () => ProcessManager.Start(new CalculatorApp()) });
            Apps.Add(new AppEntry { Icon = LoadBitmap("notes.bmp"), AppName = "Notes", Launch = () => ProcessManager.Start(new NotesApp()) });
            Apps.Add(new AppEntry { Icon = LoadBitmap("files.bmp"), AppName = "Files", Launch = () => ProcessManager.Start(new FileExplorer()) });
            Apps.Add(new AppEntry { Icon = LoadBitmap("taskmanager.bmp"), AppName = "TaskMgr", Launch = () => ProcessManager.Start(new TaskManager()) });

            // Layout icons
            int startX = WindowData.WinPos.X + 50;
            int startY = WindowData.WinPos.Y + Window.TopSize + 50;
            int maxPerRow = 4;

            for (int i = 0; i < Apps.Count; i++)
            {
                var app = Apps[i];
                int col = i % maxPerRow;
                int row = i / maxPerRow;

                app.X = startX + col * (IconSize + Padding);
                app.Y = startY + row * (IconSize + Padding);
            }
        }

        private void DrawApps()
        {
            foreach (var app in Apps)
            {
                GUI.MainCanvas.DrawImage(app.Icon, app.X, app.Y);

                int textX = app.X + (IconSize / 2) - (app.AppName.Length * 4);
                int textY = app.Y + IconSize + 5;

                GUI.MainCanvas.DrawString(app.AppName, GUI.FontDefault, GUI.colors.ColorText, textX, textY);

                if (MouseManager.MouseState == MouseState.Left && cooldown == 0)
                {
                    int mx = (int)MouseManager.X;
                    int my = (int)MouseManager.Y;

                    if (mx >= app.X && mx <= app.X + IconSize &&
                        my >= app.Y && my <= app.Y + IconSize)
                    {
                        cooldown = CooldownTicks;
                        app.Launch();
                    }
                }
            }
        }

        private Bitmap LoadBitmap(string fileName)
        {
            string resName = "Moonlit.Resources." + fileName; // Adjust if different
            var asm = Assembly.GetExecutingAssembly();

            using Stream stream = asm.GetManifestResourceStream(resName);
            if (stream == null)
                throw new Exception($"Missing resource: {resName}");

            byte[] bmpData = new byte[stream.Length];
            stream.Read(bmpData, 0, bmpData.Length);

            return new Bitmap(bmpData);
        }
    }
}
