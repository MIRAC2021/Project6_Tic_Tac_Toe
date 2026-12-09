using System;
using System.Collections.Generic;
using System.Text;

namespace Project6_Tic_Tac_Toe
{
    internal class Program6
    {
        static void Main(string[] args)
        {
            const int GRIDSIZE = 3;

            Console.WriteLine("Welcome to Tic Tac Toe!");

            char[,] Grid = new char[GRIDSIZE, GRIDSIZE];


            for (int i = 0; i < GRIDSIZE; i++)
            {
                for (int j = 0; j < GRIDSIZE; j++)
                {
                    Grid[i, j] = ' ';
                }

            }

            UI.DisplayGrid(Grid, GRIDSIZE);

            while (true)
            {

                int row = 0;
                int column = 0;

                Console.Write("Please enter the row where you want to place the 'x': ");
                row = UI.GetUserIntInput(row);

                Console.Write("Please enter the column where you want to place the 'x': ");
                column = UI.GetUserIntInput(column);

                // Check if this placement creates a line
                Grid[row - 1, column - 1] = 'X';

                UI.DisplayGrid(Grid, GRIDSIZE);

                bool IsALine = Logic.IsLine(GRIDSIZE, Grid);

                if (IsALine)
                {
                    Console.WriteLine("You Won!!!");
                    UI.ClearGrid(GRIDSIZE, Grid);

                    char userInput = UI.AskUserToPlayAgain();

                    if (userInput == 'y')
                    {
                        Console.Clear();
                    }
                    else break;
                }
                else
                {
                    Logic.PlayTicTacToe(GRIDSIZE, Grid);
                    UI.DisplayGrid(Grid, GRIDSIZE);

                }

            }
        }

    }

}
