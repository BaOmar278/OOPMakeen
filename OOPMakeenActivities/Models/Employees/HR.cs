using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenActivities.Models.Employees
{
    internal class HR
    {
        public HR() { }
        public void DisplayEmployeeBonus(Employee employee)
        {
            double bonus = employee.CalculateBonus();
            Console.WriteLine($"Employee: {employee.Name}, Bonus: {bonus}");
        }
    }
}
