using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_s_4_oop
{
    internal abstract class Shipment
    {
        #region variables
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        #endregion

        #region prop
        public string TrackingCode
        {
            get
            {
                return trackingCode;
            }
            private set
            {
                if (!string.IsNullOrEmpty(value))
                    trackingCode = value;
            }


        }
        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    description = value;
            }
        }
        public decimal Weight
        {
            get
            {
                return weight;
            }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }
        public decimal DeliveryFee
        {
            get
            {
                return deliveryFee;
            }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }
        public DeliveryAddress Destination { get; set; }
        public abstract decimal EstimatedCost { get ;  }
        #endregion

        #region construtors
        public Shipment(string TrackingCode)
        {
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = default;
            this.TrackingCode = TrackingCode;

        }
        public Shipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination)
        {
            this.TrackingCode = TrackingCode;
            this.Description = Description;
            this.Weight = Weight;
            this.DeliveryFee = DeliveryFee;
            this.Destination = Destination;

        }
        #endregion

        #region methods
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }
        public abstract void PrintShipment();
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
            {
                Weight = newWeight;
            }
        }

        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            if (newWeight > 0 && packingWeight >= 0)
            {
                Weight = newWeight + packingWeight;
            }
        }
        #endregion
    }
}
