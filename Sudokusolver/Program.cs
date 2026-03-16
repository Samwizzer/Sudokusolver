
using System;
using System.Diagnostics;
using System.ComponentModel;
using System.Globalization;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;
using System.Xml.XPath;
using System.Text.RegularExpressions;
using System.ComponentModel.Design;
using System.Data;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;

class SudokuSolver
{
    public static void Main()
    {


        // Sudoku strings to be solved:
        string one = "0 0 3 0 2 0 6 0 0 9 0 0 3 0 5 0 0 1 0 0 1 8 0 6 4 0 0 0 0 8 1 0 2 9 0 0 7 0 0 0 0 0 0 0 8 0 0 6 7 0 8 2 0 0 0 0 2 6 0 9 5 0 0 8 0 0 2 0 3 0 0 9 0 0 5 0 1 0 3 0 0";
        string two = "2 0 0 0 8 0 3 0 0 0 6 0 0 7 0 0 8 4 0 3 0 5 0 0 2 0 9 0 0 0 1 0 5 4 0 8 0 0 0 0 0 0 0 0 0 4 0 2 7 0 6 0 0 0 3 0 1 0 0 7 0 4 0 7 2 0 0 4 0 0 6 0 0 0 4 0 1 0 0 0 3";
        string three = "0 0 0 0 0 0 9 0 7 0 0 0 4 2 0 1 8 0 0 0 0 7 0 5 0 2 6 1 0 0 9 0 4 0 0 0 0 5 0 0 0 0 0 4 0 0 0 0 5 0 7 0 0 9 9 2 0 1 0 8 0 0 0 0 3 4 0 5 9 0 0 0 5 0 7 0 0 0 0 0 0";
        string four = "0 3 0 0 5 0 0 4 0 0 0 8 0 1 0 5 0 0 4 6 0 0 0 0 0 1 2 0 7 0 5 0 2 0 8 0 0 0 0 6 0 3 0 0 0 0 4 0 1 0 9 0 3 0 2 5 0 0 0 0 0 9 8 0 0 1 0 2 0 6 0 0 0 8 0 0 6 0 0 2 0";
        string five = "0 2 0 8 1 0 7 4 0 7 0 0 0 0 3 1 0 0 0 9 0 0 0 2 8 0 5 0 0 9 0 4 0 0 8 7 4 0 0 2 0 8 0 0 3 1 6 0 0 3 0 2 0 0 3 0 2 7 0 0 0 6 0 0 0 5 6 0 0 0 0 8 0 7 6 0 5 1 0 9 0";
        string[] puzzels = { one, two, three, four, five };


        //Streamwriter for writing data to file
        if (!Directory.Exists(@"Data"))
        {
            Directory.CreateDirectory(@"Data");
        }

        using StreamWriter tot = File.CreateText(@"Data\RuntimeFC.txt");

        //Create a txt file to document the solving process
        string path = " RuntimeFC.txt";
        using StreamWriter sw = File.CreateText(path);

        // Variables for documenting 
        List<long> runs = new List<long>();
        List<int> all_swaps = new List<int>();
        List<int> all_loops = new List<int>();

        foreach (string puzzle in puzzels)
        {
            Stopwatch clock = new Stopwatch();
            
            Sudoku s = new Sudoku(puzzle);

            clock.Start();

            s.NodeConsistency();
            Sudoku? solved = s.BackTracking(0, 0);
            if (solved != null)
            {
                clock.Stop();
                Console.WriteLine("The program took " + clock.ElapsedMilliseconds.ToString()+ "ms to complete this sudoku. \n");
                solved.Print();
            
            }
            else { Console.WriteLine(" this Sudoku has no solution"); };
        }
 

    }





    public static bool ForwardCheck(Sudoku sudoku, int xi, int yi)
    {

        int iOriginalValue = sudoku.Get(xi, yi).n;

        // Iterate through every row
        for(int iCurrRow = 0; iCurrRow < 9; iCurrRow++)
        {

            // Iterate through every cell
            for (int iCurrColumn = 0; iCurrColumn < 9; iCurrColumn++)
            {
                if (iCurrRow == yi && iCurrColumn == xi)
                    continue;

                bool bHasDomain = false;

                // Try every possible number
                for (int iCurrValue = 1; iCurrValue <= 9; iCurrValue++)
                {
                    // Create temporary copy of the cell
                    Sudoku.Cell oTempCell = sudoku.Get(iCurrColumn, iCurrRow);

                    // Check if the current value is in the domain of the cell
                    bool bExistsIn = oTempCell.aDomain.Contains(iCurrValue);

                    // If the current value is present in the domain of the cell, try assigning the value to the cell and check whether all constraints are satisfied
                    if (bExistsIn)
                    {
                        bool bSatisfies = sudoku.Satisfaction(xi, yi, iOriginalValue, iCurrColumn, iCurrRow, iCurrValue);

                        if (!bSatisfies)
                        {
                            sudoku.Get(iCurrColumn, iCurrRow).removeFromDomain(iCurrValue);
                        }
                        else
                        {
                            bHasDomain = true;
                        }

                    }

                }
                if (!bHasDomain)
                {
                    return false;
                }
            }
        }
        return true;

    }



    public class Sudoku //Sudoku Object class
    {
        public Block[,] Blocks;

        public int eval = 163;

        public Sudoku(String? s) //Constructing a sudoku from a string, or an empty sudoku if no string is given
        {
            // Construct the framework of a sudoku
            Blocks = new Block[3, 3];

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Blocks[i, j] = new Block(null);
                }
            }

            //Fill the sudoku if a string is given
            if (s != null)
            {
                string[] input = s.Split(' ');
                for (int i = 0; i < 9; i++)
                {
                    for (int j = 0; j < 9; j++)
                    {
                        int iValue = int.Parse(input[(9 * i) + j]);
                        if (iValue != 0)
                        {
                            // This also shrinks the domain to the set value
                            this.Get(i, j).SetValue(iValue);
                        }
                        else
                        {
                            this.Get(i, j).n = 0;
                        }
                    }
                }
            }
        }
        public Sudoku? BackTracking(int x, int y)
        {
            // Check if this is the last cell, as we have to stop the backtracking process in that case.
            if (x == 8 && y == 9) /* !!!!! */
            {
                return this;
            }

            // If the end of the column has been reached, move on to the next row.
            if (y == 9)
            {
                x++; // Move on to the next row
                y = 0; // Reset the column counter to 0 
            }

            // Check if the cell already has a value. If it does, move on to the next cell.
            if (this.Get(x, y).n != 0)
            {
                return this.BackTracking(x, y + 1);
            }

            // Select the current cell from the sudoku
            Cell oCurrentCell = Get(x, y);

            // Iterate 9 times (in ascending order) and try to fill the cell with every possible value
            for (int i = 1; i <= 9; i++)
            {
                // Check if the current number is in the domain of the cell. It has to be, or we should immediately return null.
                if (oCurrentCell.contains(i))
                {
                    // Create a copy of the current sudoku (as it will be modified)
                    Sudoku oSudokuCopy = new Sudoku(null);
                    for (int g = 0; g < 3; g++)
                    {
                        for (int h = 0; h < 3; h++)
                        {
                            oSudokuCopy.Blocks[g, h] = this.Blocks[g, h].Clone();
                        }
                    }

                    // Assign the currenyt value to the cell inside the new sudoku
                    oSudokuCopy.Get(x, y).SetValue(i);


                    // Do the forward checking. If this returns false, we continue to the next iteration
                    if (!ForwardCheck(oSudokuCopy, x, y))
                    {
                        continue;
                    }

                    // Execute the chronological backtracking on the next cell. If this yields a result, then this means the sudoku was solved. Return the solved sudoku object.
                    Sudoku? oCompletedSudoku = oSudokuCopy.BackTracking(x, y + 1);
                    if (oCompletedSudoku != null)
                    {
                        return oCompletedSudoku;
                    }
                }
            }
            return null;

        }

        public Cell Get(int iX, int iY)
        {
            // Some checks to make sure the given coordinates are valid
            if (iX > 8 || iX < 0 || iY > 8 || iY < 0)
            {
                // Invalid values supplied; return null
                return null;
            }

            // Get the block coordinates that our cell is located in
            int iBlockX = iX / 3;
            int iBlockY = iY / 3;

            // Select the block containing our cell
            Block oBlock = this.Blocks[iBlockX, iBlockY];

            // Get the position of the cell in the block
            int iCellX = iX % 3;
            int iCellY = iY % 3;

            // Select and return the cell inside the selected block
            return oBlock.cells[iCellX, iCellY];
        }

        public static bool Neighbour(int x1, int y1, int x2, int y2)
        {
            //If it is the same cell
            if (x1 == x2 && y1 == y2)
            {
                //not a neighbour
                return false;
            }

            //if in the same column or row
            if (x1 == x2 || y1 == y2)
            {
                // they are neighbours
                return true;
            }

            int blockx1 = x1 / 3;
            int blocky1 = y1 / 3;
            int blockx2 = x2 / 3;
            int blocky2 = y2 / 3;

            //if in the same block
            if (blockx1 == blockx2 && blocky1 == blocky2)
            {
                //are neighbours
                return true;
            }

            //if none of the above, they are independent
            return false;
        }


        public bool Satisfaction(int x1, int y1, int v1, int x2, int y2, int v2)
        {

            if (!Get(x1, y1).aDomain.Contains(v1)) { return false; }
            if (!Get(x2, y2).aDomain.Contains(v2)) { return false; }

            if (x1 == x2 && y1 == y2)
            {
                if (v1 != v2) { return false; }

                for (int iCol = 0; iCol < 9; iCol++)
                {
                    for (int iRow = 0; iRow < 9; iRow++)
                    {
                        if (iCol == x1 && iRow == y2) 
                            continue;

                        int iValue = Get(iCol, iRow).n;
                        if (iValue == 0) 
                            continue;

                        if (!Satisfaction(x1, y1, v1, iCol, iRow, Get(iCol, iRow).n))
                        {
                            return false;
                        }
                        
                    }

                }

                return true;
            }
            if (!Neighbour(x1, y1, x2, y2))
            { return true; }

            return v1 != v2;
        }

        public void NodeConsistency()
        {
            // Loop over every col
            for (int iColumn = 0; iColumn < 9; iColumn++)
            {
                // Loop over every row
                for (int iRow = 0; iRow < 9; iRow++)
                {
                    // Check every possibility in the domain
                    for (int iCurrentValue = 1; iCurrentValue <= 9; iCurrentValue++)
                    {
                        if (!Get(iColumn, iRow).aDomain.Contains(iCurrentValue))
                            continue;

                        //  Check if constraints are satisfied
                        if (!Satisfaction(iColumn, iRow, iCurrentValue, iColumn, iRow, iCurrentValue))
                        {
                            // Not satisfied, remove value from domain
                            Get(iColumn, iRow).removeFromDomain(iCurrentValue);
                        }
                    }
                }
            }
        }

        public class Block //Block Class for constructing the sudoku. Each Block consists of 9 Cells with either a fixated value or a variable value.
        {
            public Cell[,] cells;

            public Block(Block? b)
            {
                if (b != null)
                {
                    this.cells = b.cells;                
                }
                else
                {
                    cells = new Cell[3, 3];

                    for (int i = 0; i < 3; i++)
                    {
                        for (int j = 0; j < 3; j++)
                        {
                            cells[i, j] = new Cell();

                        }
                    }

            
                }
            }

            public Block Clone()
            {
                Cell[,] clonedCells = new Cell[3, 3];
                Block result = new Block(null);
                for (int x = 0; x < 3; x++)
                {
                    for (int y = 0; y < 3; y++)
                    {
                        result.cells[x, y].aDomain = (int[])this.cells[x, y].aDomain.Clone();
                        result.cells[x, y].n = this.cells[x, y].n;
                    }
                }

                return result;
            }

            public void Swap(int i, int j) // Helper function for swapping 2 cells
            {
                int temp = cells[i / 3, i % 3].n;
                cells[i / 3, i % 3].n = cells[j / 3, j % 3].n;
                cells[j / 3, j % 3].n = temp;
            }
        }
        public class Cell //Cell class that is the smallest unit of a sudoku
        {
            // The domain, which is a list of integers. Every integer in this list represents a possible value the cell can have.
            // By default, every value possible (inclusive range from 1-9) is present in the domain 
            // !TODO: Check if we should actually initialize the domain empty or containing all 9 possibilities **********************************
            public int[] aDomain = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

            public int n;
            public Cell(int n = 0)
            {
                if (n == 0)
                {
                    this.n = 0;
                    return;
                }
                else
                    this.SetValue(n);
            }

            // Sets the value of the cell to the specified value. Also removes all other values from the domain 
            public void SetValue(int iNewValue)
            {
                // Iterate through all values currently in the domain
                foreach (int iCurrentValue in this.aDomain)
                {
                    // Check if the current value from the domain is actually the new value we are assigning to the cell
                    if (iCurrentValue != iNewValue)
                    {
                        // If the current value is not the newly assigned value, remove the current value from the domain list
                        this.aDomain = removeFromDomain(iCurrentValue);
                    }
                    // Set the value of the current cell to the newly assigned value
                }
                this.n = iNewValue;
            }

            // Check if the domain of the cell contains the specified value
            public bool contains(int iValueToCheck)
            {
                return this.aDomain.Contains(iValueToCheck);
            }


            /**
             * Function to remove an element from the domain of the current cell by value.
             * Returns a copy of the initial list with the specified value removed.
             */
            public int[] removeFromDomain(int iValToRemove)
            {
                return this.aDomain.Where(val => val != iValToRemove).ToArray();
            }
        }




        public void Print(bool bToFile = false) // Helper function to print the sudoku
        {

            string sSudoku = "";

            for (int x = 1; x <= 9; x++)
            {
                for (int y = 1; y <= 9; y++)
                {
                    int iCurrentValue = this.Get(x - 1, y - 1).n;
                    sSudoku += " " + iCurrentValue.ToString(); 

                    if(y % 3 == 0)
                    {
                        sSudoku += "|";
                    }

                    if(y == 9)
                    {
                        sSudoku += Environment.NewLine;
                    }
                }
                   
                if(x % 3 == 0 && x != 9)
                {
                    sSudoku += ("------+-------+-------") + Environment.NewLine;
                }

            }

            Console.WriteLine(sSudoku);
        }
    }
}
