using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenActivities.Models.Vehicles
{
    internal class Vehicle
    {

        public string model { get; set; }
        public string year { get; set; }
        public string make { get; set; }

        public Vehicle(string model, string year, string make)
        {
            this.model = model;
            this.year = year;
            this.make = make;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Vehicle Make: {make}");
            Console.WriteLine($"Vehicle Model: {model}");
            Console.WriteLine($"Vehicle Year: {year}");
        }
    }
}
