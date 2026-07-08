using System;
using System.Diagnostics;
using System.ComponentModel;
using System.Globalization;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;
using System.Xml.XPath;
using System.Text.RegularExpressions;

class SudokuSolver
{
    public


    static void Main()
    {
        // Sudoku strings to be solved:
        string one = "0 0 3 0 2 0 6 0 0 9 0 0 3 0 5 0 0 1 0 0 1 8 0 6 4 0 0 0 0 8 1 0 2 9 0 0 7 0 0 0 0 0 0 0 8 0 0 6 7 0 8 2 0 0 0 0 2 6 0 9 5 0 0 8 0 0 2 0 3 0 0 9 0 0 5 0 1 0 3 0 0";
        string two = "2 0 0 0 8 0 3 0 0 0 6 0 0 7 0 0 8 4 0 3 0 5 0 0 2 0 9 0 0 0 1 0 5 4 0 8 0 0 0 0 0 0 0 0 0 4 0 2 7 0 6 0 0 0 3 0 1 0 0 7 0 4 0 7 2 0 0 4 0 0 6 0 0 0 4 0 1 0 0 0 3";
        string three = "0 0 0 0 0 0 9 0 7 0 0 0 4 2 0 1 8 0 0 0 0 7 0 5 0 2 6 1 0 0 9 0 4 0 0 0 0 5 0 0 0 0 0 4 0 0 0 0 5 0 7 0 0 9 9 2 0 1 0 8 0 0 0 0 3 4 0 5 9 0 0 0 5 0 7 0 0 0 0 0 0";
        string four = "0 3 0 0 5 0 0 4 0 0 0 8 0 1 0 5 0 0 4 6 0 0 0 0 0 1 2 0 7 0 5 0 2 0 8 0 0 0 0 6 0 3 0 0 0 0 4 0 1 0 9 0 3 0 2 5 0 0 0 0 0 9 8 0 0 1 0 2 0 6 0 0 0 8 0 0 6 0 0 2 0";
        string five = "0 2 0 8 1 0 7 4 0 7 0 0 0 0 3 1 0 0 0 9 0 0 0 2 8 0 5 0 0 9 0 4 0 0 8 7 4 0 0 2 0 8 0 0 3 1 6 0 0 3 0 2 0 0 3 0 2 7 0 0 0 6 0 0 0 5 6 0 0 0 0 8 0 7 6 0 5 1 0 9 0";
        string[] puzzels = { one, two, three, four, five };


        //Streamwriter for writing data to file
        if (!Directory.Exists("Data"))
        {
            Directory.CreateDirectory("Data");
        }

        using StreamWriter tot = File.CreateText(@"Data\Runtime.txt");

        //Start experiment
        foreach (int r in randoms)
        {
            foreach (int i in maxiters)
            {
                //Create a txt file to document the solving process
                string path = @"Data\ILS_S=" + r.ToString() + "_I=" + i.ToString() + ".txt";
                using StreamWriter sw = File.CreateText(path);

                // Variables for documenting 
                List<int> runs = new List<int>();
                List<int> all_swaps = new List<int>();
                List<int> all_loops = new List<int>();
                int c = 1;

                foreach (string p in puzzels)
                {

                    //Start a stopwatch to document runtime
                    var watch = new Stopwatch();
                    watch.Start();

                    //Constuct the initial sudoku
                    sw.WriteLine("Constructing Sudoku " + c.ToString() + "..:");
                    sw.WriteLine();

                    Sudoku S = new Sudoku(p);

                    S.Print(sw);
                    sw.WriteLine();

                    //Fill the empty sudoku squares
                    sw.WriteLine("Filling..:");
                    sw.WriteLine();

                    S.Fill();
                    S.Print(sw);

                    //Evaluate sudoku
                    _ = S.Eval();

                    sw.WriteLine("Score: " + S.eval.ToString());
                    sw.WriteLine();

                    sw.WriteLine("Evaluating..:");

                    //ILS happens here
                    S.ILS(i, r, sw, all_loops, all_swaps);
                    S.Print(sw);

                    sw.WriteLine("Score: " + S.eval.ToString());

                    //Stop stopwatch and document runtime
                    watch.Stop();
                    string time = watch.ElapsedMilliseconds.ToString();
                    runs.Add(int.Parse(time));

                    sw.WriteLine("Runtime:" + time);
                    sw.WriteLine();
                    sw.WriteLine();
                    sw.WriteLine();
                    sw.WriteLine();
                    sw.Flush();


                    Console.WriteLine("i: " + i.ToString() + " r: " + r.ToString() + " c: " + c.ToString());

                    c++;
                }

                //Preparing to calculate averages

                int absolute_runtime = 0;
                int absolute_swaps = 0;
                int absolute_loops = 0;


                for (int k = 0; k < 5; k++)
                {
                    absolute_runtime += runs[k];
                    absolute_loops += all_loops[k];
                    absolute_swaps += all_swaps[k];
                }

                double average_runtime = absolute_runtime / 5;
                double average_loop = absolute_loops / 5;
                double average_swap = absolute_swaps / 5;

                //Write data to file
                tot.WriteLine("Parameters:   S = " + r.ToString() + "  MaxIterations = " + i.ToString());
                tot.WriteLine();

                for (int a = 0; a < runs.Count; a++)
                {
                    int b = a + 1;
                    tot.WriteLine(b.ToString() + " Swaps: " + all_swaps[a] + ", Loops: " + all_loops[a] + ",  Runtime:" + runs[a].ToString());
                }

                tot.WriteLine();
                tot.WriteLine("Average Swaps: " + average_swap.ToString());
                tot.WriteLine("Average Loops: " + average_loop.ToString());
                tot.WriteLine("Average Runtime: " + average_runtime.ToString());
                tot.WriteLine();
                tot.WriteLine();
                tot.WriteLine("---------------------------------------------------------------------------------------");
                tot.Flush();
            }
        }




    }
    public class Sudoku //Sudoku Object class
    {
        public Block[,] Blocks;
        public Row[] Rows;
        public Row[] Columns;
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

            Rows = new Row[9];
            Columns = new Row[9];

            for (int i = 0; i < 9; i++)
            {
                Rows[i] = new Row();
                Columns[i] = new Row();
            }

            //Fill the sudoku if a string is given
            if (s != null)
            {
                string[] input = s.Split(' ');
                for (int i = 0; i < 9; i++)
                {
                    for (int j = 0; j < 9; j++)
                    {
                        Cell n = new Cell(int.Parse(input[(9 * i) + j]));

                        Rows[i].cells[j] = n;
                        Columns[j].cells[i] = n;

                        Blocks[i / 3, j / 3].cells[i % 3, j % 3] = n;

                        if (n.n != 0) //Mark fixated cells
                        {
                            Blocks[i / 3, j / 3].unfixated_index.Remove((i % 3) * 3 + j % 3);
                            Blocks[i / 3, j / 3].unfixated.Remove(n.n);
                        }
                    }
                }
            }
        }
        public Sudoku ILS(int maxiter, int P, StreamWriter sw, List<int> totloops, List<int> totswaps) //ILS algorithm for finding a solution to a given sudoku
        {
            // Variables for documenting statistics
            int swaps = 0;
            int loops = 0;
            int count = 0;

            Sudoku dit = this;

            int m = -1;
            int l = -1;

            int tussen;
            int tempmin;


            while (this.eval != 0) //While the sudoku is not solved...
            {
                // Boolean for quick access later on
                bool changed = false;

                // Store current evaluation
                tempmin = dit.Eval();

                //Choose a random block
                Random r = new Random();
                int n = r.Next(9);
                Block blok = dit.Blocks[n / 3, n % 3];


                for (int i = 0; i < blok.unfixated_index.Count - 1; i++) //For every unfixated cell
                {
                    for (int j = i + 1; j < blok.unfixated_index.Count; j++) //Choose another unfixated cell
                    {
                        blok.Swap(blok.unfixated_index[i], blok.unfixated_index[j]); //Swap them
                        tussen = dit.Eval(); //Evaluate them

                        if (tussen <= tempmin) //If swap leads a lower or equal evaluation
                        {

                            //Store the coordinates
                            m = i;
                            l = j;

                            //Store new evaluation
                            tempmin = tussen;

                            //Mark the sudoku as changed
                            changed = true;
                        }

                        //Revert back to orignal sudoku to try new swap
                        blok.Swap(blok.unfixated_index[i], blok.unfixated_index[j]);
                    }
                }

                if (changed) //If a solution has been found
                {
                    // Store the old evaluation
                    int oldev = dit.Eval();

                    //Apply changes
                    Block temp = blok;

                    int a = temp.unfixated_index[m];
                    int b = temp.unfixated_index[l];

                    temp.Swap(a, b);


                    dit.Blocks[n / 3, n % 3] = temp;

                    // Store new evaluation
                    int newev = dit.Eval();

                    //Check if new and old solution have equal evaluation
                    if ((Math.Abs(oldev - newev) < 1e-9)) // If it does..
                    {
                        count++; // Update the iteration counter
                    }

                    else // If it has a better solution
                    {
                        count = 0; // Reset the iteration counter
                    }

                    swaps++; // Update the swap counter
                }

                else { count++; }


                if (count >= maxiter) // If no immprovements after sufficient tries
                {
                    SwapRandom(P); //Randomly swap P cells
                    count = 0;

                }

                loops++;
            }
            //Document data
            totloops.Add(loops);
            totswaps.Add(swaps);
            sw.WriteLine("Swaps: " + swaps.ToString() + " Loops: " + loops.ToString());
            return dit;
        }

        public void SwapRandom(int i)//Function for randomly swapping i cells
        {
            int count = 0;

            while (count < i)
            {
                //Choose a random Block
                Random rand = new Random();
                int r = rand.Next(9);
                Block B = Blocks[r / 3, r % 3];

                //Choose a random unfixated cell
                int start = rand.Next(B.unfixated_index.Count);
                int startindex = B.unfixated_index[start];

                List<int> templist = new List<int>();
                templist.Add(r);

                List<int> copy = new List<int>(B.unfixated_index);

                //Choose another random unfixated cell
                int end = rand.Next(B.unfixated.Count - 1);
                int endindex = copy.Except(templist).ToList()[end];

                //Swap them and replace the old Block with the new one.
                B.Swap(startindex, endindex);
                Blocks[r / 3, r % 3] = B;

                count++;
            }


        }

        public class Block //Block Class for constructing the sudoku. Each Block consists of 9 Cells with either a fixated value or a variable value.
        {
            public Cell[,] cells;
            public List<int> unfixated;
            public List<int> unfixated_index;

            public Block(Block? b)
            {
                if (b != null)
                {
                    this.cells = b.cells;
                    this.unfixated_index = b.unfixated_index;
                    this.unfixated = b.unfixated;
                }
                else
                {
                    cells = new Cell[3, 3];
                    unfixated = new List<int>();
                    unfixated_index = new List<int>();

                    for (int i = 0; i < 9; i++)
                    {
                        unfixated.Add(i + 1);
                        unfixated_index.Add(i);
                    }
                }
            }

            public void Swap(int i, int j) // Helper function for swapping 2 cells
            {
                int temp = cells[i / 3, i % 3].n;
                cells[i / 3, i % 3].n = cells[j / 3, j % 3].n;
                cells[j / 3, j % 3].n = temp;
            }
        }

        public class Row
        {
            public Cell[] cells;

            public Row()
            {
                cells = new Cell[9];
            }
        }
        public class Cell //Cell class that is the smallest unit of a sudoku
        {
            public int[] domain = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            public int n;
            public Cell(int n)
            {
                this.n = n;
            }
        }

        public void Fill() //Function for filling in unfixated Cells
        {
            foreach (Block b in Blocks)
            {
                int j = 0;
                foreach (int i in b.unfixated_index)
                {
                    b.cells[i / 3, i % 3].n = b.unfixated[j];
                    j++;
                }
            }
        }

        public void Print(StreamWriter cs) // Helper function to print the sudoku
        {
            int j = 1;

            foreach (Row r in Rows)
            {
                int i = 1;
                string s = "";

                foreach (Cell v in r.cells)
                {
                    s = s + v.n.ToString() + " ";

                    if (i % 3 == 0 && i != 9)
                    {
                        s = s + "| ";
                    }
                    i++;
                }

                cs.WriteLine(s);

                if (j % 3 == 0 && j != 9)
                {
                    cs.WriteLine("------+-------+-------");
                }

                j++;
            }
        }

        public int Eval()//Evaluation Function
        {
            int result = 0;

            foreach (Row r in this.Rows) // For each row...
            {
                HashSet<int> found_r = new HashSet<int>();

                foreach (Cell v in r.cells) // For each cell..
                {

                    found_r.Add(v.n); // Add it to the set of found numbers...
                }

                result += found_r.Count; // Count how many numbers have been found
            }

            foreach (Row c in this.Columns) // For each column...
            {
                HashSet<int> found_c = new HashSet<int>();

                foreach (Cell v in c.cells) // For each cell...
                {
                    found_c.Add(v.n) // Add it to the set of found numbers...
;
                }

                result += found_c.Count; // Count how many numbers have been found
            }

            this.eval = 162 - result; // Calculate final score
            return this.eval;
        }
    }
}
