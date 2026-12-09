using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

class Program
{
    static int[] fullArray = new int[1000];
    static List<int> evenList = new List<int>();
    static List<int> oddList = new List<int>();
    static int nextIndex = 0;
    static readonly object indexLock = new object();
    static readonly object evenLock = new object();
    static readonly object oddLock = new object();

    static void SortNumbers()
    {
        while (true)
        {
            int value;
            lock (indexLock)
            {
                if (nextIndex >= fullArray.Length)
                    return;
                value = fullArray[nextIndex++];
            }

            if (value % 2 == 0)
            {
                lock (evenLock)
                    evenList.Add(value);
            }
            else
            {
                lock (oddLock)
                    oddList.Add(value);
            }
        }
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Random random = new Random();
        for (int i = 0; i < fullArray.Length; i++)
            fullArray[i] = random.Next(1, 11);

        Thread[] threads = new Thread[3];
        for (int i = 0; i < threads.Length; i++)
        {
            threads[i] = new Thread(SortNumbers);
            threads[i].Start();
        }
        foreach (Thread thread in threads)
            thread.Join();

        Console.WriteLine("Парні: " + string.Join(", ", evenList));
        Console.WriteLine("Непарні: " + string.Join(", ", oddList));
        Console.WriteLine($"Парних: {evenList.Count}");
        Console.WriteLine($"Непарних: {oddList.Count}");
        Console.WriteLine($"Усього: {evenList.Count + oddList.Count}");

        bool correct = evenList.All(x => x % 2 == 0)
            && oddList.All(x => x % 2 != 0)
            && fullArray.OrderBy(x => x).SequenceEqual(
                evenList.Concat(oddList).OrderBy(x => x));
        Console.WriteLine(correct ? "Перевірка: успішно"
                                  : "Перевірка: помилка");
    }
}
