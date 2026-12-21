using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ConsoleApp19
{
    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }

        public string ToFileLine()
        {
            return $"{Id}|{Name}|{Surname}";
        }

        public static Student FromFileLine(string line)
        {
            string[] parts = line.Split('|');
            return new Student
            {
                Id = int.Parse(parts[0]),
                Name = parts[1],
                Surname = parts[2]
            };
        }

        public override string ToString()
        {
            return $"ID: {Id} | Ad: {Name} | Soyad: {Surname}";
        }
    }

    internal class Program
    {
        static string filePath = "students.txt";

        static List<Student> ReadStudentsFromFile()
        {
            List<Student> students = new List<Student>();

            if (!File.Exists(filePath))
            {
                return students;
            }

            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            using (StreamReader sr = new StreamReader(fs))
            {
                string? line;
                while ((line = sr.ReadLine()) != null)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        students.Add(Student.FromFileLine(line));
                    }
                }
            }

            return students;
        }

        static void SaveStudentsToFile(List<Student> students)
        {
            using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            using (StreamWriter sw = new StreamWriter(fs))
            {
                foreach (var student in students)
                {
                    sw.WriteLine(student.ToFileLine());
                }
            }
        }

        static void AddStudent(Student student)
        {
            using (FileStream fs = new FileStream(filePath, FileMode.Append, FileAccess.Write))
            using (StreamWriter sw = new StreamWriter(fs))
            {
                sw.WriteLine(student.ToFileLine());
            }

            Console.WriteLine("Telebe fayla elave olundu.");
        }

        static void DeleteStudentById(int id)
        {
            List<Student> students = ReadStudentsFromFile();
            Student? target = students.FirstOrDefault(s => s.Id == id);

            if (target == null)
            {
                Console.WriteLine($"ID = {id} olan telebe tapilmadi.");
                return;
            }

            students.Remove(target);
            SaveStudentsToFile(students);
            Console.WriteLine($"ID = {id} olan telebe silindi.");
        }

        static void ShowStudents()
        {
            List<Student> students = ReadStudentsFromFile();

            if (students.Count == 0)
            {
                Console.WriteLine("Faylda telebe yoxdur.");
                return;
            }

            foreach (var student in students)
            {
                Console.WriteLine(student);
            }
        }

        static void GetStudentById(int id)
        {
            List<Student> students = ReadStudentsFromFile();
            Student? student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                Console.WriteLine($"ID = {id} olan telebe tapilmadi.");
                return;
            }

            Console.WriteLine(student);
        }

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n--- Menyular ---");
                Console.WriteLine("1. Student add");
                Console.WriteLine("2. Student delete (ID-e gore)");
                Console.WriteLine("3. Show students");
                Console.WriteLine("4. Get student by ID");
                Console.WriteLine("0. Cixis");
                Console.Write("Seciminizi edin: ");

                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Id daxil edin: ");
                        int id = int.Parse(Console.ReadLine()!);

                        Console.Write("Name daxil edin: ");
                        string name = Console.ReadLine()!;

                        Console.Write("Surname daxil edin: ");
                        string surname = Console.ReadLine()!;

                        AddStudent(new Student { Id = id, Name = name, Surname = surname });
                        break;

                    case "2":
                        Console.Write("Silinecek telebenin Id-sini daxil edin: ");
                        int deleteId = int.Parse(Console.ReadLine()!);
                        DeleteStudentById(deleteId);
                        break;

                    case "3":
                        ShowStudents();
                        break;

                    case "4":
                        Console.Write("Axtarilan telebenin Id-sini daxil edin: ");
                        int searchId = int.Parse(Console.ReadLine()!);
                        GetStudentById(searchId);
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Yanlis secim!");
                        break;
                }
            }
        }
    }
}