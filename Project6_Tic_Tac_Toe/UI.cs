using System;
using System.Collections.Generic;
using System.Text;


namespace Project6_Tic_Tac_Toe
{
    internal class UI
    {
        static void Main(string[] args)
        {
            const int GRIDSIZE = 3;

            Console.WriteLine("Welcome to Tic Tac Toe!");

            char[,] Grid = new char[GRIDSIZE, GRIDSIZE];


            for(int i = 0; i < GRIDSIZE; i++)
            {
                for(int j = 0; j<GRIDSIZE; j++)
                {
                    Grid[i,j] = ' ';
                }

            }

            Logic.DisplayGrid(Grid, GRIDSIZE);

            while (true) 
            {

                int row = 0;
                int column = 0;

                Console.Write("Please enter the row where you want to place the 'x': ");
                row = Logic.GetUserIntInput(row);

                Console.Write("Please enter the column where you want to place the 'x': ");
                column = Logic.GetUserIntInput(column);

                // Check if this placement creates a line
                Grid[row - 1, column - 1] = 'X';

                Logic.DisplayGrid(Grid, GRIDSIZE);

                bool IsALine = Logic.IsLine(GRIDSIZE, Grid);

                if (IsALine)
                {
                    Console.WriteLine("You Won!!!");
                    Logic.ClearGrid(GRIDSIZE, Grid);

                    char userInput = Logic.AskUserToPlayAgain();

                    if (userInput == 'y')
                    {
                        Console.Clear();
                    }
                    else break;
                }
            }
        }
    }
}
