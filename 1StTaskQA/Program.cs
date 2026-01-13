using System;

namespace _1StTaskQA
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите количество строк:");
            int rows = int.Parse(Console.ReadLine()); // Точка останова 1

            Console.WriteLine("Введите количество столбцов:");
            int cols = int.Parse(Console.ReadLine()); //  Точка останова 2

            int[,] matrix = new int[rows, cols]; //  Точка останова 3

            Console.WriteLine("Введите элементы матрицы:");
            for (int i = 0; i < rows; i++) //  Точка останова 4
            {
                for (int j = 0; j < cols; j++) //  Точка останова 5
                {
                    Console.Write($"Элемент [{i},{j}]: ");
                    matrix[i, j] = int.Parse(Console.ReadLine()); //  Точка останова 6
                }
            }

            Console.WriteLine("Введите номер строки (индекс с 0):");
            int rowNum = int.Parse(Console.ReadLine()); //  Точка останова 7

            Console.WriteLine("Введите номер столбца (индекс с 0):");
            int colNum = int.Parse(Console.ReadLine()); //  Точка останова 8

            int sum = 0; //  Точка останова 9

            //// Суммирование строки
            //for (int j = 0; j < cols; j++) //  Точка останова 10
            //{
            //    sum += matrix[rowNum, j]; //  Точка останова 11
            //}

            //// Суммирование столбца (ЗДЕСЬ ОШИБКА)
            //for (int i = 0; i < rows; i++) //  Точка останова 12
            //{
            //    sum += matrix[i, colNum]; //  Точка останова 13 

            //} 
            //  Исправлееный вариант
            // Суммирование строки
            for (int j = 0; j < cols; j++)
            {
                sum += matrix[rowNum, j];
            }

            // Суммирование столбца (ИСПРАВЛЕНО)
            for (int i = 0; i < rows; i++)
            {
                if (i != rowNum) // Пропускаем элемент, который уже учтён в строке
                {
                    sum += matrix[i, colNum];
                }
            }

            Console.WriteLine($"Сумма креста: {sum}"); // Точка останова 14
            Console.ReadKey();
        }
    }
}
