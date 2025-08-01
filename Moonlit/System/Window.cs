using Moonlit.Graphics;
using Moonlit.System;
using System;
using System.Diagnostics;
using Moonlit.Graphics;
using Moonlit.System;
using System.Drawing;


namespace Moonlit.System
{
    public static class Window
    {
        public static int TopSize = 30;
        private const int CloseSize = 16;

        public static void DrawTop(Process proc)
        {
            int buttonRadius = 6;
            int buttonSpacing = 20;
            int buttonY = proc.WindowData.WinPos.Y + 10;
            int startX = proc.WindowData.WinPos.X + 10;

            // Close Button (Red)
            GUI.MainCanvas.DrawFilledCircle(GUI.colors.ColorRed, startX, buttonY, buttonRadius);
            if (GUI.Clicked && MouseInCircle(startX, buttonY, buttonRadius))
                proc.Close();

            // Minimize Button (Yellow)
            GUI.MainCanvas.DrawFilledCircle(GUI.colors.ColorYellow, startX + buttonSpacing, buttonY, buttonRadius);
            // TODO: Add minimize logic

            // Resize Button (Green)
            GUI.MainCanvas.DrawFilledCircle(GUI.colors.ColorGreen, startX + buttonSpacing * 2, buttonY, buttonRadius);
            // TODO: Add resize logic

            // Draw app title
            GUI.MainCanvas.DrawString(proc.Name, GUI.FontDefault, GUI.colors.ColorText, proc.WindowData.WinPos.X + 60, proc.WindowData.WinPos.Y + 8);

            var pos = proc.WindowData.WinPos;

            // Draw top rounded rectangle (title bar)
            CustomDrawing.DrawTopRoundedRectangle(pos.X, pos.Y, pos.Width, TopSize, TopSize / 2, GUI.colors.ColorDark);

            // Draw window title text
            GUI.MainCanvas.DrawString(proc.Name, GUI.FontDefault, GUI.colors.ColorText, pos.X + 15, pos.Y + 8);

            // Draw close button rectangle (right side, with some margin)
            int closeX = pos.X + pos.Width - CloseSize - 10;
            int closeY = pos.Y + (TopSize - CloseSize) / 2;
            int radius = CloseSize / 2;
            int centerX = closeX + radius;
            int centerY = closeY + radius;

            GUI.MainCanvas.DrawFilledCircle(GUI.colors.ColorCloseButton, centerX, centerY, radius);

            // Draw X in the close button
            GUI.MainCanvas.DrawString("x", GUI.FontDefault, GUI.colors.ColorText, closeX + 4, closeY + 2);

            // Handle close button click
            if (GUI.Clicked && IsMouseOver(closeX, closeY, CloseSize, CloseSize))
            {
                ProcessManager.Stop1(proc);
            }
        }
        static bool MouseInCircle(int centerX, int centerY, int radius)
        {
            int dx = GUI.MX - centerX;
            int dy = GUI.MY - centerY;
            return dx * dx + dy * dy <= radius * radius;
        }
        private static bool IsMouseOver(int x, int y, int width, int height)
        {
            return GUI.MX >= x && GUI.MX <= x + width &&
                   GUI.MY >= y && GUI.MY <= y + height;
        }
    }
}
