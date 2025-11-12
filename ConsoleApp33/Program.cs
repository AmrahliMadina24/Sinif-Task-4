using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp33
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { -2, 5, 6, 73, -12 };
            Console.WriteLine("1) Müsbət ədədlərin cəmi:");
            Console.WriteLine(TaskSolutions.Task1.SumOfPositives(arr));
            Console.WriteLine();

            var list = new List<int> { 1, 2, 2, 3, 2, 4, 3 };
            Console.WriteLine("2) Unikal ədədlər (sıra qorunur):");
            Console.WriteLine(string.Join(", ", TaskSolutions.Task2.UniquePreserveOrder(list)));
            Console.WriteLine();

            var input = new List<string> { "Ali:25", "abc", "Nigar:30", "Murad:200" };
            Console.WriteLine("3) Düzgün formatlı insanlar:");
            var people = TaskSolutions.Task3.ParsePeople(input);
            foreach (var p in people)
                Console.WriteLine($"{p.Name} - {p.Age}");
            Console.WriteLine();

            var students = new List<TaskSolutions.Student>
            {
                new TaskSolutions.Student { Name = "A", Grades = new List<int> { 80, 75, 90 } },
                new TaskSolutions.Student { Name = "B", Grades = new List<int> { 60, 65, 55 } },
                new TaskSolutions.Student { Name = "C", Grades = new List<int>() }
            };

            Console.WriteLine("4) Orta qiyməti 70 və yuxarı olan tələbələr:");
            var filtered = TaskSolutions.Task4.FilterByAverage(students, 70);
            foreach (var s in filtered)
                Console.WriteLine($"{s.Name} - Orta: {s.Grades.Average():F1}");
            Console.WriteLine();

            // Yeni tapşırıq (Task5 - Compress)
            Console.WriteLine("5) String sıxlaşdırma nümunələri:");
            string ex1 = "aaabc";
            string ex2 = "hhhhkk";
            string ex3 = "abc";
            Console.WriteLine($"{ex1} → {TaskSolutions.Task5.Compress(ex1)}");
            Console.WriteLine($"{ex2} → {TaskSolutions.Task5.Compress(ex2)}");
            Console.WriteLine($"{ex3} → {TaskSolutions.Task5.Compress(ex3)}");
        }
    }

   
    namespace TaskSolutions
    {
        public static class Task1
        {
            public static int SumOfPositives(int[] numbers)
            {
                if (numbers == null || numbers.Length == 0)
                    return 0;

                int sum = 0;
                foreach (var n in numbers)
                {
                    if (n > 0)
                        sum += n;
                }
                return sum;
            }
        }

        public static class Task2
        {
            public static List<int> UniquePreserveOrder(List<int> numbers)
            {
                if (numbers == null)
                    return new List<int>();

                List<int> result = new List<int>();
                HashSet<int> seen = new HashSet<int>();

                foreach (var n in numbers)
                {
                    if (!seen.Contains(n))
                    {
                        seen.Add(n);
                        result.Add(n);
                    }
                }
                return result;
            }
        }

        public static class Task3
        {
            public static List<Person> ParsePeople(List<string> lines)
            {
                List<Person> result = new List<Person>();

                if (lines == null)
                    return result;

                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    var parts = line.Split(':');
                    if (parts.Length != 2)
                        continue;

                    string name = parts[0].Trim();
                    if (int.TryParse(parts[1].Trim(), out int age))
                    {
                        if (age >= 0 && age <= 150)
                            result.Add(new Person { Name = name, Age = age });
                    }
                }

                return result;
            }
        }

        public static class Task4
        {
            public static List<Student> FilterByAverage(List<Student> students, double threshold)
            {
                List<Student> result = new List<Student>();

                if (students == null)
                    return result;

                foreach (var s in students)
                {
                    if (s.Grades == null || s.Grades.Count == 0)
                        continue;

                    double avg = s.Grades.Average();
                    if (avg >= threshold)
                        result.Add(s);
                }

                return result;
            }
        }

        
        public static class Task5
        {
            public static string Compress(string s)
            {
                if (string.IsNullOrEmpty(s))
                    return "";

                
                foreach (char c in s)
                {
                    if (!char.IsLetter(c))
                        return "";
                }

                string result = "";
                int count = 1;

                for (int i = 1; i <= s.Length; i++)
                {
                    if (i < s.Length && s[i] == s[i - 1])
                    {
                        count++;
                    }
                    else
                    {
                        result += s[i - 1].ToString() + count;
                        count = 1;
                    }
                }

                return result;
            }
        }

        public class Person
        {
            public string Name { get; set; }
            public int Age { get; set; }
        }

        public class Student
        {
            public string Name { get; set; }
            public List<int> Grades { get; set; }
        }
    }
}
