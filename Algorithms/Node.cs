using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algorithms
{
    internal class Node
    {
        public Student Value { get; set; }
        public Node Previous { get; set; }
        public Node Next { get; set; }
        public Node(Student student)
        {
            Value = student;
            Previous = null;
            Next = null;
        }
    }
}
