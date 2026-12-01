using System;
using System.Collections;

namespace aoc2026
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("AdventOfCode 2026 - day 1.");

            var inputFolder = Environment.CurrentDirectory;

            Console.WriteLine("Reading input.txt from: {0}\r\n",inputFolder);
            var lines = System.IO.File.ReadAllLines(System.IO.Path.Combine(inputFolder,"input.txt"));
            Console.WriteLine("Read input.txt with: {0} lines.\r\n",lines.LongLength);

            var list = new List<Container>();
            foreach(var l in lines){
                list.Add(new Container(l));
            }
            var grouped = list.GroupBy(c => c.ContainerID).Select(
                g => new { ContainerID = g.Key, Count = g.Count() }).ToList();
                
            var descending = grouped.OrderByDescending(c => c.Count).ToList();

            var firstThree = descending.Take(3).ToList();
            var total = firstThree[0].ContainerID * firstThree[1].ContainerID * firstThree[2].ContainerID;

            Console.WriteLine("Total of all Containers highest count ( {0} ) \r\n", total);
            
            var ascending = grouped.OrderBy(c => c.Count).ToList();

            var lastThree = ascending.Take(3).ToList();
            total = lastThree[0].ContainerID * lastThree[1].ContainerID * lastThree[2].ContainerID;

            Console.WriteLine("Total of all Containers lowest count ( {0} ) \r\n", total);
        }
    }

    public class Container{
        private string _line;
        public Container(string line){
            _line = line;
            try{
                ContainerID = int.Parse(line);
            }catch(Exception e){
                Console.WriteLine("Error parsing line: {0} - {1}", line, e.Message);
            }
        }

        public int ContainerID = -1;

    }
}