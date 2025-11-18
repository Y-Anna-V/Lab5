using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] array = new int[20];
            int cnt = 0;
            Random random = new Random();
            for (int i = 0; i < 20; i++)
            {
                array[i] = random.Next(-50, 50);
                Console.Write("{0} ", array[i]);
            }
            Console.WriteLine("");
            for (int i = 1; i < 20; i += 2)     // Тут я исходила из идеи, что четные места относительного среднего человека, у которого нумерация элементов идет с 1
            {
                if (array[i] > 0 && array[i] % 2 != 0)
                {
                    cnt++;
                }
            }
            Console.WriteLine("Количество нечетных положительных элементов, стоящих на четных местах равно {0}", cnt);
            Console.ReadKey();
        }
    }

}
