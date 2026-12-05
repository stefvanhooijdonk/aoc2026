using System;
using System.IO;
using System.Collections;
using System.Runtime.CompilerServices;

namespace aoc2026
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("AdventOfCode 2026 - day 5.");

            var inputFolder = Environment.CurrentDirectory;

            Console.WriteLine("Reading input.txt from: {0}\r\n",inputFolder);
            var lines = File.ReadAllLines(Path.Combine(inputFolder,"input.txt"));
            Console.WriteLine("Read input.txt with: {0} lines.\r\n",lines.LongLength);

            var instructions = new List<Instruction>();
            foreach (var line in lines)
            {
                foreach (var instruction in line.Split(" "))
                {
                    instructions.Add(new Instruction(instruction));
                }
            }

            var outcomes = new List<int>();

            foreach(var instruction in instructions)
            {
                foreach(var instruction2 in instructions)
                {
            
                    foreach(var instruction3 in instructions)
                    {
                        var outcome = instruction.Press(instruction2.Press(instruction3.Press(0)));
                        if (!outcomes.Contains(outcome))
                        {
                            outcomes.Add(outcome);
                        }
                    }
                }
            }

            Console.WriteLine("Found {0} unique outcomes.\r\n", outcomes.Count());
            Console.WriteLine("Found {0} sum of outcomes.\r\n", outcomes.Sum());

            outcomes = new List<int>();

            NextPress(0, instructions, ref outcomes);
            Console.WriteLine("Found {0} unique outcomes.\r\n", outcomes.Count());
            Console.WriteLine("Found {0} sum of outcomes.\r\n", outcomes.Sum());
        }

        internal static void NextPress(int currentValue, List<Instruction> instructions, ref List<int> outcomes)
        {   
            foreach(var instruction in instructions)
            {
                var outcome = instruction.Press(currentValue);
                if (!outcomes.Contains(outcome) && outcome <= 9999 )
                {
                    outcomes.Add(outcome);
                    NextPress(outcome, instructions, ref outcomes);
                }
            }
        }
    }



    public class Instruction
    {
        public Instruction(string input)
        {
            instruction = input;
        }

        private string instruction;

        public int Press (int currentValue) {

            int result = currentValue;

            if (instruction == "[bksp]")
            {
                if (currentValue.ToString().Length > 1)
                {
                    result = int.Parse(currentValue.ToString().Substring(0, currentValue.ToString().Length - 1));
                }
                else
                {
                    result = 0;
                }
                return result;
            }
            if (instruction == "[oct]")
            {
                int decNum = currentValue;
                string temp = "";
                int octNum = 0;
                while (decNum != 0)
                {
                    temp += decNum % 8;
                        decNum = decNum / 8;
                }

                for (int i = temp.Length - 1; i >= 0; i--)
                {
                    octNum = octNum * 10 + temp[i] - 0x30;
                }
                result = octNum;
                return result;
            }

            if(instruction[1]== '/')
            {
                var divisor = int.Parse(instruction.Substring(2,1));
                result = currentValue / divisor;
                return result;
            }

            if(instruction[1]== '*')
            {
                var multiplier = int.Parse(instruction.Substring(2,1));
                result = currentValue * multiplier; 
                return result;
            }

            if(instruction.Contains("->"))
            {
                var parts = instruction.Split("->");
                var from = int.Parse(parts[0].Substring(1,1));
                var to = int.Parse(parts[1].Substring(0,1));
                result = int.Parse(currentValue.ToString().Replace(from.ToString(),to.ToString()));
                return result;
            }

            result = 10 * currentValue + int.Parse(instruction.Substring(1,1));
                
            return result;
        }
    }
}
