using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_s_4_oop
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination, string DestinationCountry, decimal CustomsFee)
            : base(TrackingCode, Description, Weight, DeliveryFee, Destination, CustomsFee, DestinationCountry)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"[PRIORITY] Customs Report -> TrackingCode: {TrackingCode}, Country: {DestinationCountry}, CustomsFee: {CustomsFee}");
        }
    }
}
