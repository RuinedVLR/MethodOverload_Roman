using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace MethodOverload_Roman
{
    internal class Program
    {
        static Random rand = new Random();
        
        static void Main(string[] args)
        {
            RollDice();
            RollDice(4);
            RollDice(12, 4);
            RollDice(24, 8, ConsoleColor.Red);
        }

        static void RollDice()
        {
            int random = rand.Next(1, 7);
            Console.WriteLine($"Die rolled {random}");
            Console.WriteLine();
        }

        static void RollDice(int sides)
        {
            int random = rand.Next(1, sides + 1);
            Console.WriteLine($"Die with {sides} sides rolled {random}");
            Console.WriteLine();
        }

        static void RollDice(int sides, int times)
        {
            Console.WriteLine($"Die with {sides} sides, rolled {times} times, results: ");
            
            for (int i = 0; i < times; i++)
            {
                int random = rand.Next(1, sides + 1);
                Console.WriteLine(random);
            }
            Console.WriteLine();
        }

        static void RollDice(int sides, int times, ConsoleColor color)
        {
            Console.WriteLine($"Die with {sides} sides, {color} color, rolled {times} times, results: ");

            Console.ForegroundColor = color;

            for (int i = 0; i < times; i++)
            {
                int random = rand.Next(1, sides + 1);
                Console.WriteLine(random);
            }

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }
    }
}
