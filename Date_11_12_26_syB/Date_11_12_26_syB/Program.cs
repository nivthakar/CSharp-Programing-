using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Date_11_12_26_syB
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int i = 1;
            int totalStudnets;
            Console.Write("Enter Total Students:-");
            totalStudnets = Convert.ToInt32(Console.ReadLine());
            do
            {
                int sub1, sub2, sub3, sub4;
                int total;
                double per;
                Console.WriteLine("\nStudent " + i + " Marksheet");
                Console.WriteLine("Enter  Subject1 Marks ");
                sub1 = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter  Subject2 Marks ");
                sub2 = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter  Subject3 Marks ");
                sub3 = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter  Subject4 Marks ");
                sub4 = Convert.ToInt32(Console.ReadLine());
                total = sub1 + sub2 + sub3 + sub4;
                per = total / 4.0;

                Console.WriteLine("\n Total Marks" + total);
                Console.WriteLine("Percentage " + per + "%");
                if (sub1 >= 18 && sub2 >= 18 && sub3 >= 18 && sub4 >= 18)
                {
                    Console.WriteLine("Pass");
                }
                else
                {
                    Console.WriteLine("Fail");
                }
                i++;
            } while (i <= totalStudnets);

            Console.WriteLine("\n All Students Result Completed");
            Console.ReadKey();

            /*  
            char ch= 'A';
            while(ch <= 'Z')
            {
                Console.WriteLine(ch);
                ch++;
            }
            Console.ReadKey();
            */

        }
        
    }
}
