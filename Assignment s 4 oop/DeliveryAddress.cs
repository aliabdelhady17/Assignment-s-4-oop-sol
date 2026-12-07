using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_s_4_oop
{
    internal class DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string City, string Street, int BuildingNumber)
        {
            this.City = City;
            this.Street = Street;
            this.BuildingNumber = BuildingNumber;
        }
        public string GetFullAddress()
        {
            return $" city : {City}, street : {Street} ,BuildingNumber : {BuildingNumber} ";
        }
    }
}
