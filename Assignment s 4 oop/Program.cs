using System.Diagnostics.Contracts;

namespace Assignment_s_4_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            // a) What is Abstraction in Object-Oriented Programming?
            //Hiding complex internal implementation details and exposing only the essential features or behavior of an object—focusing on what an object does rather than how it does it.

            // b) Why is abstraction considered one of the four pillars of OOP?
            //It reduces complexity and improves maintainability: internal implementation changes do not break external code that relies on the exposed interface.

            #endregion

            #region Q2
            //a) What is the difference between an Abstract Class and an Interface?
            //Abstract Class : Keyword :abstract ,classRelationship : is-a (Shared base for closely related classes) , Inheritance : A class can inherit from only one abstract class , Fields & State : Can contain fields/variables and maintain state ,Constructors : Can have constructors , Methods : Can mix abstract methods (no body) and regular methods (with implementation)
            // Interface : Keyword : interface , Relationship : can-do (Contract/capability that unrelated classes can implement) , Inheritance : A class can implement multiple interfaces , Fields & State : Cannot contain instance fields (no object state) , Constructors : Cannot have constructors , Methods : Declares method/property signatures (supports default implementations in modern C#)


            //b) When would you choose an Interface instead of an Abstract Class?
            //When unrelated classes need to share the same behavior or capability.
            // When a class needs to fulfill multiple contracts at once.
            // When you want loose coupling and clean separation between contract and implementation.

            //c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            //Multiple abstract classes: No 
            //Multiple interfaces: Yes, a class can implement multiple interfaces.

            #endregion

            #region Q8
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");

            DeliveryAddress addr1 = new DeliveryAddress("Kafr El-Sheikh", "Main St", 10);
            DeliveryAddress addr2 = new DeliveryAddress("Cairo", "Nile St", 25);
            DeliveryAddress addr3 = new DeliveryAddress("Berlin", "Berlin Rd", 5);

            // a. Create one StandardShipment (3 KG, DeliveryFee 80 -> EstimatedCost = 80 + 15 = 95)
            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3m, 80m, addr1);

            // b. Create one ExpressShipment (2 KG, DeliveryFee 60, ExtraFee 30 -> EstimatedCost = 60 + 10 + 30 = 100)
            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2m, 60m, addr2, 30m);

            // c. Create one InternationalShipment (8 KG, DeliveryFee 120, CustomsFee 100 -> EstimatedCost = 120 + 40 + 100 = 260)
            InternationalShipment international = new InternationalShipment("SH003", "Television", 8m, 120m, addr3, 100m, "Germany");

            // d. Add all shipments to the DeliveryCenter
            DeliveryCenter center = new DeliveryCenter("Kafr El-Sheikh Hub");
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // e. Print all shipment details
            standard.PrintShipment();
            express.PrintShipment();
            international.PrintShipment();

            // f. Print the tracking status of every shipment
            Console.WriteLine("==========================================");
            Console.WriteLine("Tracking Status");
            Console.WriteLine("------------------------------------------");
            DeliveryReport.PrintShipment(standard);
            DeliveryReport.PrintShipment(express);
            DeliveryReport.PrintShipment(international);

            // g. Print the insurance cost of every shipment
            Console.WriteLine("==========================================");
            Console.WriteLine("Insurance");
            Console.WriteLine("------------------------------------------");
            Console.WriteLine($"Standard Shipment Insurance : {standard.CalculateInsurance():0.00} EGP");
            Console.WriteLine($"Express Shipment Insurance  : {express.CalculateInsurance():0.00} EGP");
            Console.WriteLine($"International Shipment Insurance : {international.CalculateInsurance():0.00} EGP");

            // h. Store the shipment objects in an ITrackable[] array and print their tracking statuses
            ITrackable[] trackables = new ITrackable[] { standard, express, international };
            Console.WriteLine("------------------------------------------");
            foreach (ITrackable t in trackables)
            {
                Console.WriteLine(t.GetTrackingStatus());
            }

            // i. Store the shipment objects in an IInsurable[] array and print their insurance values
            IInsurable[] insurables = new IInsurable[] { standard, express, international };
            Console.WriteLine("------------------------------------------");
            foreach (IInsurable ins in insurables)
            {
                Console.WriteLine($"Insurance Cost : {ins.CalculateInsurance():0.00} EGP");
            }

            Console.WriteLine("==========================================");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
            #endregion

        }
    }
}
