using System;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Collections.Generic;

namespace CombinatoricsLab
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            try
            {
                Console.WriteLine("=== ЗАВДАННЯ ПЕРШОГО РІВНЯ (Комбінації без повторень) ===");
                Console.Write("Введіть загальну кількість студентів (n): ");
                int n = int.Parse(Console.ReadLine());
                
                Console.Write("Введіть розмір підгрупи (k): ");
                int k = int.Parse(Console.ReadLine());

                BigInteger combinations = CalculateCombinations(n, k);
                Console.WriteLine($"Кількість різних за складом підгруп: {combinations}\n");

                Console.WriteLine("=== ЗАВДАННЯ ДРУГОГО РІВНЯ (Перестановки з повтореннями) ===");
                Console.WriteLine("Введіть елементи масиву через пробіл (наприклад: 8 4 9 2 4 8 1 8 2 5 8 1 1): ");
                string input = Console.ReadLine();
                
                int[] array = input.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries)
                                   .Select(int.Parse)
                                   .ToArray();

                BigInteger permutations = CalculatePermutationsWithRepetition(array);
                Console.WriteLine($"Кількість різних масивів, що можна сформувати: {permutations}\n");

                Console.WriteLine("=== ЗАВДАННЯ ТРЕТЬОГО РІВНЯ (Запис у файл) ===");
                string filename = "combinations_lvl3.txt";
                Console.WriteLine($"Генерація всіх комбінацій для задачі 1 ({combinations} рядків)...");
                Console.WriteLine("Зачекайте, це може зайняти кілька секунд.");

                GenerateAndWriteCombinations(n, k, filename);
                
                Console.WriteLine($"Успіх! Усі комбінації записано у файл: {Path.GetFullPath(filename)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Сталася помилка вводу/виводу: {ex.Message}");
            }

            Console.ReadLine();
        }


        static BigInteger Factorial(int num)
        {
            if (num < 0) throw new ArgumentException("Факторіал від'ємного числа не існує.");
            BigInteger result = 1;
            for (int i = 2; i <= num; i++)
            {
                result *= i;
            }
            return result;
        }

        static BigInteger CalculateCombinations(int n, int k)
        {
            if (k > n || k < 0) return 0;
            return Factorial(n) / (Factorial(k) * Factorial(n - k));
        }

        static BigInteger CalculatePermutationsWithRepetition(int[] elements)
        {
            int n = elements.Length;
            
            var counts = elements.GroupBy(x => x)
                                 .Select(g => g.Count())
                                 .ToList();

            BigInteger denominator = 1;
            foreach (int count in counts)
            {
                denominator *= Factorial(count);
            }

            return Factorial(n) / denominator;
        }

        static void GenerateAndWriteCombinations(int n, int k, string filename)
        {
            using (StreamWriter writer = new StreamWriter(filename))
            {
                int[] currentCombination = new int[k];
                GenerateRecursive(n, k, 1, 0, currentCombination, writer);
            }
        }

        static void GenerateRecursive(int n, int k, int startNum, int depth, int[] combination, StreamWriter writer)
        {
            if (depth == k)
            {
                writer.WriteLine(string.Join(" ", combination));
                return;
            }

            for (int i = startNum; i <= n; i++)
            {
                combination[depth] = i;
                GenerateRecursive(n, k, i + 1, depth + 1, combination, writer);
            }
        }
    }
}