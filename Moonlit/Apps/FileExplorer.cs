using Moonlit.Graphics;
using Moonlit.System;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

namespace Moonlit.Apps
{
    public class FileExplorer : Process
    {
        private string currentPath = @"0:\"; // Start root, Cosmos uses 0:\ as root drive
        private List<string> entries = new List<string>();

        private int scrollOffset = 0;
        private int itemHeight = 20;

        public FileExplorer()
        {
            Name = "File Explorer";
            RefreshEntries();
        }

        public override void Run()
        {
            Window.DrawTop(this);

            int x = WindowData.WinPos.X;
            int y = WindowData.WinPos.Y + Window.TopSize;
            int width = WindowData.WinPos.Width;
            int height = WindowData.WinPos.Height - Window.TopSize;

            // Draw background
            GUI.MainCanvas.DrawFilledRectangle(GUI.colors.ColorMain, x, y, width, height);

            // Draw current path
            GUI.MainCanvas.DrawString("Path: " + currentPath, GUI.FontDefault, GUI.colors.ColorText, x + 10, y + 5);

            // Draw entries (files and folders)
            int drawY = y + 30;
            int maxVisibleItems = height / itemHeight;

            for (int i = 0; i < entries.Count && i < maxVisibleItems; i++)
            {
                int idx = i + scrollOffset;
                if (idx >= entries.Count) break;

                string entry = entries[idx];
                bool isDir = IsDirectory(entry);

                // Draw folder or file icon (simple colored square)
                Color iconColor = isDir ? Color.Yellow : Color.LightGray;
                GUI.MainCanvas.DrawFilledRectangle(iconColor, x + 10, drawY + (i * itemHeight), 16, 16);

                // Draw entry name
                GUI.MainCanvas.DrawString(Path.GetFileName(entry), GUI.FontDefault, GUI.colors.ColorText, x + 30, drawY + (i * itemHeight));

                // Handle clicking an entry
                if (GUI.Clicked)
                {
                    int mx = GUI.MX;
                    int my = GUI.MY;

                    if (mx >= x && mx <= x + width &&
                        my >= drawY + (i * itemHeight) &&
                        my <= drawY + (i * itemHeight) + itemHeight)
                    {
                        if (isDir)
                        {
                            currentPath = entry;
                            RefreshEntries();
                            scrollOffset = 0;
                        }
                        else
                        {
                            // For files: just show a message box with file name (you can extend)
                            ProcessManager.Start(new Messagebox
                            {
                                Name = "File Info",
                                WindowData = new WindowData
                                {
                                    WinPos = new Rectangle(x + 50, y + 50, 300, 150)
                                },
                                Message = "File: " + Path.GetFileName(entry)
                            });
                        }
                    }
                }
            }
        }

        private bool IsDirectory(string path)
        {
            try
            {
                return Directory.Exists(path);
            }
            catch
            {
                return false;
            }
        }

        private void RefreshEntries()
        {
            entries.Clear();

            try
            {
                // Add parent directory navigation if not root
                if (currentPath != @"0:\")
                {
                    entries.Add(Path.GetFullPath(Path.Combine(currentPath, "..")));
                }

                string[] dirs = Directory.GetDirectories(currentPath);
                string[] files = Directory.GetFiles(currentPath);

                entries.AddRange(dirs);
                entries.AddRange(files);
            }
            catch
            {
                // Ignore errors for now
            }
        }
    }
}
