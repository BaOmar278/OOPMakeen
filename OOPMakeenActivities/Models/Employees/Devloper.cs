using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenActivities.Models.Employees
{
    internal class Devloper : Employee
    {
        public Devloper(string name, double salary) : base(name, salary)
        {
        }
        public override double CalculateBonus()
        {
            return salary * 0.15;
        }
    }
    
    }

