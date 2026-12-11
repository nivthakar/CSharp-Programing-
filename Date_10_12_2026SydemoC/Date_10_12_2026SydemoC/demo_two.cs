using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Date_10_12_2026SydemoC
{
    internal class demo_two
    {
        public static void demo()
        {
            int a = 1;
            while (a <= 5)
            {
                int b = 1;
                while (b <= a)
                {
                    Console.Write(b+"  ");
                    b++;
                }
                Console.WriteLine("");
                a++;
            }
        }
    }
}
