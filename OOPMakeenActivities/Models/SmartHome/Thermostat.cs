using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenActivities.Models.SmartHome
{
    internal class Thermostat : IDevice
    {
        private bool isOn;
        
        public double temperature { get; set; }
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
            if(!isOn)
            {
                Console.WriteLine($"The thermostat is currently {status}.");
                
            }
            else {
                Console.WriteLine($"The thermostat is currently {status} at {temperature}°C.");
            }

               
        }
        
    }
}

