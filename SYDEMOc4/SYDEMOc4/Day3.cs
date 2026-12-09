using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYDEMOc4
{
    internal class Day3
    {
        static void Main(string[] args)
        {

            Console.Write("Enter your name:- ");
            string name = Console.ReadLine();
            Console.Write("Enter your City name:-");
            string city = Console.ReadLine();
            Console.Write("Enter your Age:- ");
            int age = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Number one:-");
            int no1 =Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Number two:-");
            int no2 =Convert.ToInt32(Console.ReadLine());

            int sum = no1 + no2;
            int sub = no1 - no2;
            int mul = no1 * no2;
            int div = no1 / no2;    
            Console.WriteLine("YOur Name is:- " + name+" YOur city name is "+city+ " Your age "+age);
            Console.WriteLine("Total of two Number:-"+sum);
            Console.WriteLine("Subtraction of two Number:-" + sub);
            Console.WriteLine("Multiplication of two Number:-" + mul);
            Console.WriteLine("Division of two Number:-" + div);

            /*
            Console.WriteLine("Your name is:- " + name);
            Console.WriteLine("Your City name is "+city);
            Console.WriteLine("Your age is :-" + age);
            */
        }   
    }
}
