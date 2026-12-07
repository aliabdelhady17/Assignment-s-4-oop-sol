using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_s_4_oop
{
    internal class StandardShipment : Shipment , IInsurable , ITrackable
    {
        public StandardShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination) : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {

        }
        public override decimal EstimatedCost { get { return DeliveryFee + (Weight * 5) ; } }

        public decimal CalculateInsurance()
        {
            return 0.05m * EstimatedCost;
        }
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready.";
        }


        public override void PrintShipment()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Standard Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
}
