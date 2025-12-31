using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algorithms
{
    public enum Grade
    {
        Bad, Good, Verygood, Excellent
    }

    class Program
    {
        static DoublyLinkedList studentList = new DoublyLinkedList();

        static void Main(string[] args)
        {
            Console.WriteLine(" Student Data Management System");
            Input();
            bool end = false;
            while (!end)
            {
                DisplayMainMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        DisplayAllStudents();
                        break;
                    case "2":
                        AddNewStudent();
                        break;
                    case "3":
                        SortStudents();
                        break;
                    case "4":
                        SearchStudents();
                        break;

                    case "5":
                        end = true;
                        Console.WriteLine("System closing");
                        break;
                    default:
                        Console.WriteLine("Incorrect entry")
                ; break;

                }
            }
        }
        static void Input()
        {
            Console.WriteLine("Enter 5 students");

            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"\n=====Student number {i} ====");

                try
                {
                    Console.Write("Student number: ");
                    int id = int.Parse(Console.ReadLine());

                    Console.Write("Full name: {FullName}: ");
                    string name = Console.ReadLine();

                    Console.Write("The governorate: ");
                    string governorate = Console.ReadLine();

                    Console.Write("First test mark: {Test1Score}: ");
                    double test1 = (double.Parse(Console.ReadLine()));

                    Console.Write("Second test mark: {Test2Score}: ");
                    double test2 = (double.Parse(Console.ReadLine()));

                    Student newStudent = new Student(id, name, governorate, test1, test2);

                    Console.Write("\nAdd at beginning or end ?");
                    string positionChoice = Console.ReadLine();

                    if (positionChoice == "1")
                    {
                        studentList.AddFirst(newStudent);
                        Console.WriteLine(" Added at the start");
                    }
                    else if (positionChoice == "2")
                    {
                        studentList.AddLast(newStudent);
                        Console.WriteLine(" Added at the end!");
                    }
                    else
                    {
                        Console.WriteLine("Error, adding at the end");
                        studentList.AddLast(newStudent);
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Data entry error! Please enter correct values .");
                    i--;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurred : {ex.Message}");
                    i--;
                }
            }

            Console.WriteLine("\n Added 5 students successfully");

        }
        static void DisplayMainMenu()
        {
            Console.Clear();
            Console.WriteLine("     Student Data Management System    ");
            Console.WriteLine("1.  Show all students");
            Console.WriteLine("2. Add new student");
            Console.WriteLine("3. Sorting the students");
            Console.WriteLine("4. Searching for students");
            Console.WriteLine("5. Exit");
            Console.WriteLine("===================================");
            Console.Write("Please choose an option number: ");
        }

        static void DisplayAllStudents()
        {
            Console.WriteLine("    Display All    ");
            studentList.PrintAll();
            Console.ReadKey();
        }
        static void AddNewStudent()
        {
            Console.WriteLine("  Add new student");


            try
            {
                Console.Write("Student number: ");
                int id = int.Parse(Console.ReadLine());

                Console.Write("Full name: ");
                string name = Console.ReadLine();

                Console.Write("The governorate: ");
                string governorate = Console.ReadLine();

                Console.Write("Enter the first test mark (0-100): ");
                double test1 = (double.Parse(Console.ReadLine()));

                Console.Write("Enter the second test mark (0-100): ");
                double test2 = (double.Parse(Console.ReadLine()));

                Student newStudent = new Student(id, name, governorate, test1, test2);

                Console.WriteLine("\nWhere do you want to add the student?؟");
                Console.WriteLine("1. Start of the list");
                Console.WriteLine("2. End of the list");
                Console.Write("Your choice : ");

                string positionChoice = Console.ReadLine();

                if (positionChoice == "1")
                {
                    studentList.AddFirst(newStudent);
                    Console.WriteLine("The student was successfully added at the beginning of the list !");
                }
                else if (positionChoice == "2")
                {
                    studentList.AddLast(newStudent);
                    Console.WriteLine("The student was successfully added at the end of the list!");
                }
                else
                {
                    Console.WriteLine("Incorrect choice! It will be added at the end of the list by default.");
                    studentList.AddLast(newStudent);
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Data entry error! Please enter valid values.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }


        }
        static void SortStudents()
        {
            Console.Clear();
            Console.WriteLine("          Sorting the students     ");
            Console.WriteLine("              ===============           ");
            Console.WriteLine("1. Sort by name (from A to Z)");
            Console.WriteLine("2. Sort by total (from lowest to highest)");
            Console.Write("Your choice: ");
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    studentList.SortByName();
                    Console.WriteLine("Students have been successfully sorted by name (from A to Z)!");
                    break;
                case "2":
                    studentList.SortByAverageAscending();
                    Console.WriteLine("The students were successfully sorted by the total score (from lowest to highest)!");
                    break;
                default:
                    Console.WriteLine("Incorrect choice!");
                    break;
            }
            Console.ReadKey();

        }
        static void SearchStudents()
        {
            Console.WriteLine("          Searching for students           ");
            Console.WriteLine("=======================================");
            Console.WriteLine("1. Search by rating");
            Console.WriteLine("2. Search by rate");
            Console.Write("Your choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    SearchByGradeMenu();
                    break;
                case "2":
                    SearchByScoreRange();
                    break;
                default:
                    Console.WriteLine("Incorrect choice!");
                    break;
            }
            Console.ReadKey();
        }
        static void SearchByGradeMenu()
        {
            Console.WriteLine("\nSelect the desired rating:");
            Console.WriteLine("1. Excellent (90-100)");
            Console.WriteLine("2. Very good (75-89)");
            Console.WriteLine("3. Good (60-74)");
            Console.WriteLine("4. Popular (0-59)");
            Console.Write("Your choice: ");

            string choice = Console.ReadLine();
            Grade grade;

            switch (choice)
            {
                case "1": grade = Grade.Excellent; break;
                case "2": grade = Grade.Verygood; break;
                case "3": grade = Grade.Good; break;
                case "4": grade = Grade.Bad; break;
                default:
                    Console.WriteLine(" Incorrect choice!");
                    return;
            }

            List<Student> results = studentList.SearchByGrade(grade);

            DisplaySearchResults(results, $"Students who received a grade {grade}");
            Console.ReadKey();
        }
        static void SearchByScoreRange()
        {
            try
            {
                Console.Write("\nEnter the minimum rate: ");
                string m = Console.ReadLine();


                List<Student> results = studentList.SearchByGovernorate(m);

                DisplaySearchResults(results, $"students with {m}");
            }
            catch (FormatException)
            {
                Console.WriteLine(" Data entry error!");
            }
            Console.ReadKey();
        }
        static void DisplaySearchResults(List<Student> results, string title)
        {
            Console.WriteLine($"        {title} ({results.Count} Student)       ");
            Console.WriteLine($"======================================");

            if (results.Count == 0)
            {
                Console.WriteLine(" No student was found!");
                return;
            }

            foreach (var student in results)
            {
                student.Print();
            }
            Console.ReadKey();
        }
    }

}

