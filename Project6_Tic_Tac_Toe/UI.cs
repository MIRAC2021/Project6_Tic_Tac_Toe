using System;
using System.Collections.Generic;
using System.Text;


namespace Project6_Tic_Tac_Toe
{
    internal class UI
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
            for (int i = 0; i < gridSize; i++)
            {
                for (int j = 0; j < gridSize; j++)
                {
                    grid[i, j] = ' ';
                }
            }
        }

    }
}
