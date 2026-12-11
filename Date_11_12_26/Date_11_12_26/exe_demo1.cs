using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Date_11_12_26
{
    internal class exe_demo1
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Table:-");
            int no = int.Parse(Console.ReadLine());

            for(int i=1; i<=10; i++)
            {
                int total = no * i;
                Console.WriteLine(no+" *"+i+" ="+total);
            }

            /*
            for(char a = 'a'; a <= 'z'; a++)
            {
                Console.WriteLine(a);
            }
            */
        }  
    
    }
}
