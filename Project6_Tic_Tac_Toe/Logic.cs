using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Numerics;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Project6_Tic_Tac_Toe
{
    public static class Logic
    {
        //public static void GeneratorGrid(int gridSize) //is there a way to ask/change data type for generating different grids
        //{
        //    char[,] Grid = new char [gridSize, gridSize];
        //    return Grid;
        //}

        public static void DisplayGrid(char[,] grid, int gridSize)
        {
            //for (int i = 0; i < gridSize; i++)
            //{
            //    for (int j = 0; j < gridSize; j++)
            //    {
            //        Console.Write(grid[i, j] + " ");
            //        if ( j == gridSize - 1)
            //        {
            //            Console.Write("|");
            //        }
            //    }
            //    //if (i == gridSize - 1)
            //    //{
            //    //    Console.WriteLine("----------");
            //    //}
            //}

         

            int origRow;
            int origCol;

            Console.Clear();
            Console.SetCursorPosition(0, 0);

            //protected static void WriteAt(string s, int x, int y)
            //{
            //    try
            //    {
            //        Console.SetCursorPosition(origCol + x, origRow + y);
            //        Console.Write(s);
            //    }
            //    catch (ArgumentOutOfRangeException e)
            //    {
            //        Console.Clear();
            //        Console.WriteLine(e.Message);
            //    }
            //}

            // Clear the screen, then save the top and left coordinates.
            //Console.Clear();
            //    origRow = Console.CursorTop;
            //    origCol = Console.CursorLeft;

            //    // Draw the left side of a 5x5 rectangle, from top to bottom.
            //    WriteAt("+", 0, 0);
            //    WriteAt("|", 0, 1);
            //    WriteAt("|", 0, 2);
            //    WriteAt("|", 0, 3);
            //    WriteAt("+", 0, 4);

            //    // Draw the bottom side, from left to right.
            //    WriteAt("-", 1, 4); // shortcut: WriteAt("---", 1, 4)
            //    WriteAt("-", 2, 4); // ...
            //    WriteAt("-", 3, 4); // ...
            //    WriteAt("+", 4, 4);

            //    // Draw the right side, from bottom to top.
            //    WriteAt("|", 4, 3);
            //    WriteAt("|", 4, 2);
            //    WriteAt("|", 4, 1);
            //    WriteAt("+", 4, 0);

            //    // Draw the top side, from right to left.
            //    WriteAt("-", 3, 0); // shortcut: WriteAt("---", 1, 0)
            //    WriteAt("-", 2, 0); // ...
            //    WriteAt("-", 1, 0); // ...
            //                        //
            //    WriteAt("All done!", 0, 6);
            //    Console.WriteLine();
            //}
                
        }

        //public static int GetUserInput()
        //{
        //    Console.Write("Please enter the row and column where you want to place the 'x': ");
        //    int row = 0;
        //    int column = 0;
        //    while (!int.TryParse(Console.ReadLine(), out row))
        //    {
        //        Console.Write("That wasn't a valid number. Try again: ");
        //    }
        //    while (!int.TryParse(Console.ReadLine(), out column))
        //    {
        //        Console.Write("That wasn't a valid number. Try again: ");
        //    }

        //    return (row, column);
        //}

        public static void GetPlacementInput() // Rewrite this  
        {
            ConsoleKeyInfo keyInfo;

            while ((keyInfo = Console.ReadKey(true)).Key != ConsoleKey.Enter)
            {
                switch (keyInfo.Key)
                {
                    case ConsoleKey.UpArrow:
                        Console.WriteLine("Up arrow pressed");
                        break;
                    case ConsoleKey.DownArrow:
                        Console.WriteLine("Down arrow pressed");
                        break;
                    case ConsoleKey.LeftArrow:
                        Console.WriteLine("Left arrow pressed");
                        break;
                    case ConsoleKey.RightArrow:
                        Console.WriteLine("Right arrow pressed");
                        break;
                    case ConsoleKey.Escape:
                        return;
                }

            }    

        }

        public static bool IsLine(int gridSize, char[,] grid)
        {
            int counter = 0;
            
            // Middle
            int middle = gridSize / 2;
            for (int i = 0; i < gridSize - 1; i++)
            {
                if (grid[middle, i] == grid[middle, i + 1])
                {
                    counter++;
                }
                if (grid[i, middle] == grid[i + 1, middle])
                {
                    counter++;
                }

            }
            if (counter == 2 * (gridSize - 1))
            {
                Console.WriteLine("You won on the middle lines!");
                return true;
            }
            //else
            //{
            //    Console.WriteLine("You lost on the middle line.");
            //    return false;
            //}
           
            // Horizontal
            int horizontal_win_count = 0;
            for (int i = 0; i < gridSize - 1; i++)
            {
                counter = 0;
                for (int j = 0; j < gridSize - 1; j++)
                {
                    if (grid[i, j] == grid[i, j + 1])
                    {
                        counter++;
                    }
                }
                if (counter == (gridSize - 1))
                {
                    horizontal_win_count++;
                }
            }

            if (horizontal_win_count > 0)
            {
                Console.WriteLine("You won on horizontal line !");
                return true;
            }
            //else
            //{
            //    Console.WriteLine("You lost on horizontal line.");
            //    balance -= bet;
            //}
           
            // Vertical
            int vertical_win_count = 0;
            for (int j = 0; j < gridSize - 1; j++)
            {
                counter = 0;
                for (int i = 0; i < gridSize - 1; i++)
                {
                    if (grid[i, j] == grid[i + 1, j])
                    {
                        counter++;
                    }
                }
                if (counter == (gridSize - 1))
                {
                    vertical_win_count++;
                }

            }
            if (vertical_win_count > 0)
            {
                Console.WriteLine("You won on vertical line!");
                return true;
            }
            //else
            //{
            //    Console.WriteLine("You lost on vertical line.");
            //    balance -= bet;
            //}
           
            // Diagonal 1
            for (int i = 0; i < (gridSize - 1); i++)
            {
                if (grid[i, i] == grid[i + 1, i + 1])
                {
                    counter++;
                }
            }
            if (counter == (gridSize - 1))
            {
                Console.WriteLine("You won on diagonal 1!");
                return true;
            }
            //else
            //{
            //    Console.WriteLine("You lost on diagonal 1.");
            //    balance -= bet;
            //}

            //Diagonal 2
            counter = 0;
            for (int i = 0; i < (gridSize - 1); i++)
            {
                for (int j = (gridSize - 1); j > 0; j--)
                {
                    if (grid[i, j] == grid[i + 1, j - 1])
                    {
                        counter++;
                    }
                }
            }

            if (counter == (gridSize + 1))
            {
                Console.WriteLine("You won on diagonal 2!");
                return true;
            }
            else
            {
                Console.WriteLine("You lost on diagonal 2.");
                return false;
            }

        }

        public static void PlayTicTacToe()
        {
            throw new NotImplementedException();
        }

        public static void AskUserToPlayAgain()
        {
            Console.WriteLine("Would you like to play again? y or n");
            string? userInput = Console.ReadLine();
            if(userInput != null)
            {
                //if (userInput == 'y')
                //{
                //    Console.Clear();
                //}
                //else return;
            }
        }

    }


}
