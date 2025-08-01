using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Moonlit.System
{
    public class Process
    {
        public virtual void Run()
        {
        }

        public virtual void Start()
        {
        }

        public virtual void Close()
        {
            IsClosed = true;
        }

        public string Name;
        public WindowData WindowData = new WindowData();
        public bool IsClosed = false;
        public bool IsMinimized = false;
        public bool IsResizable = true;

    }

    public class WindowData
    {
        public Rectangle WinPos = new Rectangle { X = 100, Y = 100, Height = 100, Width = 100 };
        public bool MoveAble = true;
    }
}
