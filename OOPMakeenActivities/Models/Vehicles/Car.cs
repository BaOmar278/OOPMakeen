using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenActivities.Models.Vehicles
{
    internal class Car : Vehicle
    {
        public int numberOfDoor { get; set; }
        public Car( string model, string year, string make, int numberOfDoor) : base(model, year, make)
        {
            this.numberOfDoor = numberOfDoor;
        }

        override public void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Number of Doors: {numberOfDoor}");
        }


    }
}
