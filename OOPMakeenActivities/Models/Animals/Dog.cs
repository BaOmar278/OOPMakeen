using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenActivities.Models.Animals
{
    internal class Dog: Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Woof!");
        }
    
    }
}
