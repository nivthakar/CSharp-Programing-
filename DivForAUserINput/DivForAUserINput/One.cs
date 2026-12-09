using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DivForAUserINput
{
    internal class One
    {
        static void Main(string[] args)
        {
            Console.Write("Enter your Age:-");
            int age = int.Parse(Console.ReadLine());

            if(age >= 18)
            {
                Console.WriteLine("You are Eligible for vote");
                Console.ReadKey();

            }
            else
            {
                Console.WriteLine("YOu are Minor");
                Console.ReadKey();
            }

            /*
            int a = 10;
            int b = 21;

            Console.WriteLine(a==b);
            Console.WriteLine(a > b);
            Console.WriteLine(a < b);
            Console.WriteLine(a >= b);
            Console.WriteLine(a <= b);
            Console.WriteLine(a != b);
            Console.ReadKey();
            */

        }
    }
}
