using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dt_11_12_26
{
    internal class Filetwo
    {
        static void Main(string[] abc)
        {

            for(int i=1; i<=10; i++)
            {
                if (i == 5)
                {
                    continue;
                }
                Console.WriteLine(i);

            }
        }
    }
}
