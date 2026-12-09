using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Div4APro
{
    internal class if_else
    {
        static void Main(string[] args)
        {
            Console.Write("Enter your age: ");

            int age = int.Parse(Console.ReadLine());

            if (age >= 18)
            {
                Console.WriteLine("You are eligible to vote");

            }
            else
            {
                Console.WriteLine("You are not eligible to vote");
            }
        }
    }
}
