using System;
using System.IO;
using System.Collections;

namespace aoc2026
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("AdventOfCode 2026 - day 4.");

            var inputFolder = Environment.CurrentDirectory;

            Console.WriteLine("Reading input.txt from: {0}\r\n",inputFolder);
            var lines = File.ReadAllLines(Path.Combine(inputFolder,"input.txt"));
            Console.WriteLine("Read input.txt with: {0} lines.\r\n",lines.LongLength);

            var barcodes = new List<Barcode>();
            foreach (var line in lines)
            {
                barcodes.Add(new Barcode(line));
            }

            var totalInstructions = barcodes.Sum(b => b.GetNrOfInstructions());

            Console.WriteLine("Total instructions: {0}", totalInstructions);
            
            var largeBarcode = new Barcode(string.Join("",barcodes.Select(b => b.Code)));
            var totalInstructions2 = largeBarcode.GetNrOfInstructions();
            Console.WriteLine("Total instructions: {0}", totalInstructions2);
        }
    }

    public class Barcode
    {
        public Barcode(string code)
        {
            Code = code;
        }
        public string Code { get; set; }

        public int GetNrOfInstructions ()
        {
            return Enumerable.Range(1, Code.Length).First(instrCount => TryProgram(Code, instrCount));
        }

        internal bool TryProgram(string input, int instrCount) {
            // set each instruction to '?' at the beginning
            var prog = new string('?', instrCount).ToArray();

            for (var i = 0; i < input.Length; i++) {
                var inputChar = input[i];
                var progChar = prog[i % instrCount];

                if (inputChar == '?') {
                    continue;
                }

                // The first non '?' occurrence in the input creates a requirement
                // in the program for the later iterations. Compare otherwise.
                if (progChar == '?') {
                    prog[i % instrCount] = inputChar;
                } else if (progChar != inputChar) {
                    return false;
                }
            }
            return true;
        }
    }
}
