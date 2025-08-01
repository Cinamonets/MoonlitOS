using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;



namespace Moonlit.System
{
    public static class ConsoleOutput
    {
        public static List<string> Lines = new List<string>();

        public static void Write(string text)
        {
            Lines.Add(text);
        }

        public static void Clear()
        {
            Lines.Clear();
        }
    }

    public static class ConsoleCommands
    {
        public static void RunCommand(string command)
        {
            string[] words = command.Split(' ');
            if (words.Length > 0)
            {
                if (words[0] == "info")
                {
                    WriteMessage.WriteLogo();
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(WriteMessage.CenterText(" "));
                    Console.Write(WriteMessage.CenterText("Moonlit " + Kernel.Version));
                    Console.Write(WriteMessage.CenterText(Kernel.Version));
                    Console.Write(WriteMessage.CenterText(Kernel.Edition));
                }
                if (words[0] == "help")
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(WriteMessage.CenterText("List of all Commands"));
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(WriteMessage.CenterText("========== BASIC COMMANDS =========="));
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(WriteMessage.CenterText("clear - Clears the screen"));
                    Console.Write(WriteMessage.CenterText("time - Shows current date and time"));
                    Console.Write(WriteMessage.CenterText("shutdown - Powers off the system"));
                    Console.Write(WriteMessage.CenterText("reboot - Restarts the system"));
                    Console.Write(WriteMessage.CenterText("info - Shows info about OS"));
                    Console.Write(WriteMessage.CenterText("format - Formats your disk"));
                    Console.Write(WriteMessage.CenterText("space - Shows you avaible space on disk"));
                    Console.Write(WriteMessage.CenterText("dir - Shows you files in selected directory"));
                    Console.Write(WriteMessage.CenterText("echo - Writes a text in selected file (echo hey>hey.txt)"));
                    Console.Write(WriteMessage.CenterText("cat - Reads text in selected file"));
                    Console.Write(WriteMessage.CenterText("del - Deletes a file"));
                    Console.Write(WriteMessage.CenterText("mkdir - Creates a directory"));
                    Console.Write(WriteMessage.CenterText("cd - Changes your directory to selected one (use .. to go back)"));
                    Console.Write(WriteMessage.CenterText("mkdel - Deletes directory or folder"));
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(WriteMessage.CenterText("========== ADVANCED COMMANDS =========="));
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(WriteMessage.CenterText("mem - Shows available memory"));
                    Console.Write(WriteMessage.CenterText("gui - Shows you beta of Solsailor (Sailor)"));
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write(WriteMessage.CenterText("========== COOL COMMANDS =========="));
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(WriteMessage.CenterText("rainbow - Shows rainbow rainbow"));
                }
                else if (words[0] == "format")
                {
                    if (Kernel.fs.Disks[0].Partitions.Count > 0)
                    {
                        Kernel.fs.Disks[0].DeletePartition(0);
                    }
                    Kernel.fs.Disks[0].Clear();
                    Kernel.fs.Disks[0].CreatePartition((int)(Kernel.fs.Disks[0].Size / (1024 * 1024)));
                    Kernel.fs.Disks[0].FormatPartition(0, "FAT32", true);
                    WriteMessage.WriteOK("Formatting Ended In Sucess!");
                    WriteMessage.WriteWarn("System Will Reboot in 3 seconds");
                    Thread.Sleep(3000);
                    Cosmos.System.Power.Reboot();
                }
                else if (words[0] == "clear")
                {
                    Console.Clear();
                }
                else if (words[0] == "rainbow")
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write(WriteMessage.CenterText("R"));
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write(WriteMessage.CenterText("A"));
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write(WriteMessage.CenterText("I"));
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write(WriteMessage.CenterText("N"));
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write(WriteMessage.CenterText("B"));
                    Console.ForegroundColor = ConsoleColor.DarkBlue;
                    Console.Write(WriteMessage.CenterText("O"));
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.Write(WriteMessage.CenterText("W"));
                    Console.ForegroundColor = ConsoleColor.White;
                }
                else if (words[0] == "shutdown")
                {
                    WriteMessage.WriteWarn("Shutting down in 3 seconds...");
                    Thread.Sleep(3000);
                    Cosmos.System.Power.Shutdown();
                }
                else if (words[0] == "reboot")
                {
                    WriteMessage.WriteWarn("Rebooting in 3 seconds...");
                    Thread.Sleep(3000);
                    Cosmos.System.Power.Reboot();
                }
                else if (words[0] == "space")
                {
                    long free = Kernel.fs.GetAvailableFreeSpace(Kernel.Path);
                    Console.WriteLine("Free Space: " + free / 1024 + "KB");
                }
                else if (words[0] == "dir")
                {
                    var Directories = Directory.GetDirectories(Kernel.Path);
                    var Files = Directory.GetFiles(Kernel.Path);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Directories (" + Directories.Length + ")");
                    Console.ForegroundColor = ConsoleColor.Gray;
                    for (int i = 0; i < Directories.Length; i++)
                    {
                        Console.WriteLine(Directories[i]);
                    }
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Files (" + Files.Length + ")");
                    Console.ForegroundColor = ConsoleColor.Gray;
                    for (int i = 0; i < Files.Length; i++)
                    {
                        Console.WriteLine(Files[i]);
                    }
                }
                else if (words[0] == "mkdel")
                {
                    if (words.Length > 1)
                    {
                        string path = words[1];
                        if (!path.Contains(@"\"))
                            path = Kernel.Path + path;
                        if (path.EndsWith(' '))
                        {
                            path = path.Substring(0, path.Length - 1);
                        }

                        if (Directory.Exists(path))
                        {
                            try
                            {
                                Directory.Delete(path, true); // true = recursive delete
                                WriteMessage.WriteOK("Deleted directory " + path + "!");
                            }
                            catch (Exception ex)
                            {
                                WriteMessage.WriteError("Error deleting directory: " + ex.Message);
                            }
                        }
                        else
                        {
                            WriteMessage.WriteError("Directory " + path + " not found!");
                        }
                    }
                    else
                    {
                        WriteMessage.WriteError("Invalid Syntax");
                    }
                }
                else if (words[0] == "echo")
                {
                    if (words.Length > 1)
                    {
                        string wholeString = "";
                        for (int i = 1; i < words.Length; i++)
                        {
                            wholeString += words[i] + " ";
                        }
                        int pathIndex = wholeString.LastIndexOf('>');
                        string text = wholeString.Substring(0, pathIndex);
                        string path = wholeString.Substring(pathIndex + 1);
                        if (!path.Contains(@"\"))
                            path = Kernel.Path + path;
                        if (path.EndsWith(' '))
                        {
                            path = path.Substring(0, path.Length - 1);
                        }
                        var file_stream = File.Create(path);
                        file_stream.Close();
                        File.WriteAllText(path, text);
                    }
                    else
                        WriteMessage.WriteError("Invalid Syntax");
                }
                else if (words[0] == "cat")
                {
                    if (words.Length > 1)
                    {
                        string path = words[1];
                        if (!path.Contains(@"\"))
                            path = Kernel.Path + path;
                        if (path.EndsWith(' '))
                        {
                            path = path.Substring(0, path.Length - 1);
                        }
                        if (File.Exists(path))
                        {
                            string text = File.ReadAllText(path);
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.WriteLine(text);
                        }
                        else
                            WriteMessage.WriteError("File " + path + " not found!");

                    }
                    else
                        WriteMessage.WriteError("Invalid Syntax");
                }
                else if (words[0] == "del")
                {
                    if (words.Length > 1)
                    {
                        string path = words[1];
                        if (!path.Contains(@"\"))
                            path = Kernel.Path + path;
                        if (path.EndsWith(' '))
                        {
                            path = path.Substring(0, path.Length - 1);
                        }
                        if (File.Exists(path))
                        {
                            File.Delete(path);
                            WriteMessage.WriteOK("Deleted " + path + "!");
                        }
                        else
                            WriteMessage.WriteError("File " + path + " not found!");

                    }
                    else
                        WriteMessage.WriteError("Invalid Syntax");
                }
                else if (words[0] == "mkdir")
                {
                    if (words.Length > 1)
                    {
                        string path = words[1];
                        if (!path.Contains(@"\"))
                            path = Kernel.Path + path;
                        if (path.EndsWith(' '))
                        {
                            path = path.Substring(0, path.Length - 1);
                        }
                        Directory.CreateDirectory(path);
                    }
                    else
                        WriteMessage.WriteError("Invalid Syntax");
                }
                else if (words[0] == "cd")
                {
                    if (words.Length > 1)
                    {
                        if (words[1] == "..")
                        {
                            if (Kernel.Path != @"0:\")
                            {
                                string tempPath = Kernel.Path.Substring(0, Kernel.Path.Length - 1);
                                Kernel.Path = tempPath.Substring(0, tempPath.LastIndexOf(@"\"));
                                return;
                            }
                            else
                                return;

                        }
                        string path = words[1];
                        if (!path.Contains(@"\"))
                            path = Kernel.Path + path;
                        if (path.EndsWith(' '))
                        {
                            path = path.Substring(0, path.Length - 1);
                        }
                        if (!path.EndsWith(@"\"))
                            path += @"\";
                        if (Directory.Exists(path))
                            Kernel.Path = path;
                        else
                            WriteMessage.WriteError("Directory" + path + " not found! ");
                    }
                    else
                        Kernel.Path = @"0:\";
                }
                else if (words[0] == "gui")
                {
                    Boot.onBoot();
                }
            }
            else
            {
                WriteMessage.WriteError("Please Enter A Valid Command! ");
            }
        }
    }
}