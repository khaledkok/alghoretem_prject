//الوظيفة الاساسية 
using System;

enum Grade
{
    Rasib,
    Jayid,
    JayidJidan,
    Mumtaz
}

class Student
{
    public int Id;
    public string Name;
    public double Exam1;
    public double Exam2;
    public double Average;
    public Grade Grade;
    public Student Prev;
    public Student Next;
}

class Program
{
    static Student head = null;

    static void Main(string[] args)
    {
        Console.WriteLine("برنامج إدارة الطلاب (القائمة المزدوجة)\n");

        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"إدخال الطالب رقم {i + 1}");
            AddStudentInput();
            Console.WriteLine("--------------------");
        }

        Console.WriteLine("\nقائمة الطلاب:");
        DisplayStudents();

        Console.WriteLine("\nالطلاب محصلتهم أكبر من 85:");
        ShowTopStudents(head);

        Console.WriteLine("\nإضافة طلاب الحملة (الشجرة)");
        CampaignStudents.Insert(1, "Ahmad", 90);
        CampaignStudents.Insert(2, "Sara", 78);
        CampaignStudents.Insert(3, "Omar", 88);
        CampaignStudents.Insert(4, "Lina", 65);
        CampaignStudents.Insert(5, "Khaled", 92);

        CampaignStudents.ShowTopStudents();
        Console.ReadLine();
    }

    static void AddStudentInput()
    {
        Student s = new Student();
        Console.Write("رقم الطالب: ");
        s.Id = int.Parse(Console.ReadLine());
        Console.Write("اسم الطالب: ");
        s.Name = Console.ReadLine();
        Console.Write("علامة الأول: ");
        s.Exam1 = double.Parse(Console.ReadLine());
        Console.Write("علامة الثاني: ");
        s.Exam2 = double.Parse(Console.ReadLine());
        s.Average = (s.Exam1 + s.Exam2) / 2;
        s.Grade = CalculateGrade(s.Average);
        AddStudent(ref head, s);
    }

    static Grade CalculateGrade(double avg)
    {
        if (avg >= 85) return Grade.Mumtaz;
        if (avg >= 75) return Grade.JayidJidan;
        if (avg >= 60) return Grade.Jayid;
        return Grade.Rasib;
    }

    static void AddStudent(ref Student head, Student s)
    {
        if (head == null)
        {
            head = s;
            return;
        }
        Student temp = head;
        while (temp.Next != null)
            temp = temp.Next;
        temp.Next = s;
        s.Prev = temp;
    }

    static void DisplayStudents()
    {
        Student temp = head;
        while (temp != null)
        {
            Console.WriteLine($"{temp.Id} - {temp.Name} - {temp.Average} - {temp.Grade}");
            temp = temp.Next;
        }
    }

    static void ShowTopStudents(Student head)
    {
        Student temp = head;
        while (temp != null)
        {
            if (temp.Average > 85)
                Console.WriteLine(temp.Name + " - " + temp.Average);
            temp = temp.Next;
        }
    }
}