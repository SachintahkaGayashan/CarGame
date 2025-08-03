using System;
using System.Threading;

namespace CarGame
{
    class Program
    {
        static int screenWidth = 20;
        static int screenHeight = 20;
        static int carPosition = screenWidth / 2;
        static bool gameRunning = true;

        static int obstacleX;
        static int obstacleY;

        static Random random = new Random();

        static void Main(string[] args)
        {
            Console.CursorVisible = false;
            Console.SetWindowSize(screenWidth, screenHeight);
            Console.SetBufferSize(screenWidth, screenHeight);

            obstacleY = 0;
            obstacleX = random.Next(1, screenWidth - 2);

            Thread inputThread = new Thread(Input);
            inputThread.Start();

            while (gameRunning)
            {
                DrawFrame();
                UpdateLogic();
                Thread.Sleep(100);
            }

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.SetCursorPosition(screenWidth / 2 - 5, screenHeight / 2);
            Console.Write("GAME OVER");
            Console.ReadKey();
        }

        static void DrawFrame()
        {
            Console.Clear();

            // Draw player car
            Console.SetCursorPosition(carPosition, screenHeight - 2);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("A");

            // Draw obstacle car
            Console.SetCursorPosition(obstacleX, obstacleY);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("V");

            // Draw road boundaries
            for (int i = 0; i < screenHeight; i++)
            {
                Console.SetCursorPosition(0, i);
                Console.Write("|");
                Console.SetCursorPosition(screenWidth - 1, i);
                Console.Write("|");
            }
        }

        static void UpdateLogic()
        {
            obstacleY++;

            // Reset obstacle when off screen
            if (obstacleY >= screenHeight)
            {
                obstacleY = 0;
                obstacleX = random.Next(1, screenWidth - 2);
            }

            // Collision detection
            if (obstacleY == screenHeight - 2 && obstacleX == carPosition)
            {
                gameRunning = false;
            }
        }

        static void Input()
        {
            while (gameRunning)
            {
                if (Console.KeyAvailable)
                {
                    ConsoleKey key = Console.ReadKey(true).Key;

                    if (key == ConsoleKey.LeftArrow && carPosition > 1)
                        carPosition--;

                    else if (key == ConsoleKey.RightArrow && carPosition < screenWidth - 2)
                        carPosition++;
                }

                Thread.Sleep(1);
            }
        }
    }
}
