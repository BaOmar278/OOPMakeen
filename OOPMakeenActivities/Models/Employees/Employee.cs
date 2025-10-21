using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenActivities.Models.Employees
{
    internal class Employee
    {
        public string Name { get; set; }
        public double salary;
        public double Salary
        {
            get => salary;
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Salary cannot be negative.");
                    salary = 0;
                }
                else
                {
                    salary = value;
                }
            }
        }

        public Employee(string name, double salary)
        {
            Name = name;
            Salary = salary;
        }

        public virtual double CalculateBonus()
        {
            return Salary * 0.10;
        }
    }
}
