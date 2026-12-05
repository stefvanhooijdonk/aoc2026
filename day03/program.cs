using System;
using System.Collections;

namespace aoc2026
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("AdventOfCode 2026 - day 3.");

            var inputFolder = Environment.CurrentDirectory;

            Console.WriteLine("Reading input.txt from: {0}\r\n",inputFolder);
            var lines = System.IO.File.ReadAllLines(System.IO.Path.Combine(inputFolder,"input.txt"));
            Console.WriteLine("Read input.txt with: {0} lines.\r\n",lines.LongLength);

            var trees = new List<Tree>();
            var x = 0;
            var y = 0;   
            foreach (var line in lines)
            {
                for (int i = 0; i < line.Length; i++)
                {
                    if (line[i] == '#')
                    {
                        trees.Add(new Tree(i, y));
                    }
                }
                y++;
            }

            Console.WriteLine("Found {0} trees.", trees.Count);

            var countedSquareTrees = 0;

            foreach (var tree in trees)
            {
                foreach(var topRightTree in trees.Where(t => t.X>tree.X && t.Y==tree.Y))
                {
                    var lengthOfSide = topRightTree.X - tree.X;
                    var bottomLeftTree = trees.FirstOrDefault(t => t.X == tree.X  && t.Y == tree.Y + lengthOfSide);
                    if(bottomLeftTree != null)
                    {
                        var bottomRightTree = trees.FirstOrDefault(t => t.X == tree.X + lengthOfSide && t.Y == tree.Y+ lengthOfSide);
                        if (bottomRightTree != null)
                        {
                            countedSquareTrees++;
                        }
                    }
                }
            }
            Console.WriteLine("Found {0} square trees.", countedSquareTrees);

            countedSquareTrees = 0;

            foreach (var tree in trees)
            {
                foreach(var topRightTree in trees.Where(t => t.X>tree.X && t.Y >= tree.Y))
                {
                    var lengthOfSideX = topRightTree.X - tree.X;
                    var lengthOfSideY = topRightTree.Y - tree.Y;

                    var bottomLeftTree = trees.FirstOrDefault(t => t.X == tree.X-lengthOfSideY  && t.Y == tree.Y + lengthOfSideX);
                    if(bottomLeftTree != null)
                    {
                        var bottomRightTree = trees.FirstOrDefault(t => t.X == bottomLeftTree.X + lengthOfSideX && t.Y == bottomLeftTree.Y+ lengthOfSideY);
                        if (bottomRightTree != null)
                        {
                            countedSquareTrees++;
                        }
                    }
                }
            }
            Console.WriteLine("Found {0} square trees.", countedSquareTrees);
        }
    }

    public class Tree
    {
        public Tree(int x, int y)
        {
            X = x;
            Y = y;
        }
        public int X { get; set; }
        public int Y { get; set; }  
    }
}