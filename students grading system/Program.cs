using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace students_grading_system
{
    public class Student
    {
        public string Name { get; set; }
        public List<int> Scores { get; set; } = new List<int>();
        public void AddScore(int score)
        {
            Scores.Add(score);
        }
        public double GetAverage()
        {
            if (Scores.Count == 0) return 0;
            double total = 0;
            foreach (int i in Scores)
            {
                total += i;
            }
            return total / Scores.Count;
        }

        public string GetGrade()
        {
            double average = GetAverage();
            if (average >= 80)
                return "A+";
            else if (average >= 60)
                return "A";
            else
                return "B";
        }
    }
    public class Program
    {
        static void Main(string[] args)
        {
            Student male1 = new Student();
            male1.Name = "Imran";
            male1.AddScore(90);
            male1.AddScore(70);
            male1.AddScore(80);

            Student male2 = new Student();
            male2.Name = "Tioluwani";
            male2.AddScore(60);
            male2.AddScore(68);
            male2.AddScore(56);

            Student male3 = new Student();
            male3.Name = "Ayomide";
            male3.AddScore(80);
            male3.AddScore(57);
            male3.AddScore(67);

            Student male4 = new Student();
            male4.Name = "Bamidele";
            male4.AddScore(58);
            male4.AddScore(45);
            male4.AddScore(36);

            Console.WriteLine("Name: " + male1.Name);
            Console.WriteLine("Average: " + male1.GetAverage());
            Console.WriteLine("Grade: " + male1.GetGrade());
            Console.WriteLine();

            Console.WriteLine("Name: " + male2.Name);
            Console.WriteLine("Average: " + male2.GetAverage());
            Console.WriteLine("Grade: " + male2.GetGrade());
            Console.WriteLine();

            Console.WriteLine("Name: " + male3.Name);
            Console.WriteLine("Average: " + male3.GetAverage());
            Console.WriteLine("Grade: " + male3.GetGrade());
            Console.WriteLine();

            Console.WriteLine("Name: " + male4.Name);
            Console.WriteLine("Average: " + male4.GetAverage());
            Console.WriteLine("Grade: " + male4.GetGrade());
        }
    }
}