using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Date_11_12_26
{
    internal class exe_demo
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Number:-");
            int num = int.Parse(Console.ReadLine());
            int no = 1;

            while (no <= num)
            {

                Console.WriteLine(no);
                no++;
            }
        }

    }
}
