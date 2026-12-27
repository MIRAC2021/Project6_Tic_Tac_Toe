using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Numerics;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Project6_Tic_Tac_Toe
{
    public static class Logic
    {
        public static bool IsLetter(char letter, char inputLetter)
        {
            if (char.ToUpper(letter) == char.ToUpper(inputLetter))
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

        public static bool IsLine(int gridSize, char[,] grid, char letter)
        {
            
            if (CheckHorizontal(gridSize, grid, letter) == true || CheckVertical(gridSize, grid, letter) == true|| CheckDiagonals(gridSize, grid, letter) == true)
                return true;

            return false;
        }

        public static bool CheckHorizontal(int gridSize, char[,] grid, char letter)
        {
            for (int i = 0; i < gridSize; i++)
            {
                char firstLetter = grid[i, 0];
                if (firstLetter != letter)
                    continue;

                bool rowWinCounter = true;
                for (int j = 0; j < gridSize; j++)
                {
                    if (grid[i,j] != firstLetter)
                    {
                        rowWinCounter = false;
                        break;
                    }
                }
                if (rowWinCounter)
                    return true;
            }
            return false;
        }

        public static bool CheckVertical(int gridSize, char[,] grid, char letter)
        {
            for (int j = 0; j < gridSize; j++)
            {
                char firstLetter = grid[0, j];
                if (firstLetter != letter)
                    continue;

                bool columnWin = true;
                for (int i = 0; i < gridSize; i++)
                {
                    if (grid[i, j] != firstLetter)
                    {
                        columnWin = false;
                        break;
                    }
                }
                if (columnWin)
                    return true;
            }
            return false;
        }

        public static bool CheckDiagonals(int gridSize, char[,] grid, char letter)
        {
            char diagFirst = grid[0,0];

            if (diagFirst == letter)
            {
                bool DiagonalWin = true;
                for (int i = 0; i < gridSize; i++)
                {
                    if (grid[i, i] != diagFirst)
                    {
                        DiagonalWin = false;
                        break;
                    }
                }
                if (DiagonalWin)
                {
                    return true;
                }
            }

            char diagSecond = grid[0, gridSize-1];
            if (diagSecond == letter)
            {
                bool DiagonalWin = true;
                for (int i = gridSize-1; i >= 0; i--)
                {
                    if (grid[gridSize - i -1, i] != diagSecond)
                    {
                        DiagonalWin = false;
                        break;
                    }
                }
                if (DiagonalWin)
                {
                    return true;
                }
            }
            return false;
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

            Array.Resize(ref emptySpaceArrayIndex, emptySpaceIndex);

            return emptySpaceArrayIndex;
        }

        public static bool IsBound(int userInput, int minValue, int maxValue)
        {
            if (userInput >= minValue && userInput <= maxValue)
            {
                return true;
            }
            else return false;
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
