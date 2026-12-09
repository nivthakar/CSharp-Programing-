using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int result = 90;
            if (result >= 90)
            {
                Console.WriteLine("A+");

            }
            else if (result >= 80)
            {
                Console.WriteLine("A");
            }
            else if (result >= 70)
            {
                Console.WriteLine("B+");
            }
            else if (result >= 60)
            {
                Console.WriteLine("B");
            }
            else if (result >= 50)
            {
                Console.WriteLine("C");
            }
            else
            {
                Console.WriteLine("Fail");
            }
            /*
            Console.Write("Enter your Age:-");

            int age = int.Parse(Console.ReadLine());

            if (age >= 18)
            {
                Console.WriteLine("You are Eligible for vote");
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("You are not Eligible for vote");
                Console.ReadKey();
            }
            */

        }
    }
}
