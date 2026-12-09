using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Linq;

public class Student
{
    public int OrderNo { get; set; }
    public string StudentName { get; set; } = "";
}

class Program
{
    static void WriteStudent(BinaryWriter writer, Student student)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(student.StudentName);
        writer.Write(student.OrderNo);
        writer.Write(bytes.Length);
        writer.Write(bytes);
    }

    static Student ReadStudent(BinaryReader reader)
    {
        int number = reader.ReadInt32();
        int length = reader.ReadInt32();
        if (length < 0 || length > reader.BaseStream.Length -
            reader.BaseStream.Position)
            throw new InvalidDataException("Некоректна довжина імені");
        byte[] bytes = reader.ReadBytes(length);
        if (bytes.Length != length)
            throw new EndOfStreamException();
        return new Student { OrderNo = number,
            StudentName = Encoding.UTF8.GetString(bytes) };
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        var students = new List<Student>
        {
            new Student { OrderNo = 1, StudentName = "Олександр" },
            new Student { OrderNo = 2, StudentName = "Іван" },
            new Student { OrderNo = 3, StudentName = "Марія" },
            new Student { OrderNo = 4, StudentName = "Анна-Марія" },
            new Student { OrderNo = 5, StudentName = "" }
        };
        string path = Path.Combine(AppContext.BaseDirectory, "students.bin");
        using (var stream = new FileStream(path, FileMode.Create))
        using (var writer = new BinaryWriter(stream))
            foreach (var student in students)
                WriteStudent(writer, student);

        var restored = new List<Student>();
        using (var stream = new FileStream(path, FileMode.Open))
        using (var reader = new BinaryReader(stream))
            while (stream.Position < stream.Length)
                restored.Add(ReadStudent(reader));

        Console.WriteLine("Відновлений список студентів:");
        foreach (var student in restored)
            Console.WriteLine($"{student.OrderNo}. {student.StudentName}");
        bool equal = students.Select(s => (s.OrderNo, s.StudentName))
            .SequenceEqual(restored.Select(s => (s.OrderNo, s.StudentName)));
        Console.WriteLine($"Списки збігаються: {(equal ? "так" : "ні")}");
        Console.WriteLine($"Розмір файла: {new FileInfo(path).Length} байт");
    }
}
