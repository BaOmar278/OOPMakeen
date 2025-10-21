using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenActivities.Models
{
    internal class Student
    {
        public string name { get; set; }
        public int id { get; set; }
        public int[] grades { get; set; }
        public Student(string name, int id)
        {
            this.name = name;
            this.id = id;
            this.grades = new int[5];
        }

        public void addGrade(int grade)
        {
            for (int i = 0; i < grades.Length; i++)
            {
                if (grades[i] == 0)
                {
                    grades[i] = grade;
                    break;
                }
            }


        }

        public double CalculateAverage()
        {
            if (grades.Length == 0)
                return 0;
            double sum = 0;
            foreach (int grade in grades)
            {
                sum += grade;
            }
            return sum / grades.Length;
        }

        public void PrintStudentReport()
        {
            Console.WriteLine($"Name: {name}, ID: {id}, Average Grade: {CalculateAverage()}");
        }
    }
}
