using Cosmos.System;
using Cosmos.System.Graphics;
using Moonlit.Apps;
using Moonlit.Resources;
using Moonlit.System;
using System;
using System.Drawing;

namespace Moonlit.Graphics
{
    public static class Taskbar
    {
        public static int TextBaselineY = 8;
        public static int Height = 30;
        public static int SearchBarX = 240;
        public static int SearchBarY = 4;
        public static int SearchBarWidth = 120;
        public static int SearchBarHeight = 20;
        public static int CornerRadius = SearchBarHeight / 2;
        public static int LogoHeight = 32;

        static Bitmap moonlitLogo = null;
        static int logoX = 10;
        static int logoY = 0;
        static int logoWidth = 24;
        static int logoHeight = 24;
        static int clickCooldown = 20;
        static int cooldownTimer = 0;

        static bool showLogoMenu = false;

        public static void Draw()
        {
            if (moonlitLogo == null)
                moonlitLogo = new Bitmap(Files.SoleLogoRaw); // Load Moonlit logo

            // Cooldown tick
            if (cooldownTimer > 0)
                cooldownTimer--;

            // Draw background bar
            GUI.MainCanvas.DrawFilledRectangle(GUI.colors.ColorMain, 0, 0, GUI.ScreenSizeX, LogoHeight);

            // Draw logo
            logoY = (int)(LogoHeight - moonlitLogo.Height) / 2;
            logoWidth = (int)moonlitLogo.Width;
            logoHeight = (int)moonlitLogo.Height;

            GUI.MainCanvas.DrawImageAlpha(moonlitLogo, logoX, logoY);

            // Check logo click
            if (GUI.Clicked && cooldownTimer == 0)
            {
                if (GUI.MX >= logoX && GUI.MX <= logoX + logoWidth &&
                    GUI.MY >= logoY && GUI.MY <= logoY + logoHeight)
                {
                    showLogoMenu = !showLogoMenu;
                    cooldownTimer = clickCooldown;
                }
            }

            // Draw dropdown menu
            if (showLogoMenu)
            {
                int menuX = logoX;
                int menuY = logoY + logoHeight + 4;
                int menuWidth = 120;
                int menuItemHeight = 20;

                GUI.MainCanvas.DrawFilledRectangle(GUI.colors.ColorDark, menuX, menuY, menuWidth, menuItemHeight * 3);

                GUI.MainCanvas.DrawString("Shutdown", GUI.FontDefault, GUI.colors.ColorText, menuX + 4, menuY + 2);
                GUI.MainCanvas.DrawString("Reboot", GUI.FontDefault, GUI.colors.ColorText, menuX + 4, menuY + 2 + menuItemHeight);
                GUI.MainCanvas.DrawString("About", GUI.FontDefault, GUI.colors.ColorText, menuX + 4, menuY + 2 + 2 * menuItemHeight);

                if (GUI.Clicked && cooldownTimer == 0)
                {
                    if (GUI.MX >= menuX && GUI.MX <= menuX + menuWidth)
                    {
                        if (GUI.MY >= menuY && GUI.MY < menuY + menuItemHeight)
                        {
                            Power.Shutdown();
                        }
                        else if (GUI.MY >= menuY + menuItemHeight && GUI.MY < menuY + 2 * menuItemHeight)
                        {
                            Power.Reboot();
                        }
                        else if (GUI.MY >= menuY + 2 * menuItemHeight && GUI.MY < menuY + 3 * menuItemHeight)
                        {
                            ProcessManager.Start(new AboutApp
                            {
                                Name = "About",
                                WindowData = new WindowData { WinPos = new Rectangle(500, 500, 400, 300) }
                            });
                        }

                        cooldownTimer = clickCooldown;
                        showLogoMenu = false;
                    }
                    else
                    {
                        // Clicked outside — close menu
                        showLogoMenu = false;
                    }
                }
            }

            // Draw UI labels
            // GUI.MainCanvas.DrawString("Apps", GUI.FontDefault, GUI.colors.ColorText, 60, TextBaselineY);
            // GUI.MainCanvas.DrawString("Settings", GUI.FontDefault, GUI.colors.ColorText, 120, TextBaselineY);
            // GUI.MainCanvas.DrawString("Search", GUI.FontDefault, GUI.colors.ColorText, 190, TextBaselineY);

            // Search bar
            // CustomDrawing.DrawFullRoundedRectangle(SearchBarX, SearchBarY, SearchBarWidth, SearchBarHeight, CornerRadius, GUI.colors.ColorWhite);

            // GUI.MainCanvas.DrawString("Users", GUI.FontDefault, GUI.colors.ColorText, 370, TextBaselineY);

            // Clock
            string time = DateTime.Now.ToString("HH:mm:ss");
            GUI.MainCanvas.DrawString(time, GUI.FontDefault, GUI.colors.ColorText, GUI.ScreenSizeX - 80, 3);
        }
    }
}
