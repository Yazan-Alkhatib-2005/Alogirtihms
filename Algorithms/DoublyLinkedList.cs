using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algorithms
{
    internal class DoublyLinkedList
    {
        private Node head;
        private Node tail;
        private int count;

        public int Count => count;
        public bool IsEmpty => count == 0;

        public DoublyLinkedList()
        {
            head = null;
            tail = null;
            count = 0;
        }
        public void AddFirst(Student student)
        {
            Node newNode = new Node(student);
            if (IsEmpty)
            {
                head = tail = newNode;
            }
            else
            {
                newNode.Next = head;
                head.Previous = newNode;
                head = newNode;
            }
            count++;
        }
        public void AddLast(Student student)
        {
            Node newNode = new Node(student);

            if (IsEmpty)
            {
                head = tail = newNode;
            }
            else
            {
                tail.Next = newNode;
                newNode.Previous = tail;
                tail = newNode;
            }
            count++;
        }
        public List<Student> SearchByGrade(Grade grade)
        {
            List<Student> result = new List<Student>();
            SearchByGradeHelper(head, grade, result);
            return result;
        }
        private void SearchByGradeHelper(Node current, Grade grade, List<Student> result)
        {
            if (current == null)
                return;
            if (current.Value.Grade == grade)
                result.Add(current.Value);
            SearchByGradeHelper(current.Next, grade, result);
        }
        public List<Student> SearchByGovernorate(string governorate)
        {
            List<Student> result = new List<Student>();
            SearchByGovernorateHelper(head, governorate, result);
            return result;
        }
        public void SortByName()
        {
            if (count <= 1) return;
            Student[] students = ToArray();
            Clear();
            for (int i = 0; i < students.Length - 1; i++)
            {
                for (int j = 0; j < students.Length - i - 1; j++)
                {
                    if (string.Compare(students[j].Name, students[j + 1].Name, StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        Student temp = students[j];
                        students[j] = students[j + 1];
                        students[j + 1] = temp;
                    }
                }
            }
            foreach (var student in students)
            {
                AddLast(student);
            }
        }
        private void SearchByGovernorateHelper(Node current, string governorate, List<Student> result)
        {
            if (current == null)
                return;
            if (current.Value.Governorate.Equals(governorate, StringComparison.OrdinalIgnoreCase))
                result.Add(current.Value);
            SearchByGovernorateHelper(current.Next, governorate, result);
        }




        private Student[] ToArray()
        {
            Student[] students = new Student[count];
            Node current = head;
            int index = 0;

            while (current != null)
            {
                students[index++] = current.Value;
                current = current.Next;
            }

            return students;
        }


        public void Clear()
        {
            head = null;
            tail = null;
            count = 0;
        }
        public List<Student> GetAll()
        {
            List<Student> students = new List<Student>();
            Node current = head;

            while (current != null)
            {
                students.Add(current.Value);
                current = current.Next;
            }

            return students;
        }

        public void PrintAll()
        {
            if (IsEmpty)
            {
                Console.WriteLine("List is empty!"); return;
            }

            Console.WriteLine($"\n      Student List    ");

            Node current = head;

            while (current != null)
            {
                current.Value.Print();
                current = current.Next;
            }
        }
        public void SortByAverageAscending()
        {
            if (count <= 1) return;
            Student[] students = ToArray();
            Clear();
            for (int i = 0; i < students.Length - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < students.Length; j++)
                {
                    if (students[j].AverageScore < students[minIndex].AverageScore)
                    {
                        minIndex = j;
                    }
                }

                if (minIndex != i)
                {
                    Student temp = students[i];
                    students[i] = students[minIndex];
                    students[minIndex] = temp;
                }
            }
            foreach (var student in students)
            {
                AddLast(student);
            }

        }
    }
}
