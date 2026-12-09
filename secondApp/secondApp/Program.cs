using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace secondApp
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Console.WriteLine("Enter Your name :-");
            Console.Write("Enter your name:- ");
            String name = Console.ReadLine();
              
             Console.Write("Enter your Age:-");
            int age = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Your name is :-"+name+" Your age is "+age);
              /*  
            String name = "Nirav";
            int age = 12;
            Console.WriteLine("Yourname is "+name+"Your age is "+age);

            */
        }
    }
}
