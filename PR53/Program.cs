using System;
using System.IO;
using System.Text;

class Program
{
    static void ShowFile(string path)
    {
        using (StreamReader reader = new StreamReader(path))
        {
            string? line;
            int i = 1;
            while ((line = reader.ReadLine()) != null)
                Console.WriteLine($"{i++}: {line}");
        }
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        string path = Path.Combine(AppContext.BaseDirectory,
                                   "numbers.txt");
        int first = 1, second = 25, third = 307;
        int replacement = 4567;
        var utf8 = new UTF8Encoding(false);

        using (StreamWriter writer = new StreamWriter(path, false, utf8))
            writer.WriteLine(first.ToString("D8"));
        Console.WriteLine("1. Створено файл:");
        ShowFile(path);

        using (StreamReader reader = new StreamReader(path))
        {
            int restored = int.Parse(reader.ReadLine()!);
            Console.WriteLine($"2. Зчитане число: {restored}");
        }

        using (StreamWriter writer = new StreamWriter(path, true, utf8))
        {
            writer.WriteLine(second.ToString("D8"));
            writer.WriteLine(third.ToString("D8"));
        }
        Console.WriteLine("3. Додано два числа:");
        ShowFile(path);

        Console.WriteLine("4. Вміст до заміни:");
        ShowFile(path);

        int lineLength = 8 + Environment.NewLine.Length;
        using (FileStream stream = new FileStream(path,
                   FileMode.Open, FileAccess.Write))
        {
            stream.Position = lineLength;
            using (StreamWriter writer = new StreamWriter(stream, utf8))
            {
                writer.Write(replacement.ToString("D8"));
                writer.Flush();
            }
        }
        Console.WriteLine("5. Вміст після заміни:");
        ShowFile(path);
    }
}