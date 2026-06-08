
using System;

namespace CarDodgingGame
{
   
    class Program
    {
        static void Main(string[] args)
        {
            
            SetupConsole();

          
            bool keepRunning = true;

            while (keepRunning)
            {
                // Create and show the main menu
                Menu menu = new Menu();
                Menu.MenuOption choice = menu.Show();

               
                switch (choice)
                {
                    case Menu.MenuOption.StartGame:
                      
                        PlayGameLoop();
                        break;

                    case Menu.MenuOption.Instructions:
                        // Show instructions screen
                        Menu.ShowInstructions();
                        break;

                    case Menu.MenuOption.Exit:
                        // Show a goodbye message and exit
                        ShowExitScreen();
                        keepRunning = false;
                        break;
                }
            }
        }

        private static void PlayGameLoop()
        {
            bool playAgain = true;

            while (playAgain)
            {
                Game game = new Game();
                game.Run();

               
                if (game.ShouldReturnToMenu)
                {
               
                    playAgain = false;
                }
                
            }
        }

      
        private static void SetupConsole()
        {
            Console.Title = "2D Car Dodging Game — OOP Project";
            Console.CursorVisible = false;

           
            try
            {
                Console.SetWindowSize(60, 35);
                Console.SetBufferSize(60, 35);
            }
            catch
            {
                
            }

            Console.BackgroundColor = ConsoleColor.Black;
            Console.Clear();
        }

      
        private static void ShowExitScreen()
        {
            Console.Clear();

            int col = 12;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.SetCursorPosition(col, 8);
            Console.Write("╔══════════════════════════╗");
            Console.SetCursorPosition(col, 9);
            Console.Write("║                          ║");
            Console.SetCursorPosition(col, 10);
            Console.Write("║    Thanks for playing!   ║");
            Console.SetCursorPosition(col, 11);
            Console.Write("║                          ║");
            Console.SetCursorPosition(col, 12);
            Console.Write("║   2D Car Dodging Game    ║");
            Console.SetCursorPosition(col, 13);
            Console.Write("║   OOP Project — C#       ║");
            Console.SetCursorPosition(col, 14);
            Console.Write("║                          ║");
            Console.SetCursorPosition(col, 15);
            Console.Write("╚══════════════════════════╝");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.SetCursorPosition(col, 17);
            Console.Write("    Closing in 2 seconds...");
            Console.ResetColor();

            System.Threading.Thread.Sleep(2000);
            Console.CursorVisible = true;
        }
    }
}