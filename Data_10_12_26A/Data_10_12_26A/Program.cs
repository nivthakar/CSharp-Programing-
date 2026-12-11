using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_10_12_26A
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 600;
            int b = 500;
            if (a == 100)
            {
                if (b == 200)
                {
                    Console.WriteLine("Value of a is 100 and b is 200");

                }
                else
                {
                    Console.WriteLine("Hi");
                }
            }
            else
            {
                Console.WriteLine("Example value of a " + a);
                Console.WriteLine("Example value of a " + b);
            }
        }
    }
}
