using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenActivities.Models.SmartHome
{
    internal class Light : IDevice
    {
        private bool isOn;
        public void TurnOn()
        {
            isOn = true;
           
        }
        public void TurnOff()
        {
            isOn = false;
        
        }
        public void ShowStatus()
        {
            string status = isOn ? "ON" : "OFF";
            Console.WriteLine($"The light is currently {status}.");
        }

        
    }
}
