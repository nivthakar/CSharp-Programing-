using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DivForAUserINput
{
    internal class demo2
    {

        static void Main(string[] abc)
        {
            int result = 92;
            if(result>= 90)
            {
                Console.WriteLine("Grade A");
                Console.ReadKey();
            }
            else if (result >= 80)
            {
                Console.WriteLine("Grade B");
                Console.ReadKey();
            }
            else if (result >= 70)
            {
                Console.WriteLine("Grade C");
                Console.ReadKey();
            }
            else if (result >= 60)
            {
                Console.WriteLine("Grade D");
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("Fail");
                Console.ReadKey();
            }   

            /*

            Console.Write("Enter your age:-");
             int age = int.Parse(Console.ReadLine());
            if(age>= 18)
            {
                Console.WriteLine("Your are Eligible for vote:");
                Console.ReadKey();

            }
            else
            {
                Console.WriteLine("Your are Minor");
                Console.ReadKey();

            }
            */

            /*
            int a = 10;
            int b = 23;

            Console.WriteLine(a == b);
            Console.WriteLine(a < b);
            Console.WriteLine(a > b);
            Console.WriteLine(a <= b);
            Console.WriteLine(a >= b);
            Console.WriteLine(a != b);
            Console.ReadKey();

            */
        }

    }
}
