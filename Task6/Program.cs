using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Task6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите размер массива");
            int n = Convert.ToInt32(Console.ReadLine());
            int[] columnSum = new int[n];
            int diagonalSum = 0;
            int secondaryDiagonalSum = 0;
            int previousRowSum = 0;
            int[,] array = new int[n, n];
            bool areRowSumsEqual = true;
            bool areColumnSumsEqual = true;
            bool areDiagonalsSumsEqual = true;

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Введите {0} строку массива: ", i + 1);
                for (int j = 0; j < n; j++)
                {
                    array[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }
            Console.WriteLine();
            Console.WriteLine("Полученный массив: ");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write("{0, 4} ", array[i, j]);
                }
                Console.WriteLine();
            }
            for (int i = 0; i < n; i++)
            {
                int currentRowSum = 0;
                for (int j = 0; j < n; j++)
                {
                    currentRowSum += array[i, j];
                    columnSum[i] += array[i, j];
                    if (i == j)
                    {
                        diagonalSum += array[i, j];
                    }
                    if (i + j == n - 1)
                    {
                        secondaryDiagonalSum += array[i, j];
                    }
                }
                if (i > 0 && currentRowSum != previousRowSum)
                {
                    areRowSumsEqual = false;
                    break;
                }
                previousRowSum = currentRowSum;
            }
            foreach (int a in columnSum)
            {
                int b = columnSum[0];
                if (b != a)
                {
                    areColumnSumsEqual = false;
                    break;
                }
            }
            if (diagonalSum != secondaryDiagonalSum)
            {
                areDiagonalsSumsEqual = false;
            }
            if (!areRowSumsEqual || !areColumnSumsEqual || !areDiagonalsSumsEqual)
            {
                Console.WriteLine("Матрица не является магическим квадратом");
            }
            else
            {
                Console.WriteLine("Матрица является магическим квадратом");
            }
            Console.ReadKey();
        }
    }
}
