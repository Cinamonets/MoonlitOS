using IL2CPU.API.Attribs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Moonlit.Resources
{
    public static class Files
    {
        [ManifestResourceStream(ResourceName = "Moonlit.Resources.Wallpapers.GardaLake.bmp")] public static byte[] MoonlitBackgroundRaw;
        [ManifestResourceStream(ResourceName = "Moonlit.Resources.Cursors.Cursor1.bmp")] public static byte[] MoonlitCursorRaw;
        [ManifestResourceStream(ResourceName = "Moonlit.Resources.Icons.terminal.bmp")] public static byte[] TerminalIconRaw;
        [ManifestResourceStream(ResourceName = "Moonlit.Resources.Icons.calculator.bmp")] public static byte[] CalculatorIconRaw;
        [ManifestResourceStream(ResourceName = "Moonlit.Resources.Icons.notesapp.bmp")] public static byte[] NotesappIconRaw;
        [ManifestResourceStream(ResourceName = "Moonlit.Resources.Icons.files.bmp")] public static byte[] FilesIconRaw;
        [ManifestResourceStream(ResourceName = "Moonlit.Resources.Icons.taskmanager.bmp")] public static byte[] TaskmgrIconRaw;
        [ManifestResourceStream(ResourceName = "Moonlit.Resources.Icons.apppad.bmp")] public static byte[] ApppadIconRaw;
        [ManifestResourceStream(ResourceName = "Moonlit.Resources.moonlit.bmp")] public static byte[] SoleLogoRaw;

    }
}
