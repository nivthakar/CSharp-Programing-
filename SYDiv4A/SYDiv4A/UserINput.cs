using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SYDiv4A
{
    internal class UserINput
    {
        static void Main(String[] args)
        {
            Console.Write("Enter Your Name:-");
            string name = Console.ReadLine();
            Console.Write("Enter your City:-");
            string city = Console.ReadLine();
            Console.Write("Enter your Age:-");
            int age = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Number One:-");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Number two:-");
            int num2 = Convert.ToInt32(Console.ReadLine());

            int sum = num1 + num2;  
            int sub = num1 - num2;
            int mul = num1 * num2;
            int div = num1 / num2;

            Console.WriteLine("Your name is "+name+" Your city name is "+city+" Your age is "+age );
            //Console.WriteLine("Total ="+(num1+num2));
            Console.WriteLine("Total =" +sum);
            Console.WriteLine("Subtraction =" +sub);
            Console.WriteLine("Multiplication =" +mul);
            Console.WriteLine("Division =" +div);
            /*
            Console.WriteLine("Your Name is:-" + name);
            Console.WriteLine("Your City is:-" + city);
            Console.WriteLine("Your age is "+ age);
            */
            Console.ReadKey();
        }
    }
}
