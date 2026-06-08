
using System;

namespace CarDodgingGame
{
    
    public class GameObject
    {
       

        private int _x;

        private int _y;

        private char _symbol;

      
        private ConsoleColor _color;


        public int X
        {
            get { return _x; }
            set { _x = value; }
        }

        public int Y
        {
            get { return _y; }
            set { _y = value; }
        }

        public char Symbol
        {
            get { return _symbol; }
            set { _symbol = value; }
        }

        public ConsoleColor Color
        {
            get { return _color; }
            set { _color = value; }
        }

        public GameObject(int x, int y, char symbol, ConsoleColor color)
        {
            _x = x;
            _y = y;
            _symbol = symbol;
            _color = color;
        }
        public virtual void Draw()
        {
            // Move cursor to (X, Y) and draw the symbol
            Console.SetCursorPosition(_x, _y);
            Console.ForegroundColor = _color;
            Console.Write(_symbol);
            Console.ResetColor();
        }
        public virtual void Erase()
        {
            Console.SetCursorPosition(_x, _y);
            Console.Write(' ');
        }

     
        public virtual void Move()
        {

        
        public virtual bool CollidesWith(GameObject other)
        {
            // Simple collision
            return (this._x == other._x && this._y == other._y);
        }
    }
}