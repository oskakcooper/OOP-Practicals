using System;
using System.Text;
using System.Globalization;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        while (true)
        {
            Console.Write("Введіть ціле число: ");
            string? input = Console.ReadLine();
            if (input == null)
            {
                Console.WriteLine("Введення завершено (EOF).");
                return;
            }
            try
            {
                int number = Int32.Parse(input,
                    CultureInfo.InvariantCulture);
                Console.WriteLine($"Ви ввели: {number}");
                break;
            }
            catch (FormatException)
            {
                Console.WriteLine("Введене значення не є числом.");
            }
            catch (OverflowException) when (
                input.TrimStart().StartsWith("-"))
            {
                Console.WriteLine("Значення поза діапазоном: " +
                    "менше за Int32.MinValue.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Значення поза діапазоном: " +
                    "більше за Int32.MaxValue.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Спробу завершено.");
            }
        }
    }
}
