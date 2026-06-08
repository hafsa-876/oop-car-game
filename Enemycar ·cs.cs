

using System;

namespace CarDodgingGame
{

    public class EnemyCar : GameObject
    
        private int _speed;

        private int _bottomBoundary;

     
        public bool IsOffScreen { get; private set; }

        public EnemyCar(int startX, int startY, int speed, int bottomBoundary)
            : base(startX, startY, 'V', ConsoleColor.Red)
       
        {
            _speed = speed;
            _bottomBoundary = bottomBoundary;
            IsOffScreen = false;
        }

        public int Speed
        {
            get { return _speed; }
            set { _speed = value; }
        }

        public override void Draw()
        {
            
            if (Y < 1 || Y + 2 >= _bottomBoundary) return;

            Console.ForegroundColor = ConsoleColor.Red;

          
            Console.SetCursorPosition(X - 1, Y);
            Console.Write("[V]");

            Console.SetCursorPosition(X - 1, Y + 1);
            Console.Write("===");

          
            Console.SetCursorPosition(X - 1, Y + 2);
            Console.Write("[ ]");

            Console.ResetColor();
        }

        public override void Erase()
        {
            if (Y < 1 || Y + 2 >= _bottomBoundary + 5) return;

            Console.SetCursorPosition(X - 1, Y);
            Console.Write("   ");

            Console.SetCursorPosition(X - 1, Y + 1);
            Console.Write("   ");

            Console.SetCursorPosition(X - 1, Y + 2);
            Console.Write("   ");
        }

        public override void Move()
        {
          
            Y += _speed;

          
            if (Y + 2 >= _bottomBoundary)
            {
                IsOffScreen = true;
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