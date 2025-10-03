using System;
using System.Text;
using ForSweeft.Tasks;
using ForSweeft.Tasks.Task7;
using ForSweeft.Tasks.Task8;

namespace ForSweeft
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\nChoose task to test (1-8) or 0 to exit:");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        RunTask1();
                        break;
                    case "2":
                        RunTask2();
                        break;
                    case "3":
                        RunTask3();
                        break;
                    case "4":
                        RunTask4();
                        break;
                    case "5":
                        RunTask5();
                        break;
                    case "7":
                        RunTask7();
                        break;
                    case "8":
                        RunTask8();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
        }

        static void RunTask1()
        {
            Console.WriteLine("Enter a string to check palindrome (or empty to skip):");
            string input = Console.ReadLine();
            if (string.IsNullOrEmpty(input)) return;
            Console.WriteLine($"\"{input}\": {Task1.sPalindrome(input)}");
        }

        static void RunTask2()
        {
            Console.WriteLine("Enter an amount to get minimum coins:");
            if (int.TryParse(Console.ReadLine(), out int amount))
            {
                Console.WriteLine($"Amount: {amount} → Min coins: {Task2.MinSplit(amount)}");
            }
            else
            {
                Console.WriteLine("Invalid input!");
            }
        }

        static void RunTask3()
        {
            Console.WriteLine("Enter numbers separated by commas:");
            string input = Console.ReadLine();
            int[] numbers = Array.ConvertAll(input.Split(','), s => int.Parse(s.Trim()));
            Console.WriteLine($"Array: [{string.Join(",", numbers)}] → Smallest missing number: {Task3.NotContains(numbers)}");
        }

        static void RunTask4()
        {
            Console.WriteLine("Enter a parentheses string:");
            string input = Console.ReadLine();
            Console.WriteLine($"\"{input}\": {Task4.IsProperly(input)}");
        }

        static void RunTask5()
        {
            Console.WriteLine("Enter number of stairs:");
            if (int.TryParse(Console.ReadLine(), out int n))
            {
                Console.WriteLine($"Stairs: {n} → Variants: {Task5.CountVariants(n)}");
            }
            else
            {
                Console.WriteLine("Invalid input!");
            }
        }

        static void RunTask7()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            using var context = new SchoolContext();
            var service = new SchoolService(context);

            Console.WriteLine("Enter student name to get teachers (e.g., გიორგი):");
            string studentName = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(studentName))
            {
                Console.WriteLine("Student name cannot be empty!");
                return;
            }

            try
            {
                var teachers = service.GetAllTeachersByStudent(studentName);

                if (teachers.Any())
                {
                    Console.WriteLine($"\nTeachers for {studentName}:");
                    foreach (var teacher in teachers)
                    {
                        Console.WriteLine($"{teacher.FirstName} {teacher.LastName} - {teacher.Subject}");
                    }
                }
                else
                {
                    Console.WriteLine($"No teachers found for student: {studentName}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error retrieving data from database: " + ex.Message);
            }
        }



        static void RunTask8()
        {
            Console.WriteLine("Current Directory: " + Directory.GetCurrentDirectory());
            CountryDataFiles.GenerateCountryDataFiles();
            Console.WriteLine("Countries data files generated successfully!");
        }
    }
}
