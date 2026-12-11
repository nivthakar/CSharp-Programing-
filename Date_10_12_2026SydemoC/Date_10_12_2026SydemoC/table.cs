using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Date_10_12_2026SydemoC
{
    internal class table
    {

        public static void Mytable()
        {
            Console.Write("Enter Table No");
            int no = int.Parse(Console.ReadLine());
            int a = 1;

            while (a <= 10)
            {
                int total = a * no;
                Console.WriteLine(no+" *"+a+"="+total);
                a++;
            }
            


        }
    }
}
