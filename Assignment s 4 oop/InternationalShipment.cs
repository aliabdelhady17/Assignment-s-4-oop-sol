using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_s_4_oop
{
    internal class InternationalShipment : Shipment , IInsurable , ITrackable
    {
        private string destinationCountry;
        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentNullException("DestinationCountry cannot be null, empty, or whitespace.");
                }
                destinationCountry = value;
            }
        }
        private decimal customsFee;
        public decimal CustomsFee
        {
            get
            {
                return customsFee;
            }
            set
            {
                if (value >= 0) { customsFee = value; }
            }
        }
        public override decimal EstimatedCost { get { return DeliveryFee + (Weight * 5) + CustomsFee; } }

        public InternationalShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination, decimal customsFee, string destinationCountry) : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
            CustomsFee = customsFee;
            DestinationCountry = destinationCountry;
        }
        public override void PrintShipment()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("International Shipment");
            Console.WriteLine($"Tracking Code      : {TrackingCode}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Estimated Cost     : {EstimatedCost} EGP");
        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report -> TrackingCode: {TrackingCode}, Country: {DestinationCountry}, CustomsFee: {CustomsFee}");
        }
        public decimal CalculateInsurance()
        {
            return 0.12m * EstimatedCost;
        }
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }
    }
}
