using System;
using System.Linq;

namespace LABA1MDK2
{
    class Program
    {
        static Random rnd = new Random();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ЛАБОРАТОРНАЯ РАБОТА: МАССИВЫ ===");
                Console.WriteLine("Выберите вариант (1-14) или 0 для выхода:");

                if (!int.TryParse(Console.ReadLine(), out int choice)) continue;
                if (choice == 0) break;

                switch (choice)
                {
                    case 1: Variant1(); break;
                    case 2: Variant2(); break;
                    case 3: Variant3(); break;
                    case 4: Variant4(); break;
                    case 5: Variant5(); break;
                    case 6: Variant6(); break;
                    case 7: Variant7(); break;
                    case 8: Variant8(); break;
                    case 9: Variant9(); break;
                    case 10: Variant10(); break;
                    case 11: Variant11(); break;
                    case 12: Variant12(); break;
                    case 13: Variant13(); break;
                    case 14: Variant14(); break;
                    default: Console.WriteLine("Неверный вариант!"); break;
                }

                Console.WriteLine("\nНажмите любую клавишу, чтобы вернуться в меню...");
                Console.ReadKey();
            }
        }

        static void Variant1()
        {
            int[] B = new int[15];
            for (int i = 0; i < 15; i++) B[i] = rnd.Next(-10, 20);

            int posCount = B.Count(x => x > 0);
            int oddSum = B.Where(x => x % 2 != 0).Sum();

            Console.WriteLine($"Массив B: {string.Join(" ", B)}");
            Console.WriteLine($"Кол-во положительных: {posCount}");
            Console.WriteLine($"Сумма нечетных: {oddSum}");
        }

        static void Variant2()
        {
            int[] A = new int[10];
            for (int i = 0; i < 10; i++) A[i] = rnd.Next(-10, 20);

            int posSum = A.Where(x => x > 0).Sum();
            int evenCount = A.Count(x => x % 2 == 0);

            Console.WriteLine($"Массив A: {string.Join(" ", A)}");
            Console.WriteLine($"Сумма положительных: {posSum}");
            Console.WriteLine($"Кол-во четных: {evenCount}");
        }

        static void Variant3()
        {
            int[] T = new int[15];
            for (int i = 0; i < 15; i++) T[i] = rnd.Next(0, 30);

            var filtered = T.Where(x => x >= 5 && x <= 15).ToList();
            double avg = filtered.Any() ? filtered.Average() : 0;

            Console.WriteLine($"Массив T: {string.Join(" ", T)}");
            Console.WriteLine($"Среднее арифм. (от 5 до 15): {avg:F2}");
        }

        static void Variant4()
        {
            int[] C = new int[10];
            for (int i = 0; i < 10; i++) C[i] = rnd.Next(1, 10);

            var evens = C.Where(x => x % 2 == 0).ToList();
            double geomMean = evens.Any() ? Math.Pow(evens.Aggregate(1.0, (acc, x) => acc * x), 1.0 / evens.Count) : 0;
            int oddSum = C.Where(x => x % 2 != 0).Sum();

            Console.WriteLine($"Массив C: {string.Join(" ", C)}");
            Console.WriteLine($"Ср. геометрическое четных: {geomMean:F2}");
            Console.WriteLine($"Сумма нечетных: {oddSum}");
        }

        static void Variant5()
        {
            Console.Write("Введите число a: ");
            int a = int.Parse(Console.ReadLine() ?? "0");
            int[] B = new int[16];
            for (int i = 0; i < 16; i++) B[i] = rnd.Next(1, 40);

            int count = B.Count(x => x % 4 == 0 && x <= a);
            Console.WriteLine($"Массив B: {string.Join(" ", B)}");
            Console.WriteLine($"Кол-во (кратны 4 и <= {a}): {count}");
        }

        static void Variant6()
        {
            double[] arr = new double[5];
            for (int i = 0; i < 5; i++) arr[i] = rnd.Next(1, 10);
            Console.WriteLine($"Исходный: {string.Join(" ", arr)}");

            double sum = arr.Sum();
            for (int i = 0; i < 5; i++) arr[i] /= sum;

            Console.WriteLine($"Результат: {string.Join(" ", arr.Select(x => x.ToString("F2")))}");
        }

        static void Variant7()
        {
            double[] arr = new double[6];
            for (int i = 0; i < 6; i++) arr[i] = rnd.Next(1, 20);
            double avg = arr.Average();

            Console.WriteLine($"Среднее: {avg:F2}");
            for (int i = 0; i < 6; i++) arr[i] -= avg;

            Console.WriteLine($"Преобразованный: {string.Join(" ", arr.Select(x => x.ToString("F2")))}");
        }

        static void Variant8()
        {
            int[] arr = new int[20];
            for (int i = 0; i < 20; i++) arr[i] = rnd.Next(-10, 10);

            Console.WriteLine($"Положительных: {arr.Count(x => x > 0)}");
            Console.WriteLine($"Отрицательных: {arr.Count(x => x < 0)}");
        }

        static void Variant9()
        {
            double[] arr = new double[10];
            for (int i = 0; i < 10; i++) arr[i] = rnd.Next(1, 100);
            double avg = arr.Average();

            int index = 0;
            double minDiff = Math.Abs(arr[0] - avg);
            for (int i = 1; i < 10; i++)
            {
                if (Math.Abs(arr[i] - avg) < minDiff) { minDiff = Math.Abs(arr[i] - avg); index = i; }
            }
            Console.WriteLine($"Среднее: {avg:F2}. Ближайший элемент: {arr[index]} (индекс {index})");
        }

        static void Variant10()
        {
            int[] arr = new int[10];
            for (int i = 0; i < 10; i++) arr[i] = rnd.Next(0, 5);
            int sum = arr.Sum();
            Console.WriteLine($"Сумма: {sum}");
            if (sum > 10) Console.WriteLine($"Четных: {arr.Count(x => x % 2 == 0)}");
            else Console.WriteLine($"Произв. нечетных: {arr.Where(x => x % 2 != 0).Aggregate(1, (a, b) => a * b)}");
        }

        static void Variant11()
        {
            int[] arr = new int[10];
            for (int i = 0; i < 10; i++) arr[i] = rnd.Next(-2, 10);
            long prod = arr.Aggregate(1L, (a, b) => a * b);
            Console.WriteLine($"Произведение: {prod}");
            if (prod > 100) Console.WriteLine($"Сумма полож: {arr.Where(x => x > 0).Sum()}");
            else Console.WriteLine($"Кол-во отриц: {arr.Count(x => x < 0)}");
        }

        static void Variant12()
        {
            int[] arr = new int[10];
            for (int i = 0; i < 10; i++) arr[i] = rnd.Next(-1, 10);
            long prod = arr.Aggregate(1L, (a, b) => a * b);
            Console.WriteLine($"Произведение: {prod}");
            if (prod > 200) Console.WriteLine($"Произв. полож: {arr.Where(x => x > 0).Aggregate(1L, (a, b) => a * (long)b)}");
            else Console.WriteLine($"Кол-во отриц: {arr.Count(x => x < 0)}");
        }

        static void Variant13()
        {
            Console.Write("Введите n (сумма индексов): ");
            int n = int.Parse(Console.ReadLine() ?? "0");
            int[,] matrix = new int[10, 10];
            int sum = 0;
            for (int i = 0; i < 10; i++)
                for (int j = 0; j < 10; j++)
                {
                    matrix[i, j] = rnd.Next(1, 10);
                    if (i + j == n) sum += matrix[i, j];
                }
            Console.WriteLine($"Сумма элементов с суммой индексов {n}: {sum}");
        }

        static void Variant14()
        {
            int[,] m = new int[5, 5];
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    m[i, j] = rnd.Next(1, 100);
                    Console.Write(m[i, j] + "\t");
                }
                Console.WriteLine();
            }

            for (int i = 0; i < 5; i++)
            {
                int min = m[i, 0];
                for (int j = 1; j < 5; j++) if (m[i, j] < min) min = m[i, j];
                Console.WriteLine($"Мин в строке {i}: {min}");
            }

            for (int j = 0; j < 5; j++)
            {
                int max = m[0, j];
                for (int i = 1; i < 5; i++) if (m[i, j] > max) max = m[i, j];
                Console.WriteLine($"Макс в столбце {j}: {max}");
            }
        }
    }
}