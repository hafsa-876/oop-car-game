
using System;

namespace CarDodgingGame
{
    
    public class PlayerCar : GameObject
    {
       
        private int _leftBoundary;
        private int _rightBoundary;

      
        private int _speed;
        public PlayerCar(int startX, int startY, int leftBoundary, int rightBoundary)
            : base(startX, startY, 'A', ConsoleColor.Cyan)
       
        {
            _leftBoundary = leftBoundary;
            _rightBoundary = rightBoundary;
            _speed = 1; 
        }

        public override void Draw()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;

            //  Row 0:  /A\
            Console.SetCursorPosition(X - 1, Y);
            Console.Write("/A\\");

            //  Row 1:  ===
            Console.SetCursorPosition(X - 1, Y + 1);
            Console.Write("===");

            //  Row 2:  | |
            Console.SetCursorPosition(X - 1, Y + 2);
            Console.Write("| |");

            Console.ResetColor();
        }

        public override void Erase()
        {
            Console.SetCursorPosition(X - 1, Y);
            Console.Write("   ");

            Console.SetCursorPosition(X - 1, Y + 1);
            Console.Write("   ");

            Console.SetCursorPosition(X - 1, Y + 2);
            Console.Write("   ");
     
        // OVERRIDE
    
        public override void Move()
        {
            
            if (!Console.KeyAvailable) return;

            ConsoleKey key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.LeftArrow)
            {
              
                if (X - _speed - 1 > _leftBoundary)
                    X -= _speed;
            }
            else if (key == ConsoleKey.RightArrow)
            {
                
                if (X + _speed + 1 < _rightBoundary)
                    X += _speed;
            }
        }

       
        public int[] GetHitBoxColumns()
        {
            return new int[] { X - 1, X, X + 1 };
        }

        public int[] GetHitBoxRows()
        {
            return new int[] { Y, Y + 1, Y + 2 };
        }
    }
}