using System;
using System.Collections;

namespace aoc2026
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("AdventOfCode 2026 - day 2.");

            var inputFolder = Environment.CurrentDirectory;

            Console.WriteLine("Reading input.txt from: {0}\r\n",inputFolder);
            var lines = System.IO.File.ReadAllLines(System.IO.Path.Combine(inputFolder,"input.txt"));
            Console.WriteLine("Read input.txt with: {0} lines.\r\n",lines.LongLength);

            var program = lines.FirstOrDefault();

            var total = GetTravelDistance(program);
            Console.WriteLine("Total of travel ( {0} ) \r\n", total);

            var r = program.Count(c => c == 'r');
            var o = program.Count(c => c == 'o');
            var y = program.Count(c => c == 'y');
            var g = program.Count(c => c == 'g');
            var b = program.Count(c => c == 'b');
            var v = program.Count(c => c == 'v');

            string optimizedProgram = new string('r', r) + 
                new string('v', v) +
                new string('b', b) + 
                new string('g', g) + 
                new string('y', y) + 
                new string('o', o) ;
            total = GetTravelDistance(optimizedProgram);
            
            Console.WriteLine("Total of travel optimized ( {0} ) \r\n", total);
        }

        private static int GetTravelDistance(string program){
            var total = 0;
            var waypoints = "roygbvroygbv";
            var position = 0;
            foreach(var c in program)
            {
                var nextPosition = waypoints.IndexOf(c,position+1);
                total += nextPosition  - position;
                if(nextPosition >= 6)
                {
                    position = nextPosition - 6;
                }
                else
                {
                    position = nextPosition;
                }
                //Console.WriteLine("Debug ( {0} position: {1} nextPosition: {2} total: {3} ) \r\n", c, position, nextPosition, total);
            }
            return total;
        }

    }
}