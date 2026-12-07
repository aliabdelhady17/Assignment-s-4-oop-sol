using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_s_4_oop
{
    internal class DeliveryCenter
    {
        private Shipment[] shipments;
        private int count;
        private string centerName = string.Empty;


        public Driver? Driver { get; set; }

        public string CenterName
        {
            get { return centerName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    centerName = value;
            }
        }

        public DeliveryCenter()
        {
            shipments = new Shipment[20];
            count = 0;
        }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            shipments = new Shipment[20];
            count = 0;
        }

        public Shipment this[int index]
        {
            get
            {
                if (shipments != null && index >= 0 && index < count)
                    return shipments[index];

                return default;
            }
            set
            {
                if (shipments != null && index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }

        public Shipment this[string TrackingCode]
        {
            get
            {
                if (shipments == null || string.IsNullOrWhiteSpace(TrackingCode))
                    return default;

                for (int i = 0; i < count; i++)
                {
                    if (shipments[i] != null && shipments[i].TrackingCode == TrackingCode)
                        return shipments[i];
                }

                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipments == null)
                shipments = new Shipment[20];

            if (count >= shipments.Length)
                return false;

            shipments[count] = shipment;
            count++;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (shipments == null || string.IsNullOrWhiteSpace(trackingCode))
                return false;

            for (int i = 0; i < count; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }

                    shipments[count - 1] = null!;
                    count--;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            if (shipments == null || count == 0)
            {
                Console.WriteLine("No shipments found.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                if (shipments[i] != null)
                {
                    shipments[i].PrintShipment();
                }
            }
        }
        public void PrintTrackingStatuses()
        {
            if (shipments == null || count == 0)
            {
                Console.WriteLine("No shipments found.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                if (shipments[i] is ITrackable trackable)
                {
                    Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
        }
    }
}
