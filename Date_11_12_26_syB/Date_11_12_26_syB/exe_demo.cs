using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Date_11_12_26_syB
{
    internal class exe_demo
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Table No:-");
            int no = int.Parse(Console.ReadLine());

            int a = 1;

            while(a<= 10)
            {
                int total = a * no;
                Console.WriteLine(no+" * "+a+" ="+total);
                a++;
            }

        }
    }
}
