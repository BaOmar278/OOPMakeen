using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenActivities.Models.Animals
{
    internal abstract class Animal
    {
        public string Name { get; set; }
        abstract public void MakeSound();

    }
}
