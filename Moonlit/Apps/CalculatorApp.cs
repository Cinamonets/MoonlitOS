using Moonlit.Graphics;
using Moonlit.System;
using Cosmos.System;
using Cosmos.System.Graphics;
using System;

namespace Moonlit.Apps
{
    public class CalculatorApp : Process
    {
        private bool Clicked = false;
        private string currentInput = "";
        private string storedInput = "";
        private char currentOp = '\0';

        public override void Run()
        {
            Window.DrawTop(this);

            int x = WindowData.WinPos.X;
            int y = WindowData.WinPos.Y;
            int width = WindowData.WinPos.Width;
            int height = WindowData.WinPos.Height;

            int buttonSize = 40;
            int padding = 8;

            // Draw background
            GUI.MainCanvas.DrawFilledRectangle(GUI.colors.ColorMain, x, y + Window.TopSize, width, height - Window.TopSize);

            // Draw input display area
            GUI.MainCanvas.DrawFilledRectangle(GUI.colors.ColorDark, x + padding, y + Window.TopSize + padding, width - 2 * padding, 40);
            GUI.MainCanvas.DrawString(currentInput, GUI.FontDefault, GUI.colors.ColorText, x + padding + 5, y + Window.TopSize + padding + 10);

            string[] buttons = new string[]
            {
                "7", "8", "9", "X",
                "4", "5", "6", "+",
                "1", "2", "3", "-",
                "C", "0", "=", "/"
            };

            int cols = 4;

            for (int i = 0; i < buttons.Length; i++)
            {
                int col = i % cols;
                int row = i / cols;
                int btnX = x + padding + col * (buttonSize + padding);
                int btnY = y + Window.TopSize + 60 + row * (buttonSize + padding);

                GUI.MainCanvas.DrawFilledRectangle(GUI.colors.ColorDark, btnX, btnY, buttonSize, buttonSize);
                GUI.MainCanvas.DrawRectangle(GUI.colors.ColorLight, btnX, btnY, buttonSize, buttonSize);
                GUI.MainCanvas.DrawString(buttons[i], GUI.FontDefault, GUI.colors.ColorText, btnX + 12, btnY + 10);

                int mouseX = (int)MouseManager.X;
                int mouseY = (int)MouseManager.Y;

                if (MouseManager.MouseState == MouseState.Left && !Clicked)
                {
                    if (mouseX >= btnX && mouseX <= btnX + buttonSize &&
                        mouseY >= btnY && mouseY <= btnY + buttonSize)
                    {
                        Clicked = true;
                        HandleButton(buttons[i]);
                    }
                }
            }

            if (MouseManager.MouseState != MouseState.Left)
            {
                Clicked = false;
            }
        }

        private void HandleButton(string btn)
        {
            if (btn == "C")
            {
                currentInput = "";
                storedInput = "";
                currentOp = '\0';
            }
            else if (btn == "=")
            {
                if (storedInput != "" && currentInput != "" && currentOp != '\0')
                {
                    try
                    {
                        int a = int.Parse(storedInput);
                        int b = int.Parse(currentInput);
                        int result = 0;
                        switch (currentOp)
                        {
                            case '+': result = a + b; break;
                            case '-': result = a - b; break;
                            case '*': result = a * b; break;
                            case '/': result = b != 0 ? a / b : 0; break;
                        }
                        currentInput = result.ToString();
                        storedInput = "";
                        currentOp = '\0';
                    }
                    catch
                    {
                        currentInput = "ERR";
                    }
                }
            }
            else if (btn == "+" || btn == "-" || btn == "/" || btn == "X")
            {
                if (currentInput != "")
                {
                    storedInput = currentInput;
                    currentInput = "";
                    currentOp = btn == "X" ? '*' : btn[0];
                }
            }
            else
            {
                currentInput += btn;
            }
        }
    }
}
