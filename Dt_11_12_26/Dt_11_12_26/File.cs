using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dt_11_12_26
{
    internal class File
    {
        static void Main(string[] abc)
        {

            char ch1 = 'A';
            while (ch1 <= 'E')
            {
                char ch2 = 'A';
                while (ch2 <= ch1)
                {

                    Console.Write(ch2+" ");
                    ch2++;
                }
                Console.WriteLine("");
                ch1++;

            }
            Console.ReadKey();
        }
    }
}
