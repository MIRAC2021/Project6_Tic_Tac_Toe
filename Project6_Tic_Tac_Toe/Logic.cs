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
        public static void DisplayGrid(char[,] grid, int gridSize)
        {
            for (int i = 0; i < gridSize; i++)
            {
                for (int j = 0; j < gridSize; j++)
                {
                    Console.Write(" " + grid[i, j] + " ");
                    if (j < gridSize - 1)
                    {
                        Console.Write("|");
                    }
                }
                Console.WriteLine();
                if (i < gridSize - 1)
                {
                    Console.WriteLine("------------");
                }
            }
        }

        public static int GetUserIntInput(int userInput)
        {
            
            while (!int.TryParse(Console.ReadLine(), out userInput))
            {
                Console.Write("That wasn't a valid number. Try again: ");
            }

            return userInput;
        }

        public static bool isX(char letter)
        {
            if (char.ToUpper(letter) == 'X')
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        public static bool IsLine(int gridSize, char[,] grid)
        {
            int counter = 0;
            
            // Middle
            int middle = gridSize / 2;
            for (int i = 0; i < gridSize - 1; i++)
            {
                if (isX(grid[middle, i]) && grid[middle, i] == grid[middle, i + 1])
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
           
            // Horizontal
            int horizontal_win_count = 0;
            for (int i = 0; i < gridSize - 1; i++)
            {
                counter = 0;
                for (int j = 0; j < gridSize - 1; j++)
                {
                    if (isX(grid[i,j]) && grid[i, j] == grid[i, j + 1])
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
           
            // Vertical
            int vertical_win_count = 0;
            for (int j = 0; j < gridSize - 1; j++)
            {
                counter = 0;
                for (int i = 0; i < gridSize - 1; i++)
                {
                    if (isX(grid[i, j]) && grid[i, j] == grid[i + 1, j])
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
           
            // Diagonal 1
            for (int i = 0; i < (gridSize - 1); i++)
            {
                if (isX(grid[i, i]) && grid[i, i] == grid[i + 1, i + 1])
                {
                    counter++;
                }
            }
            if (counter == (gridSize - 1))
            {
                Console.WriteLine("You won on diagonal 1!");
                return true;
            }

            //Diagonal 2
            counter = 0;
            for (int i = 0; i < (gridSize - 1); i++)
            {
                for (int j = (gridSize - 1); j > 0; j--)
                {
                    if (isX(grid[i, j]) && grid[i, j] == grid[i + 1, j - 1])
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
                return false;
            }

        }

        public static void PlayTicTacToe()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Ask user to play again
        /// </summary>
        /// <returns>'y' or 'n' chars</returns>
        public static char AskUserToPlayAgain()
        {
            Console.WriteLine("Would you like to play again? y or n");
            char userInput = Convert.ToChar(Console.Read());

            return userInput;

        }

        /// <summary>
        /// Replace current grid values with blanks
        /// </summary>
        /// <param name="gridSize">Size of Grid assuming it is a square</param>
        /// <param name="grid">Char grid</param>
        public static void ClearGrid(int gridSize, char[,] grid)
        {
            for(int i = 0; i < gridSize; i++)
            {
                for(int j = 0; j < gridSize; j++)
                {
                    grid[i, j] = ' ';
                }
            }
        }

    }


}
