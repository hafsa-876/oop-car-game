
using System;
using System.Collections.Generic;
using System.Threading;

namespace CarDodgingGame
{
    public class Game
    {
        private const int RoadLeft = 5;   
        private const int RoadRight = 35;  
        private const int RoadTop = 3;   
        private const int RoadBottom = 28;  
        private const int RoadWidth = RoadRight - RoadLeft; 

     
        private PlayerCar _player;          
        private List<EnemyCar> _enemies;          
        private Random _random;           
        private int _score;            
        private int _enemySpeed;       
        private int _spawnCounter;
        private int _spawnRate;        
        private int _tickCounter;      
        private int _gameDelay;        
        private bool _isRunning;
        private bool _gameOver;

       
        public Game()
        {
            _random = new Random();
            _enemies = new List<EnemyCar>();
            _score = 0;
            _enemySpeed = 1;
            _spawnCounter = 0;
            _spawnRate = 15;   // spawn enemy every 15 ticks
            _tickCounter = 0;
            _gameDelay = 80;   // 80ms per tick (medium speed)
            _isRunning = true;
            _gameOver = false;

            // Create the player car — starts in the middle of the road
            int startX = (RoadLeft + RoadRight) / 2;
            int startY = RoadBottom - 4;             // near the bottom
            _player = new PlayerCar(startX, startY, RoadLeft, RoadRight);
        }

        public void Run()
        {
            
            Console.Clear();
            Console.CursorVisible = false;


            DrawRoad();


            _player.Draw();

            while (_isRunning)
            {
                _player.Erase(); 
                _player.Move();
                _player.Draw();

             
                MoveEnemies();

                SpawnEnemy();

              
                if (CheckCollision())
                {
                    _gameOver = true;
                    _isRunning = false;
                    break;
                }

               
                _score++;
                _tickCounter++;
                ShowScore();

               
                IncreaseDifficulty();


                Thread.Sleep(_gameDelay);
            }

           
            if (_gameOver)
                ShowGameOver();
        }

        private void DrawRoad()
        {
          
            Console.SetCursorPosition(8, 0);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("=== 2D CAR DODGING GAME ===");
            Console.ResetColor();

           
            Console.SetCursorPosition(8, 1);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("Score: 0       Speed: 1");
            Console.ResetColor();

         
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.SetCursorPosition(RoadLeft, RoadTop - 1);
            Console.Write(new string('_', RoadWidth));

          
            for (int row = RoadTop; row <= RoadBottom; row++)
            {
                // Left wall
                Console.SetCursorPosition(RoadLeft, row);
                Console.Write('|');

                // Right wall
                Console.SetCursorPosition(RoadRight, row);
                Console.Write('|');

              
                if (row % 3 == 0)
                {
                    int midX = (RoadLeft + RoadRight) / 2;
                    Console.SetCursorPosition(midX, row);
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.Write(':');
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                }
            }

          
            Console.SetCursorPosition(RoadLeft, RoadBottom + 1);
            Console.Write(new string('-', RoadWidth));

          
            Console.SetCursorPosition(RoadLeft, RoadBottom + 2);
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.Write("  < Arrow Keys to Move >  Avoid [V] Cars!");
            Console.ResetColor();
        }

        private void ShowScore()
        {
            Console.SetCursorPosition(8, 1);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write($"Score: {_score,-6}  Speed: {_enemySpeed}  ");
            Console.ResetColor();
        }
        private void SpawnEnemy()
        {
            _spawnCounter++;

          
            if (_spawnCounter < _spawnRate) return;
            _spawnCounter = 0;

            int minX = RoadLeft + 2;
            int maxX = RoadRight - 2;
            int enemyX = _random.Next(minX, maxX);

         
            EnemyCar newEnemy = new EnemyCar(enemyX, RoadTop, _enemySpeed, RoadBottom);
            _enemies.Add(newEnemy);
        }

        private void MoveEnemies()
        {
           
            List<EnemyCar> toRemove = new List<EnemyCar>();

            foreach (EnemyCar enemy in _enemies)
            { 
                enemy.Erase();

                
                enemy.Move();

                if (enemy.IsOffScreen)
                {
                    toRemove.Add(enemy);
                }
                else
                {
                    
                    enemy.Draw();
                }
            }

          
            foreach (EnemyCar old in toRemove)
            {
                _enemies.Remove(old);
            }
        }
        private bool CheckCollision()
        {
            int[] playerCols = _player.GetHitBoxColumns();
            int[] playerRows = _player.GetHitBoxRows();

            foreach (EnemyCar enemy in _enemies)
            {
                int[] enemyCols = enemy.GetHitBoxColumns();
                int[] enemyRows = enemy.GetHitBoxRows();

               
                bool colOverlap = false;
                foreach (int pc in playerCols)
                    foreach (int ec in enemyCols)
                        if (pc == ec) colOverlap = true;

               
                bool rowOverlap = false;
                foreach (int pr in playerRows)
                    foreach (int er in enemyRows)
                        if (pr == er) rowOverlap = true;

                // Both must overlap for a real collision
                if (colOverlap && rowOverlap)
                    return true;
            }

            return false;
        }
        private void IncreaseDifficulty()
        {
            
            if (_tickCounter % 100 != 0) return;

            
            if (_enemySpeed < 3)
            {
                _enemySpeed++;

               
                foreach (EnemyCar e in _enemies)
                    e.Speed = _enemySpeed;
            }

            if (_spawnRate > 8)
                _spawnRate -= 2;  

            if (_gameDelay > 50)
                _gameDelay -= 5;  
        }

        private void ShowGameOver()
        {
            Console.Clear();
            Console.CursorVisible = false;
            int cx = 12; // left column of the box
            int cy = 6;  // top row of the box

            Console.ForegroundColor = ConsoleColor.Red;
            Console.SetCursorPosition(cx, cy);
            Console.Write("╔══════════════════════════╗");
            Console.SetCursorPosition(cx, cy + 1);
            Console.Write("║                          ║");
            Console.SetCursorPosition(cx, cy + 2);
            Console.Write("║      *** GAME OVER ***   ║");
            Console.SetCursorPosition(cx, cy + 3);
            Console.Write("║                          ║");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.SetCursorPosition(cx, cy + 4);
            Console.Write($"║   Your Score : {_score,-10}║");

            Console.ForegroundColor = ConsoleColor.Red;
            Console.SetCursorPosition(cx, cy + 5);
            Console.Write("║                          ║");
            Console.SetCursorPosition(cx, cy + 6);
            Console.Write("╚══════════════════════════╝");
            Console.ResetColor();

            // Draw options
            Console.SetCursorPosition(cx, cy + 8);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("  [R] Play Again     [Q] Main Menu");
            Console.ResetColor();

            Console.SetCursorPosition(cx, cy + 10);
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("  Use keyboard to select an option.");
            Console.ResetColor();

            // Wait for valid key
            while (true)
            {
                ConsoleKey key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.R)
                {
                    return;
                }
                else if (key == ConsoleKey.Q || key == ConsoleKey.Escape)
                {
                    
                    _shouldReturnToMenu = true;
                    return;
                }
            }
        }

        private bool _shouldReturnToMenu = false;

        public bool ShouldReturnToMenu
        {
            get { return _shouldReturnToMenu; }
        }
    }
}