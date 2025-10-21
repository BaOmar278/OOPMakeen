using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenActivities.Models.Vehicles
{
    internal class Truck : Vehicle
    {
        public int loadCapacity { get; set; }
        public Truck(string model, string year, string make, int loadCapacity) : base(model, year, make)
        {
            this.loadCapacity = loadCapacity;
        }
        override public void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Load Capacity: {loadCapacity} kg");
        }

    }
}
