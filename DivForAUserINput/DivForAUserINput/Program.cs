using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DivForAUserINput
{
    internal class Programh
    {
        static void Main(string[] args)
        {

            Console.Write("Enter Your Name:-");
            string name = Console.ReadLine();

            Console.Write("Enter your City:-");
            string city = Console.ReadLine();
            Console.Write("Enter your Age:-");
           // int age = Convert.ToInt32(Console.ReadLine());
            int age = int.Parse(Console.ReadLine());
            Console.Write("Enter Number One:-");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Number Two:-");
            int num2 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Float Number");
            float num3 = float.Parse(Console.ReadLine());

            int sum = num1 + num2;
            int sub = num1 - num2;
            int mul = num1 * num2;
            int div = num1 / num2;  
            Console.WriteLine("Your name is " + name+ " Your city name is "+city+" Yur age "+age);
            Console.WriteLine("Total of two number is " + sum);
            Console.WriteLine("Total of two number is " +(num1+num2));
            Console.WriteLine("Subtraction of two number is " + sub);
            Console.WriteLine("Multiplication of two number is " + mul);
            Console.WriteLine("Division of two number is " + div);
            Console.WriteLine("Float Number is " + num3);



            /*

            Console.WriteLine("Your name is "+name);
            Console.WriteLine("Your city name is "+ city);
            Console.WriteLine("Your age is " + age);
            Console.ReadKey();
            */


        }
    }
}
