using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Numerics;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Project6_Tic_Tac_Toe
{
    public static class Logic
    {
        public static bool IsX(char letter)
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

        public static bool IsEmpty(char[,] grid, int row, int col)
        {
            if (grid[row,col] != ' ')
            {
                return false;
            }
            else return true;
        }

        public static bool IsLine(int gridSize, char[,] grid)
        {
            int counter = 0;
            
            // Middle
            int middle = gridSize / 2;
            for (int i = 0; i < gridSize - 1; i++)
            {
                if (IsX(grid[middle, i]) && grid[middle, i] == grid[middle, i + 1])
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
                //Console.WriteLine("You won on the middle lines!");
                return true;
            }
           
            // Horizontal
            int horizontal_win_count = 0;
            for (int i = 0; i < gridSize - 1; i++)
            {
                counter = 0;
                for (int j = 0; j < gridSize - 1; j++)
                {
                    if (IsX(grid[i,j]) && grid[i, j] == grid[i, j + 1])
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
                //Console.WriteLine("You won on horizontal line !");
                return true;
            }
           
            // Vertical
            int vertical_win_count = 0;
            for (int j = 0; j < gridSize - 1; j++)
            {
                counter = 0;
                for (int i = 0; i < gridSize - 1; i++)
                {
                    if (IsX(grid[i, j]) && grid[i, j] == grid[i + 1, j])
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
                //Console.WriteLine("You won on vertical line!");
                return true;
            }
           
            // Diagonal 1
            for (int i = 0; i < (gridSize - 1); i++)
            {
                if (IsX(grid[i, i]) && grid[i, i] == grid[i + 1, i + 1])
                {
                    counter++;
                }
            }
            if (counter == (gridSize - 1))
            {
                //Console.WriteLine("You won on diagonal 1!");
                return true;
            }

            //Diagonal 2
            counter = 0;
            for (int i = 0; i < (gridSize - 1); i++)
            {
                for (int j = (gridSize - 1); j > 0; j--)
                {
                    if (IsX(grid[i, j]) && grid[i, j] == grid[i + 1, j - 1])
                    {
                        counter++;
                    }
                }
            }

            if (counter == (gridSize + 1))
            {
                //Console.WriteLine("You won on diagonal 2!");
                return true;
            }
            else
            {
                return false;
            }

        }

        public static char[,] PlaceZero(int gridSize, char[,] grid)
        {
            int[][] availableSpaces = FindAllEmptySpaces(gridSize, grid);

            if (availableSpaces.Length > 0)
            {
                Random random = new Random();

                int[] randomPlacement = availableSpaces[random.Next(availableSpaces.Length)];

                int row = randomPlacement[0];
                int col = randomPlacement[1];

                grid[row, col] = '0';
            }
            
            return grid;
        }

        public static int[][] FindAllEmptySpaces(int gridSize, char[,] grid)
        {
            int emptySpaceIndex = 0;

            int[][] emptySpaceArrayIndex = new int[gridSize * gridSize][];

            for (int i = 0; i < gridSize; i++)
            {
                for (int j = 0; j < gridSize; j++)
                {
                    if (grid[i, j] == ' ')
                    {
                        emptySpaceArrayIndex[emptySpaceIndex] = [i,j];
                        emptySpaceIndex++;
                    }
                }
            }

            // can I resize the jaged array?

            return emptySpaceArrayIndex;
        }

        //public static void FindEmptySpaceAroundInput(int gridSize, char[,] grid, int inputRow, int inputColumn)
        //{
        //    int emptySpaceIndex = 0;
        //    int rowValue = 0;
        //    int columnValue = 0;
        //    int[,] rowColumnValues = null;

        //    int[][] emptySpaceArrayIndex = [[emptySpaceIndex], [rowValue, columnValue]];
        //    int[][] empty = new int[emptySpaceIndex][];
        //    //int[,,] EmptySpaceIndex = new int[3,4,5];
        //    int midLine = gridSize / 2;

        //    if (inputRow > midLine)
        //    {
        //        // do this
        //    }

        //    if (grid[inputRow + 1, inputColumn + 1] == ' ')
        //    {
        //        //do this;
        //    }
        //    else if (grid[inputRow, inputColumn + 1] == ' ')
        //    {
        //        // do this
        //    }
        //    else if (grid[inputRow + 1, inputColumn] == ' ')
        //    {
        //        // do this
        //    }

        //    if (grid != null && (inputRow + 1) <= gridSize && (inputColumn + 1) <= gridSize)
        //    {
        //        if (grid[inputRow + 1, inputColumn + 1] == ' ')
        //        {
        //            //do this
        //        }
        //    }


        //    //return true;
        //}
    }
}
