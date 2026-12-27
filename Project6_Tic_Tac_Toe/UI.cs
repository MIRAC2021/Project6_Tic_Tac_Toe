using System;
using System.Collections.Generic;
using System.Data.Common;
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
        /// <summary>
        /// Gets user input and verifies if it is withing the accepatable bounds
        /// </summary>
        /// <param name="minAcceptableValue"></param>
        /// <param name="maxAcceptableValue"></param>
        /// <returns></returns>

        public static int GetUserIntInput(int minAcceptableValue, int maxAcceptableValue)
        {
            int userInput;

            while (true)
            {
                while (!int.TryParse(Console.ReadLine(), out userInput))
                {
                    Console.Write("That wasn't a valid number. Try again: ");
                }

                if (Logic.IsBound(userInput, minAcceptableValue, maxAcceptableValue))
                {
                    break;
                }
                else Console.Write("That wasn't a valid number. Try Again: ");
            }

            return userInput;
        }



        /// <summary>
        /// Ask user to play again
        /// </summary>
        /// <returns>'y' or 'n' chars</returns>
        public static char AskUserToPlayAgain()
        {
            while (true)
            {
                Console.WriteLine("Would you like to play again? y or n");
                string? userInput = Console.ReadLine()?.Trim().ToLowerInvariant();

                if (userInput == "y" || userInput == "n")
                {
                    return userInput[0];

                }

                Console.WriteLine("Invalid input. Please enter 'y' or 'n'.");
            }
        }

        public static void PlayTicTacToe(int gridSize, char[,] grid)
        {
            Console.WriteLine("System Response: ");

            Logic.PlaceZero(gridSize, grid);

        }
    }
}
