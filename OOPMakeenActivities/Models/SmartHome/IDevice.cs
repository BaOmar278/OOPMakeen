using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenActivities.Models.SmartHome
{
    internal interface IDevice
    {
        void TurnOn();
        void TurnOff();
        void ShowStatus();
    }
}
