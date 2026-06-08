
using System;

namespace CarDodgingGame
{
   
    public class Menu
    { 
        public enum MenuOption
        {
            StartGame,
            Instructions,
            Exit
        }
        private int _selectedIndex;

      
        private string[] _menuItems = { "  Start Game  ", "  Instructions  ", "  Exit  " };

       
        public Menu()
        {
            _selectedIndex = 0; // default selection = first item
        }

       
        public MenuOption Show()
        {
            Console.Clear();
            Console.CursorVisible = false;

            while (true)
            {
                // Draw the full menu 
                DrawMenu();

                ConsoleKey key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.UpArrow)
                {
                    // Move selection up (wrap around)
                    _selectedIndex--;
                    if (_selectedIndex < 0)
                        _selectedIndex = _menuItems.Length - 1;
                }
                else if (key == ConsoleKey.DownArrow)
                {
                    // Move selection down 
                    _selectedIndex++;
                    if (_selectedIndex >= _menuItems.Length)
                        _selectedIndex = 0;
                }
                else if (key == ConsoleKey.Enter)
                {
                    
                    return (MenuOption)_selectedIndex;
                }
            }
        }

        private void DrawMenu()
        {
            Console.Clear();

            int col = 10; // left column for drawing

          
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.SetCursorPosition(col, 2);
            Console.Write("  ____    _    ____      ____    _    __  __ _____ ");
            Console.SetCursorPosition(col, 3);
            Console.Write(" / ___|  / \\  |  _ \\    / ___|  / \\  |  \\/  | ____|");
            Console.SetCursorPosition(col, 4);
            Console.Write("| |     / _ \\ | |_) |  | |  _  / _ \\ | |\\/| |  _|  ");
            Console.SetCursorPosition(col, 5);
            Console.Write("| |___ / ___ \\|  _ <   | |_| |/ ___ \\| |  | | |___ ");
            Console.SetCursorPosition(col, 6);
            Console.Write(" \\____/_/   \\_\\_| \\_\\   \\____/_/   \\_\\_|  |_|_____|");
            Console.ResetColor();

          
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.SetCursorPosition(col + 8, 8);
            Console.Write("~~ 2D Console Car Dodging Game ~~");
            Console.ResetColor();

         
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.SetCursorPosition(col + 6, 10);
            Console.Write("/A\\      [V]");
            Console.SetCursorPosition(col + 6, 11);
            Console.Write("===  VS  ===");
            Console.SetCursorPosition(col + 6, 12);
            Console.Write("| |      [ ]");
            Console.ResetColor();

         
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.SetCursorPosition(col, 14);
            Console.Write(new string('─', 40));
            Console.ResetColor();

           
            for (int i = 0; i < _menuItems.Length; i++)
            {
                Console.SetCursorPosition(col + 10, 16 + (i * 2));

                if (i == _selectedIndex)
                {
                  
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.BackgroundColor = ConsoleColor.Cyan;
                    Console.Write($">> {_menuItems[i]} <<");
                    Console.ResetColor();
                }
                else
                {
                   
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write($"   {_menuItems[i]}   ");
                    Console.ResetColor();
                }
            }

          
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.SetCursorPosition(col, 24);
            Console.Write(new string('─', 40));
            Console.SetCursorPosition(col + 4, 25);
            Console.Write("Use ↑ ↓ to navigate,  Enter to select");
            Console.ResetColor();
        }

        public static void ShowInstructions()
        {
            Console.Clear();
            Console.CursorVisible = false;

            int col = 8;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.SetCursorPosition(col, 2);
            Console.Write("╔══════════════════════════════════════╗");
            Console.SetCursorPosition(col, 3);
            Console.Write("║          HOW  TO  PLAY               ║");
            Console.SetCursorPosition(col, 4);
            Console.Write("╚══════════════════════════════════════╝");
            Console.ResetColor();

            int row = 6;

            WriteInstructionLine(col, row++, ConsoleColor.Cyan, "YOUR CAR:");
            WriteInstructionLine(col, row++, ConsoleColor.White, "   /A\\  ←  This is your car (Player)");
            WriteInstructionLine(col, row++, ConsoleColor.White, "   ===");
            WriteInstructionLine(col, row++, ConsoleColor.White, "   | |");
            row++;

            WriteInstructionLine(col, row++, ConsoleColor.Red, "ENEMY CARS:");
            WriteInstructionLine(col, row++, ConsoleColor.White, "   [V]  ←  These fall from the top");
            WriteInstructionLine(col, row++, ConsoleColor.White, "   ===");
            WriteInstructionLine(col, row++, ConsoleColor.White, "   [ ]");
            row++;

            WriteInstructionLine(col, row++, ConsoleColor.Green, "CONTROLS:");
            WriteInstructionLine(col, row++, ConsoleColor.White, "   ← Left Arrow  = Move left");
            WriteInstructionLine(col, row++, ConsoleColor.White, "   → Right Arrow = Move right");
            row++;

            WriteInstructionLine(col, row++, ConsoleColor.Magenta, "SCORING:");
            WriteInstructionLine(col, row++, ConsoleColor.White, "   Score increases every game tick.");
            WriteInstructionLine(col, row++, ConsoleColor.White, "   Game speeds up as score increases!");
            row++;

            WriteInstructionLine(col, row++, ConsoleColor.Yellow, "GOAL:");
            WriteInstructionLine(col, row++, ConsoleColor.White, "   Dodge [V] enemy cars as long as");
            WriteInstructionLine(col, row++, ConsoleColor.White, "   possible. Don't crash!");
            row++;

            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.SetCursorPosition(col, row + 1);
            Console.Write("   Press any key to return to menu...");
            Console.ResetColor();

            Console.ReadKey(true);
        }

        private static void WriteInstructionLine(int col, int row, ConsoleColor color, string text)
        {
            Console.SetCursorPosition(col, row);
            Console.ForegroundColor = color;
            Console.Write(text);
            Console.ResetColor();
        }
    }
}