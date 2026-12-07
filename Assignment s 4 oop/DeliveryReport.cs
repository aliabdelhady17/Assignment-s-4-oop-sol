using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_s_4_oop
{
    internal class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            if (shipment != null)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            if (shipment != null)
            {
                Console.WriteLine(shipment.CalculateInsurance());
            }
        }

    }
}
