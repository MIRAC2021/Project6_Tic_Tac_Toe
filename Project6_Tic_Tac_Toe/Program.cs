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
            const int MINUSERINPUT = 1;

            Console.WriteLine("Welcome to Tic Tac Toe!");

            while (true) 
            {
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

                    Console.Write("Please enter a number between 1 to 3 for the row where you want to place the 'X': ");
                    row = UI.GetUserIntInput(row, MINUSERINPUT, GRIDSIZE);

                    Console.Write("Please enter a number between 1 to 3 for the column where you want to place the 'X': ");
                    column = UI.GetUserIntInput(column, MINUSERINPUT, GRIDSIZE);

                    // might need a method for this - create while loop that would keep asking for input till the user places it in an empty box
                    if (Logic.IsEmpty(Grid, row - MINUSERINPUT, column - MINUSERINPUT))
                    {
                        Grid[row - MINUSERINPUT, column - MINUSERINPUT] = 'X';
                    }
                    else
                    {
                        Console.Write("Please enter row number where the place is empty: ");
                        row = UI.GetUserIntInput(row, MINUSERINPUT, GRIDSIZE);

                        Console.Write("Please enter column number where the place is empty: ");
                        column = UI.GetUserIntInput(column, MINUSERINPUT, GRIDSIZE);
                    }
                    

                    UI.DisplayGrid(Grid, GRIDSIZE);

                    bool IsALine = Logic.IsLine(GRIDSIZE, Grid);

                    if (IsALine)
                    {
                        Console.WriteLine("You Won!!!");
                        UI.ClearGrid(GRIDSIZE, Grid);

                        break;
                    }
                    else
                    {
                        UI.PlayTicTacToe(GRIDSIZE, Grid);
                        UI.DisplayGrid(Grid, GRIDSIZE);
                    }
                }


                char userInput = UI.AskUserToPlayAgain();

                if (userInput == 'y')
                {
                    Console.Clear();
                }
                else break;
            }
        }

    }

}
