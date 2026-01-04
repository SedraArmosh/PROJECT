using System;
enum Grade
{
    Fail,
    Good,
    VeryGood,
    Excellent
}
class Student
{
    public string FirstName;
    public string LastName;
    public string City;
    public double Exam1;
    public double Exam2;
    public double Average;
    public Grade Grade;
}
class Node
{
    public Student Data;
    public Node Next;
    public Node Previous;
}
class DoublyLinkedList
{
    public Node Head;
    public Node Tail;
    public void AddLast(Student student)
    {
        Node newNode = new Node();
        newNode.Data = student;
        if (Head == null)
        {
            Head = Tail = newNode;
        }
        else
        {
            Tail.Next = newNode;
            newNode.Previous = Tail;
            Tail = newNode;
        }
    }
    public void Display()
    {
        Node Current = Head;
        while (Current != null)
        {
            Student s = Current.Data;
            Console.WriteLine($"{s.FirstName} {s.LastName} - {s.City} - {s.Average} - {s.Grade}");
            Current = Current.Next;
        }
    }
    public void SortByFirstName()
    {
        Node Current = Head;
        while (Current != null)
        {
            Node index = Current.Next;
            while (index != null)
            {
                if (string.Compare(Current.Data.FirstName,index.Data.FirstName) > 0)
                {
                    Student temp = Current.Data;
                    Current.Data = index.Data;
                    index.Data = temp;
                }
                index = index.Next;
            }
            Current = Current.Next;
        }
    }
    public void SearchRecursive(Node node, double mark)
    {
        if (node == null) return;
        if (node.Data.Average == mark)
        {
            Student s = node.Data;
            Console.WriteLine($"{s.FirstName} {s.LastName} - {s.Average}");
        }
        SearchRecursive(node.Next, mark);
    }
}

namespace Student_Data_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DoublyLinkedList list = new DoublyLinkedList();
            for(int i  = 0; i<5; i++)
            {
                Student s = new Student();
                Console.WriteLine("Entre first name:");
                s.FirstName = Console.ReadLine();
                Console.WriteLine("Entre last name:");
                s.LastName = Console.ReadLine();
                Console.WriteLine("Entre city:");
                s.City = Console.ReadLine();
                Console.WriteLine("Entre exam 1 mark:");
                s.Exam1 = double.Parse(Console.ReadLine());
                Console.WriteLine("Entre exam 2 mark:");
                s.Exam2 = double.Parse(Console.ReadLine());
                s.Average = (s.Exam1 + s.Exam2) / 2;
                s.Grade = GetGrade(s.Average);

                list.AddLast(s);
            }
            list.SortByFirstName();
            Console.WriteLine("\nStudents after sorting:");
            list.Display();
            Console.WriteLine("\nEnter average mark to search:");
            double mark = double.Parse(Console.ReadLine());
            list.SearchRecursive(list.Head, mark);
            Console.WriteLine("\nDo you want to add a new student? (y/n)");
            string Choice = Console.ReadLine();

            while (Choice == "y")
            {
                Student s = new Student();
                Console.WriteLine("Enter first name:");
                s.FirstName = Console.ReadLine();
                Console.WriteLine("Enter last name:");
                s.LastName = Console.ReadLine();
                Console.WriteLine("Enter city:");
                s.City = Console.ReadLine();
                Console.WriteLine("Entre exam 1 mark:");
                s.Exam1 = double.Parse(Console.ReadLine());
                Console.WriteLine("Entre exam 2 mark:");
                s.Exam2 = double.Parse(Console.ReadLine());
                s.Average = (s.Exam1 + s.Exam2) / 2;
                s.Grade = GetGrade(s.Average);

                list.AddLast(s);
                Console.WriteLine("\nDo you want to add a new student? (y/n)");
                Choice = Console.ReadLine();
            }
        }
        static Grade GetGrade(double average)
        {
            if (average >= 85)
                return Grade.Excellent;
            else if (average >= 75)
                return Grade.VeryGood;
            else if (average >= 60)
                return Grade.Good;
            else
                return Grade.Fail;
        }
    }
}
