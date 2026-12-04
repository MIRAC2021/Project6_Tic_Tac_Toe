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

            Console.WriteLine("Welcome to Tic Tac Toe!\n Please use arrow keys to place your symbol X.");

            char[,] Grid = new char[GRIDSIZE, GRIDSIZE];

            Grid[0, 0] = 'x';

            Logic.DisplayGrid(Grid, GRIDSIZE);

            Logic.GetPlacementInput();



        }
    }
}
