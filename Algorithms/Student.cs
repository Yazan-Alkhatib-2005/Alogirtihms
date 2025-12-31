using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algorithms
{
    internal class Student
    {
        public int Id { get; set; }
        public Grade Grade { get; private set; }
        public string Name { get; set; }
        public string Governorate { get; set; }
        public double Exam1 { get; set; }
        public double Exam2 { get; set; }
        public double AverageScore { get; private set; }
        public Student(int id, string fullName, string governorate, double test1Score, double test2Score)
        {
            Id = id;
            Name = fullName;
            Governorate = governorate;
            Exam1 = test1Score;
            Exam2 = test2Score;
        }
        public void CalculateAverageAndGrade()
        {
            AverageScore = (Exam1 + Exam2) / 2.0;
            Grade = DetermineGrade(AverageScore);
        }
        public void Print()
        {
            Console.WriteLine($"Student number: {Id}");
            Console.WriteLine($"Full name: {Name}");
            Console.WriteLine($"The governorate: {Governorate}");
            Console.WriteLine($"First test mark: {Exam1}");
            Console.WriteLine($"Second test mark: {Exam2}");
            Console.WriteLine($"The rate: {{Average: {AverageScore}");
            Console.WriteLine($"Appreciation: {Grade}");
            Console.WriteLine("=======================");
        }
        private Grade DetermineGrade(double average)
        {
            if (average >= 90) return Grade.Excellent;
            else if (average >= 75) return Grade.Verygood;
            else if (average >= 60) return Grade.Good;
            else return Grade.Bad;
        }
    }
}
