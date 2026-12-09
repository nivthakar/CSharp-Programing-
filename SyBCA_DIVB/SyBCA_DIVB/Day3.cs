using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SyBCA_DIVB
{
    internal class Day3
    {
        static void Main(String[] args)
        {

            int result = 90;

            if (result >= 90)
            {
                Console.WriteLine("Your Grade is A");
                Console.ReadKey();
            }
            else if (result >= 80)
            {
                Console.WriteLine("Your Grade is B ");
                Console.ReadKey();
            }
            else if (result >= 70)
            {
                Console.WriteLine("Your Grade is C");
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("Fail");
                Console.ReadKey();
            }

            /*
            Console.Write("Enter your Age:-");

            int age = int.Parse(Console.ReadLine());
            if(age>=18)
            {
                Console.WriteLine("You are eligible for voting");
                Console.ReadKey();
            }
            else
            {

                Console.WriteLine("You are not eligible for voting");
                Console.ReadKey();

            }
            */
            
        }
    }
}
