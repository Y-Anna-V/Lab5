using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] array = new int[7];
            int sum = 0;
            for (int i = 0; i < 7; i++)
            {
                Console.WriteLine("Введите следующий элемент массива: ");
                array[i] = Convert.ToInt32(Console.ReadLine());
                sum += array[i];
            }
            Console.WriteLine("Среднее арифметическое введеных эементов массива равно {0}", (double)sum / 7);
            Console.ReadKey();
        }
    }
}
