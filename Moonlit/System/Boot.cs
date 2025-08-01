using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cosmos.System.Graphics;
using Moonlit.Graphics;

namespace Moonlit.System
{
    public static class Boot
    {
        public static void onBoot()
        {
            Kernel.RunGui = true;
            GUI.Wallpaper = new Bitmap(Resources.Files.MoonlitBackgroundRaw);
            GUI.Cursor = new Bitmap(Resources.Files.MoonlitCursorRaw);
            GUI.StartGUI();
        }
    }
}
