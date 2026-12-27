using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
//using Constants.cs;

namespace Project6_Tic_Tac_Toe
{
    internal class Program6
    {
        const int GRIDSIZE = 3;
        const int MINUSERINPUT = 1;
        const char inputX = 'X';
        const char gameResponseO = '0';
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Tic Tac Toe!");

            while (true) 
            {
                char[,] Grid = new char[GRIDSIZE, GRIDSIZE];

                Logic.ClearGrid(GRIDSIZE, Grid);

                UI.DisplayGrid(Grid, GRIDSIZE);

                while (true)
                {
                    int row = 0;
                    int column = 0;

                    Console.Write("Please enter a number between 1 to 3 for the row where you want to place the " + inputX + ": ");
                    row = UI.GetUserIntInput(MINUSERINPUT, GRIDSIZE);

                    Console.Write("Please enter a number between 1 to 3 for the column where you want to place the "+ inputX + ": ");
                    column = UI.GetUserIntInput(MINUSERINPUT, GRIDSIZE);

                    while (true) 
                    {
                        if (Logic.IsEmpty(Grid, row - MINUSERINPUT, column - MINUSERINPUT))
                        {
                            Grid[row - MINUSERINPUT, column - MINUSERINPUT] = inputX;
                            break;
                        }
                        else
                        {
                            Console.Write("Please enter row number where the place is empty: ");
                            row = UI.GetUserIntInput(MINUSERINPUT, GRIDSIZE);

                            Console.Write("Please enter column number where the place is empty: ");
                            column = UI.GetUserIntInput(MINUSERINPUT, GRIDSIZE);
                        }
                    }
                    
                    

                    UI.DisplayGrid(Grid, GRIDSIZE);

                    bool IsALine = Logic.IsLine(GRIDSIZE, Grid, inputX);

                    if (IsALine)
                    {
                        Console.WriteLine("You Won!!!");
                        Logic.ClearGrid(GRIDSIZE, Grid);

                        break;
                    }
                    else
                    {
                        UI.PlayTicTacToe(GRIDSIZE, Grid);
                        UI.DisplayGrid(Grid, GRIDSIZE);
                        IsALine = Logic.IsLine(GRIDSIZE, Grid, gameResponseO);
                        if (IsALine)
                        {
                            Console.WriteLine("You lost! Try again!");
                            break;
                        }
                    }

                    int[][] emptySpaces = Logic.FindAllEmptySpaces(GRIDSIZE, Grid);

                    if (emptySpaces.Length == 0)
                    {
                        Console.WriteLine("Board is full — it's a draw!");

                        break;
                    }
                }


                char userInput = UI.AskUserToPlayAgain();

                if (userInput == 'n')
                {
                    break;
                }

                Console.Clear();
            }
        }

    }

}
