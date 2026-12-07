using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_s_4_oop
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination)
            : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
        }
        public override decimal EstimatedCost => DeliveryFee + (Weight * 5m);

        public override void PrintShipment()
        {
            Console.WriteLine($"Completed Shipment -> Tracking Code: {TrackingCode}, Cost: {EstimatedCost} EGP");
        }
    }
}
