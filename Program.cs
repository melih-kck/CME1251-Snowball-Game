using System;
using System.Threading;

namespace SnowballGame
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Welcome to Snowball Game!");
            Console.WriteLine();
            Console.WriteLine("GAME PLAYING RULES:");
            Console.WriteLine();
            Console.WriteLine("1. There are two teams: Blue team and Red team. Each team has 2 snowmen and 1 thrower.");
            Console.WriteLine("2. The game is played on an area which has 40*120 squares. There are 3 zones, each of them is 40*40. Teams use their 40*40 part and in the middle, there is a 40*40 Neutral zone.");
            Console.WriteLine("   (3 zones, ordered: [Blue][Neutral][Red])");
            Console.WriteLine("3. For every 3 rounds; all team members are randomly placed. In the neutral zone, 2 vertical walls (with random 3-6 squares length) are also placed randomly.");
            Console.WriteLine("4. For every round; wind speed is determined randomly. Blue and Red teams' throwers throw a snowball to hit the opponent's snowmen. If a team loses 2 snowmen, that team loses the game.");
            Console.WriteLine("5. In each turn; the player enters velocity and angle (with respect to the horizontal reference) to throw a snowball.");
            Console.WriteLine("6. If a team hits his/her own snowman, it disappears.");
            Console.WriteLine("7. If a team hits opponent's thrower, that thrower needs 1-turn rest, he cannot throw in the next turn.");
            Console.WriteLine("8. Game valid values/intervals:");
            Console.WriteLine("   g (gravity constant) = -1");
            Console.WriteLine("   Wind (horizontal force) : -2.00  -  2.00");
            Console.WriteLine("   Snowball throw velocity : 5.00  -  25.00");
            Console.WriteLine("   Snowball throw angle : -85.00  -  85.00");
            Console.WriteLine("9. A snowball can exceed the screen borders, but it is still functional.");
            Console.WriteLine();
            Console.WriteLine("Press ENTER to start the game...");
            Console.ReadLine();


            Console.Clear();
            Console.SetWindowSize(Console.LargestWindowWidth, Console.LargestWindowHeight);
            Console.CursorVisible = false;
            Console.Title = "Snowball Game";
            Console.ForegroundColor = ConsoleColor.White;


            int gameWidth = 120;
            int gameHeight = 44;


            for (int x = 0; x < gameWidth; x++)
            {
                Console.SetCursorPosition(x, 3);
                Console.Write("-");
            }


            int blueThrowerX = 0, blueThrowerY = 0;
            int redThrowerX = 0, redThrowerY = 0;
            int blueSnowman1X = 0, blueSnowman1Y = 0;
            int blueSnowman2X = 0, blueSnowman2Y = 0;
            int redSnowman1X = 0, redSnowman1Y = 0;
            int redSnowman2X = 0, redSnowman2Y = 0;


            bool blueSnowman1Alive = true;
            bool blueSnowman2Alive = true;
            bool redSnowman1Alive = true;
            bool redSnowman2Alive = true;


            bool blueThrowerSkipNext = false;
            bool redThrowerSkipNext = false;


            Random random = new Random();
            double gravity = 1.0;
            double timeStep = 0.04;

            int currentRound = 1;
            int currentTurn = 1;


            int wall1X = 0, wall1Y = 0, wall1Height = 0;
            int wall2X = 0, wall2Y = 0, wall2Height = 0;
            double windSpeed = 0;


            bool repositionNeeded = true;
            bool firstPlacement = true;


            while (true)
            {

                if (repositionNeeded)
                {

                    blueThrowerX = random.Next(0, 40);
                    blueThrowerY = random.Next(4, gameHeight);

                    if (firstPlacement)
                    {

                        do
                        {
                            blueSnowman1X = random.Next(0, 40);
                            blueSnowman1Y = random.Next(4, gameHeight);
                        } while (blueSnowman1X == blueThrowerX && blueSnowman1Y == blueThrowerY);


                        do
                        {
                            blueSnowman2X = random.Next(0, 40);
                            blueSnowman2Y = random.Next(4, gameHeight);
                        } while ((blueSnowman2X == blueThrowerX && blueSnowman2Y == blueThrowerY) ||
                                 (blueSnowman2X == blueSnowman1X && blueSnowman2Y == blueSnowman1Y));


                        redThrowerX = random.Next(80, gameWidth);
                        redThrowerY = random.Next(4, gameHeight);


                        do
                        {
                            redSnowman1X = random.Next(80, gameWidth);
                            redSnowman1Y = random.Next(4, gameHeight);
                        } while (redSnowman1X == redThrowerX && redSnowman1Y == redThrowerY);


                        do
                        {
                            redSnowman2X = random.Next(80, gameWidth);
                            redSnowman2Y = random.Next(4, gameHeight);
                        } while ((redSnowman2X == redThrowerX && redSnowman2Y == redThrowerY) ||
                                 (redSnowman2X == redSnowman1X && redSnowman2Y == redSnowman1Y));


                        blueSnowman1Alive = true;
                        blueSnowman2Alive = true;
                        redSnowman1Alive = true;
                        redSnowman2Alive = true;
                        firstPlacement = false;
                    }
                    else
                    {

                        if (blueSnowman1Alive)
                        {
                            do
                            {
                                blueSnowman1X = random.Next(0, 40);
                                blueSnowman1Y = random.Next(4, gameHeight);
                            } while (blueSnowman1X == blueThrowerX && blueSnowman1Y == blueThrowerY);
                        }
                        if (blueSnowman2Alive)
                        {
                            do
                            {
                                blueSnowman2X = random.Next(0, 40);
                                blueSnowman2Y = random.Next(4, gameHeight);
                            } while ((blueSnowman2X == blueThrowerX && blueSnowman2Y == blueThrowerY) ||
                                     (blueSnowman1Alive && blueSnowman2X == blueSnowman1X && blueSnowman2Y == blueSnowman1Y));
                        }

                        redThrowerX = random.Next(80, gameWidth);
                        redThrowerY = random.Next(4, gameHeight);

                        if (redSnowman1Alive)
                        {
                            do
                            {
                                redSnowman1X = random.Next(80, gameWidth);
                                redSnowman1Y = random.Next(4, gameHeight);
                            } while (redSnowman1X == redThrowerX && redSnowman1Y == redThrowerY);
                        }
                        if (redSnowman2Alive)
                        {
                            do
                            {
                                redSnowman2X = random.Next(80, gameWidth);
                                redSnowman2Y = random.Next(4, gameHeight);
                            } while ((redSnowman2X == redThrowerX && redSnowman2Y == redThrowerY) ||
                                     (redSnowman1Alive && redSnowman2X == redSnowman1X && redSnowman2Y == redSnowman1Y));
                        }
                    }


                    wall1X = random.Next(40, 80);
                    wall1Height = random.Next(3, 7);
                    wall1Y = random.Next(4, gameHeight - wall1Height + 1);


                    wall2X = random.Next(40, 80);
                    wall2Height = random.Next(3, 7);
                    wall2Y = random.Next(4, gameHeight - wall2Height + 1);

                    while (wall2X == wall1X)
                    {
                        wall2X = random.Next(40, 80);
                    }


                    for (int y = 4; y < gameHeight; y++)
                    {
                        Console.SetCursorPosition(0, y);
                        Console.Write(new string(' ', gameWidth));
                    }


                    Console.ForegroundColor = ConsoleColor.White;
                    for (int i = 0; i < wall1Height; i++)
                    {
                        Console.SetCursorPosition(wall1X, wall1Y + i);
                        Console.Write("#");
                    }
                    for (int i = 0; i < wall2Height; i++)
                    {
                        Console.SetCursorPosition(wall2X, wall2Y + i);
                        Console.Write("#");
                    }


                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.SetCursorPosition(blueThrowerX, blueThrowerY);
                    Console.Write(">");
                    if (blueSnowman1Alive)
                    {
                        Console.SetCursorPosition(blueSnowman1X, blueSnowman1Y);
                        Console.Write("A");
                    }
                    if (blueSnowman2Alive)
                    {
                        Console.SetCursorPosition(blueSnowman2X, blueSnowman2Y);
                        Console.Write("B");
                    }


                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.SetCursorPosition(redThrowerX, redThrowerY);
                    Console.Write("<");
                    if (redSnowman1Alive)
                    {
                        Console.SetCursorPosition(redSnowman1X, redSnowman1Y);
                        Console.Write("C");
                    }
                    if (redSnowman2Alive)
                    {
                        Console.SetCursorPosition(redSnowman2X, redSnowman2Y);
                        Console.Write("D");
                    }


                    Console.ForegroundColor = ConsoleColor.White;
                    Console.SetCursorPosition(113, 0);
                    Console.Write("Round:" + currentRound);

                    repositionNeeded = false;
                }


                int blueSnowmenRemaining = 0;
                if (blueSnowman1Alive) blueSnowmenRemaining++;
                if (blueSnowman2Alive) blueSnowmenRemaining++;

                int redSnowmenRemaining = 0;
                if (redSnowman1Alive) redSnowmenRemaining++;
                if (redSnowman2Alive) redSnowmenRemaining++;


                if (blueSnowmenRemaining == 0 || redSnowmenRemaining == 0)
                {
                    for (int y = 4; y < gameHeight; y++)
                    {
                        Console.SetCursorPosition(0, y);
                        Console.Write(new string(' ', gameWidth));
                    }

                    Console.SetCursorPosition(50, 20);
                    if (blueSnowmenRemaining == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("Red Wins!");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.Write("Blue Wins!");
                    }

                    Console.SetCursorPosition(0, 0);
                    break;
                }


                bool isBlueTeamTurn = currentTurn % 2 == 1;


                if (isBlueTeamTurn && blueThrowerSkipNext)
                {
                    blueThrowerSkipNext = false;
                    currentTurn++;
                    continue;
                }
                if (!isBlueTeamTurn && redThrowerSkipNext)
                {
                    redThrowerSkipNext = false;
                    currentTurn++;
                    currentRound++;
                    Console.SetCursorPosition(113, 0);
                    Console.Write("Round:" + currentRound);

                    if (currentRound > 3)
                    {
                        currentRound = 1;
                        Console.SetCursorPosition(113, 0);
                        Console.Write("Round:" + currentRound);
                        repositionNeeded = true;
                    }

                    continue;
                }


                if (isBlueTeamTurn)
                {
                    windSpeed = random.NextDouble() * 4 - 2;
                }


                if (isBlueTeamTurn)
                    Console.ForegroundColor = ConsoleColor.Blue;
                else
                    Console.ForegroundColor = ConsoleColor.Red;


                Console.SetCursorPosition(110, 1);
                if (isBlueTeamTurn)
                    Console.Write("Turn: Blue");
                else
                    Console.Write("Turn: Red ");


                Console.SetCursorPosition(0, 2);
                Console.WriteLine("Wind: " + Math.Round(windSpeed, 2));


                double throwAngle = 0;
                while (true)
                {
                    Console.SetCursorPosition(0, 0);
                    if (isBlueTeamTurn)
                    {
                        Console.Write("Blue-Angle:          ");
                        Console.SetCursorPosition(12, 0);
                    }
                    else
                    {
                        Console.Write("Red-Angle:          ");
                        Console.SetCursorPosition(11, 0);
                    }


                    throwAngle = Convert.ToDouble(Console.ReadLine());
                    if (throwAngle <= 85 && throwAngle >= -85)
                        break;

                }


                double throwVelocity = 0;
                while (true)
                {
                    Console.SetCursorPosition(0, 1);
                    if (isBlueTeamTurn)
                    {
                        Console.Write("Blue-Velocity:          ");
                        Console.SetCursorPosition(15, 1);
                    }
                    else
                    {
                        Console.Write("Red-Velocity:          ");
                        Console.SetCursorPosition(14, 1);
                    }


                    throwVelocity = Convert.ToDouble(Console.ReadLine());
                    if (throwVelocity <= 25 && throwVelocity >= 5)
                        break;

                }


                double angleInRadians = throwAngle * Math.PI / 180;
                double elapsedTime = 0;


                int throwDirection = 1;
                int currentThrowerX = blueThrowerX;
                int currentThrowerY = blueThrowerY;
                int opponentThrowerX = redThrowerX;
                int opponentThrowerY = redThrowerY;

                if (!isBlueTeamTurn)
                {
                    throwDirection = -1;
                    currentThrowerX = redThrowerX;
                    currentThrowerY = redThrowerY;
                    opponentThrowerX = blueThrowerX;
                    opponentThrowerY = blueThrowerY;
                }


                int previousBallX = currentThrowerX + throwDirection;
                int previousBallY = currentThrowerY;

                Console.ForegroundColor = ConsoleColor.White;


                while (true)
                {


                    double ballX = currentThrowerX + throwDirection + (throwDirection * throwVelocity * Math.Cos(angleInRadians) + windSpeed) * elapsedTime;

                    double ballY = currentThrowerY - throwVelocity * Math.Sin(angleInRadians) * elapsedTime + 0.5 * gravity * Math.Pow(elapsedTime, 2);

                    int ballScreenX = (int)Math.Round(ballX);
                    int ballScreenY = (int)Math.Round(ballY);


                    if (ballScreenX < 0 || ballScreenX >= gameWidth || ballScreenY >= gameHeight)
                        break;


                    if (ballScreenY < 4)
                    {
                        elapsedTime += timeStep;
                        continue;
                    }


                    if (ballScreenX == opponentThrowerX && ballScreenY == opponentThrowerY)
                    {

                        if (isBlueTeamTurn)
                            redThrowerSkipNext = true;
                        else
                            blueThrowerSkipNext = true;

                        if (previousBallX >= 0 && previousBallX < gameWidth && previousBallY >= 4 && previousBallY < gameHeight)
                        {
                            Console.SetCursorPosition(previousBallX, previousBallY);
                            Console.Write(" ");
                        }
                        break;
                    }


                    if (blueSnowman1Alive && ballScreenX == blueSnowman1X && ballScreenY == blueSnowman1Y)
                    {
                        blueSnowman1Alive = false;
                        if (previousBallX >= 0 && previousBallX < gameWidth && previousBallY >= 4 && previousBallY < gameHeight)
                        {
                            Console.SetCursorPosition(previousBallX, previousBallY);
                            Console.Write(" ");
                        }
                        break;
                    }


                    if (blueSnowman2Alive && ballScreenX == blueSnowman2X && ballScreenY == blueSnowman2Y)
                    {
                        blueSnowman2Alive = false;
                        if (previousBallX >= 0 && previousBallX < gameWidth && previousBallY >= 4 && previousBallY < gameHeight)
                        {
                            Console.SetCursorPosition(previousBallX, previousBallY);
                            Console.Write(" ");
                        }
                        break;
                    }


                    if (redSnowman1Alive && ballScreenX == redSnowman1X && ballScreenY == redSnowman1Y)
                    {
                        redSnowman1Alive = false;
                        if (previousBallX >= 0 && previousBallX < gameWidth && previousBallY >= 4 && previousBallY < gameHeight)
                        {
                            Console.SetCursorPosition(previousBallX, previousBallY);
                            Console.Write(" ");
                        }
                        break;
                    }


                    if (redSnowman2Alive && ballScreenX == redSnowman2X && ballScreenY == redSnowman2Y)
                    {
                        redSnowman2Alive = false;
                        if (previousBallX >= 0 && previousBallX < gameWidth && previousBallY >= 4 && previousBallY < gameHeight)
                        {
                            Console.SetCursorPosition(previousBallX, previousBallY);
                            Console.Write(" ");
                        }
                        break;
                    }


                    bool hitWall = false;
                    for (int i = 0; i < wall1Height; i++)
                    {
                        if (ballScreenX == wall1X && ballScreenY == wall1Y + i)
                        {
                            hitWall = true;
                            break;
                        }
                    }

                    if (!hitWall)
                    {
                        for (int i = 0; i < wall2Height; i++)
                        {
                            if (ballScreenX == wall2X && ballScreenY == wall2Y + i)
                            {
                                hitWall = true;
                                break;
                            }
                        }
                    }

                    if (hitWall)
                    {

                        if (previousBallX >= 0 && previousBallX < gameWidth && previousBallY >= 4 && previousBallY < gameHeight)
                        {
                            Console.SetCursorPosition(previousBallX, previousBallY);
                            Console.Write(" ");
                        }
                        break;
                    }


                    Console.SetCursorPosition(ballScreenX, ballScreenY);
                    Console.Write("o");
                    previousBallX = ballScreenX;
                    previousBallY = ballScreenY;
                    elapsedTime += timeStep;
                }


                Console.SetCursorPosition(0, 0);
                Console.Write("                        ");
                Console.SetCursorPosition(0, 1);
                Console.Write("                        ");
                Console.SetCursorPosition(0, 2);
                Console.Write("                        ");

                Thread.Sleep(500);


                for (int y = 4; y < gameHeight; y++)
                {
                    Console.SetCursorPosition(0, y);
                    Console.Write(new string(' ', gameWidth));
                }


                Console.ForegroundColor = ConsoleColor.White;
                for (int i = 0; i < wall1Height; i++)
                {
                    Console.SetCursorPosition(wall1X, wall1Y + i);
                    Console.Write("#");
                }
                for (int i = 0; i < wall2Height; i++)
                {
                    Console.SetCursorPosition(wall2X, wall2Y + i);
                    Console.Write("#");
                }


                Console.ForegroundColor = ConsoleColor.Blue;
                Console.SetCursorPosition(blueThrowerX, blueThrowerY);
                Console.Write(">");
                if (blueSnowman1Alive)
                {
                    Console.SetCursorPosition(blueSnowman1X, blueSnowman1Y);
                    Console.Write("A");
                }
                if (blueSnowman2Alive)
                {
                    Console.SetCursorPosition(blueSnowman2X, blueSnowman2Y);
                    Console.Write("B");
                }


                Console.ForegroundColor = ConsoleColor.Red;
                Console.SetCursorPosition(redThrowerX, redThrowerY);
                Console.Write("<");
                if (redSnowman1Alive)
                {
                    Console.SetCursorPosition(redSnowman1X, redSnowman1Y);
                    Console.Write("C");
                }
                if (redSnowman2Alive)
                {
                    Console.SetCursorPosition(redSnowman2X, redSnowman2Y);
                    Console.Write("D");
                }

                Console.ForegroundColor = ConsoleColor.White;


                currentTurn++;


                if (currentTurn % 2 == 1)
                {
                    currentRound++;
                    Console.SetCursorPosition(113, 0);
                    Console.Write("Round:" + currentRound);


                    if (currentRound > 3)
                    {
                        currentRound = 1;
                        Console.SetCursorPosition(113, 0);
                        Console.Write("Round:" + currentRound);
                        repositionNeeded = true;
                    }
                }
            }
        }
    }
}
