using Cosmos.System.Graphics;
using Moonlit.Apps;
using Moonlit.Resources;
using Moonlit.System;
using System;
using System.Drawing;

namespace Moonlit.Graphics
{
    public static class Appbar
    {
        public static int DockHeight = 64;
        public static int DockY => GUI.ScreenSizeY - DockHeight - 10;
        public static int IconSize = 48;
        public static int IconSpacing = 20;

        static Bitmap terminalIcon, calculatorIcon, filesIcon, notesIcon, taskmgrIcon, apppadIcon;
        static int terminalX, calculatorX, filesX, notesX, taskmgrX, apppadX;

        static int clickCooldown = 20;
        static int cooldownTimer = 0;

        // Apppad state
        static bool ShowApppad = false;

        // Apppad layout constants
        const int ApppadCols = 4;
        const int ApppadIconSize = 64;
        const int ApppadMargin = 40;
        const int ApppadTopMargin = 80;

        // Apppad app list (icons + launch actions + clickable area)
        struct AppInfo
        {
            public Bitmap Icon;
            public Action Launch;
            public Rectangle ClickArea;
        }
        static AppInfo[] AppList;

        public static void Draw()
        {
            if (cooldownTimer > 0)
                cooldownTimer--;

            LoadIconsIfNeeded();

            if (ShowApppad)
                DrawApppad();
            else
                DrawDock();
        }

        static void LoadIconsIfNeeded()
        {
            if (terminalIcon == null) terminalIcon = new Bitmap(Files.TerminalIconRaw);
            if (calculatorIcon == null) calculatorIcon = new Bitmap(Files.CalculatorIconRaw);
            if (filesIcon == null) filesIcon = new Bitmap(Files.FilesIconRaw);
            if (notesIcon == null) notesIcon = new Bitmap(Files.NotesappIconRaw);
            if (taskmgrIcon == null) taskmgrIcon = new Bitmap(Files.TaskmgrIconRaw);
            if (apppadIcon == null) apppadIcon = new Bitmap(Files.ApppadIconRaw); // Add this icon yourself
        }

        static void DrawDock()
        {
            int dockWidth = (6 * IconSize) + (5 * IconSpacing) + 20; // +1 icon for apppad
            int dockX = (GUI.ScreenSizeX - dockWidth) / 2;
            CustomDrawing.DrawFullRoundedRectangle(dockX, DockY, dockWidth, DockHeight, 20, GUI.colors.ColorDark);

            terminalX = dockX + 10;
            calculatorX = terminalX + IconSize + IconSpacing;
            filesX = calculatorX + IconSize + IconSpacing;
            notesX = filesX + IconSize + IconSpacing;
            taskmgrX = notesX + IconSize + IconSpacing;
            apppadX = taskmgrX + IconSize + IconSpacing;

            GUI.MainCanvas.DrawImageAlpha(terminalIcon, terminalX, DockY + (DockHeight - IconSize) / 2);
            GUI.MainCanvas.DrawImageAlpha(calculatorIcon, calculatorX, DockY + (DockHeight - IconSize) / 2);
            GUI.MainCanvas.DrawImageAlpha(filesIcon, filesX, DockY + (DockHeight - IconSize) / 2);
            GUI.MainCanvas.DrawImageAlpha(notesIcon, notesX, DockY + (DockHeight - IconSize) / 2);
            GUI.MainCanvas.DrawImageAlpha(taskmgrIcon, taskmgrX, DockY + (DockHeight - IconSize) / 2);
            GUI.MainCanvas.DrawImageAlpha(apppadIcon, apppadX, DockY + (DockHeight - IconSize) / 2);

            if (GUI.Clicked && cooldownTimer == 0)
            {
                int mouseY = GUI.MY;
                int mouseX = GUI.MX;
                if (mouseY >= DockY && mouseY <= DockY + DockHeight)
                {
                    if (mouseX >= terminalX && mouseX <= terminalX + IconSize)
                        ProcessManager.Start(new TerminalApp { Name = "Terminal", WindowData = new WindowData { WinPos = new Rectangle(300, 300, 750, 600) } });
                    else if (mouseX >= calculatorX && mouseX <= calculatorX + IconSize)
                        ProcessManager.Start(new CalculatorApp { Name = "Calculator", WindowData = new WindowData { WinPos = new Rectangle(300, 200, 200, 300) } });
                    else if (mouseX >= filesX && mouseX <= filesX + IconSize)
                        ProcessManager.Start(new FileExplorer { Name = "Files", WindowData = new WindowData { WinPos = new Rectangle(250, 250, 500, 400) } });
                    else if (mouseX >= notesX && mouseX <= notesX + IconSize)
                        ProcessManager.Start(new NotesApp { Name = "Notes", WindowData = new WindowData { WinPos = new Rectangle(200, 200, 400, 300) } });
                    else if (mouseX >= taskmgrX && mouseX <= taskmgrX + IconSize)
                        ProcessManager.Start(new TaskManager { Name = "TaskMgr", WindowData = new WindowData { WinPos = new Rectangle(320, 220, 500, 350) } });
                    else if (mouseX >= apppadX && mouseX <= apppadX + IconSize)
                        ShowApppad = true;

                    cooldownTimer = clickCooldown;
                }
            }
        }

        static void DrawApppad()
        {
            // Semi-transparent dark overlay background
            GUI.MainCanvas.DrawFilledRectangle(Color.FromArgb(200, 0, 0, 0), 0, 0, GUI.ScreenSizeX, GUI.ScreenSizeY);

            // Build app list (icon + launch action)
            AppList = new AppInfo[]
            {
                new AppInfo { Icon = terminalIcon, Launch = () => { ProcessManager.Start(new TerminalApp { Name = "Terminal" }); ShowApppad = false; } },
                new AppInfo { Icon = calculatorIcon, Launch = () => { ProcessManager.Start(new CalculatorApp { Name = "Calculator" }); ShowApppad = false; } },
                new AppInfo { Icon = filesIcon, Launch = () => { ProcessManager.Start(new FileExplorer { Name = "Files" }); ShowApppad = false; } },
                new AppInfo { Icon = notesIcon, Launch = () => { ProcessManager.Start(new NotesApp { Name = "Notes" }); ShowApppad = false; } },
                new AppInfo { Icon = taskmgrIcon, Launch = () => { ProcessManager.Start(new TaskManager { Name = "TaskMgr" }); ShowApppad = false; } },
            };

            int startX = ApppadMargin;
            int startY = ApppadTopMargin;
            int col = 0;

            for (int i = 0; i < AppList.Length; i++)
            {
                var app = AppList[i];
                int x = startX + col * (ApppadIconSize + ApppadMargin);
                int y = startY + (i / ApppadCols) * (ApppadIconSize + ApppadMargin);

                // Draw icon only (no text)
                GUI.MainCanvas.DrawImageAlpha(app.Icon, x, y);

                // Save clickable area
                AppList[i].ClickArea = new Rectangle(x, y, ApppadIconSize, ApppadIconSize);

                col++;
                if (col >= ApppadCols)
                    col = 0;
            }

            // Handle clicks on app icons
            if (GUI.Clicked && cooldownTimer == 0)
            {
                int mx = GUI.MX;
                int my = GUI.MY;
                bool clickedOnApp = false;

                foreach (var app in AppList)
                {
                    if (app.ClickArea.Contains(mx, my))
                    {
                        app.Launch.Invoke();
                        clickedOnApp = true;
                        break;
                    }
                }

                if (!clickedOnApp)
                    ShowApppad = false; // close if clicked outside apps

                cooldownTimer = clickCooldown;
            }
        }
    }
}
