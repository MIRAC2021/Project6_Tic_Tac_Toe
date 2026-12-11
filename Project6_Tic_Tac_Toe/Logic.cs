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
                //Console.WriteLine("You won on vertical line!");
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
                //Console.WriteLine("You won on diagonal 1!");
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
                //Console.WriteLine("You won on diagonal 2!");
                return true;
            }
            else
            {
                return false;
            }

        }

        public static void PlayTicTacToe(int gridSize, char[,] grid)
        {
            // what are the spaces available
            // if placed 'X', is it going to be a line?
            // place '0' to stop the line
            // or place '0' to create the line

            for (int i = 0; i < gridSize; i++)
            {
                for (int j = 0;  j < gridSize; j++)
                {
                    if (grid[i,j] == 'X')
                    {
                        // check below
                        if (i <  gridSize - 1 && j < gridSize - 1)
                        {
                            if (grid[i + 1, j] == ' ')
                            {
                                grid[i + 1, j] = '0';
                                break;
                            }
                            else if (grid[i, j + 1] == ' ')
                            {
                                grid[i, j + 1] = '0';
                                break;
                            }
                            else if (grid[i + 1, j + 1] == ' ')
                            {
                                grid[i + 1, j + 1] = '0';
                                break;
                            }
                        }
                        //else
                        //{
                        //    Random random = new Random();
                        //    int m = 0;
                        //    m = random.Next[0, gridSize];
                            
                        //}
                    }
                    break;
                }
                break;
            }


        }

        public static void FindEmptySpaceAroundInput(int gridSize, char[,] grid, int inputRow, int inputColumn)
        {


            //return true;
        }
        // if not line
        // find empty space around input
        // check where the input is located -> up/down or middle
        // check if there is space in +1 or -1 row/column based on the up/down/middle
        // place '0' in the first space found -> this can be more advanced

    }


}
