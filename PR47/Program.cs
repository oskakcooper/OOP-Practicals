using System;
using System.Text;
using System.Threading;

class Program
{
    static long Factorial(int n)
    {
        long result = 1;
        for (int i = 2; i <= n; i++)
            result *= i;
        return result;
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        int[] numbers = new int[20];
        Random random = new Random();
        for (int i = 0; i < numbers.Length; i++)
            numbers[i] = random.Next(1, 13);
        Console.WriteLine("Масив: " + string.Join(", ", numbers));

        Thread[] threads = new Thread[numbers.Length];
        for (int i = 0; i < numbers.Length; i++)
        {
            int num = numbers[i];
            threads[i] = new Thread(() =>
            {
                long numF = Factorial(num);
                Console.WriteLine($"Факторіал числа: {num}! = {numF}");
            });
            threads[i].Start();
        }

        foreach (Thread thread in threads)
            thread.Join();

        Console.WriteLine("Розрахунок закінчено.");
    }
}
