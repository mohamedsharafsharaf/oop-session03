using System;
using System.Diagnostics.Metrics;
using System.Numerics;
using System.Reflection.Metadata;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace o_o_p01
{
    internal class Program
    {
        static void Main(string[] args)

        {
            // ASSIGNMENT 03
            //Q1
            // a :
            //Method Overloading defines multiple methods with the same name in the same class
            //(or through inheritance) that have different parameter lists (different number, types, or order of parameters).
            //It is resolved at compile time (static binding), does not require inheritance, and does not use virtual or override.
            
            // Method Overriding allows a derived class to provide a new implementation of a method already defined as virtual, abstract,
            // or override in a base class. It must have the same method name, parameter list, and compatible return type, and is typically resolved at runtime(dynamic binding)
            // based on the actual object type.


            // b : 
            //  Static Binding(also known as early binding) resolves which method or member is invoked at compile time based on the declared(reference) type of the variable
            //  or expression. In C#, this applies to method overloads, non-virtual methods, static methods, and private members.

            //Dynamic Binding(also known as late binding) resolves which method implementation is invoked at runtime based on the actual object type stored in memory.
            //In C#, polymorphic calls through virtual and override methods 
            ///////////////////////////////////////////////////////////////////////////////////////////////////////
            // Q2
            //A:
            //Applying the sealed keyword to a class in C# prevents other classes from inheriting from it.


            //B :
            //A sealed class prevents any other class from inheriting from it, whereas a sealed method (specifically a sealed override method)
            //stops further overriding of a virtual/overridden method in any subclasses that inherit from the current derived class.


            //C :
            //No, a sealed method cannot be overridden in any derived class.
            //Closes the Override Chain: In C#, the sealed modifier is used with override (sealed override) to seal an already-overridden virtual method
            //so that subclasses further down the inheritance hierarchy cannot override it again.











            Driver driver = new Driver(1, "Ahmed Mohamed", "01000000000");

            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine();

            DeliveryCenter center = new DeliveryCenter(centerName);

            center.Driver = driver;

            Console.WriteLine("\n--- Standard Shipment ---");

            Console.Write("Tracking Code: ");
            string standardCode = Console.ReadLine();

            Console.Write("Description: ");
            string standardDescription = Console.ReadLine();

            Console.Write("Weight: ");
            decimal standardWeight = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal standardFee = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string standardCity = Console.ReadLine();

            Console.Write("Street: ");
            string standardStreet = Console.ReadLine();

            Console.Write("Building Number: ");
            int standardBuilding = int.Parse(Console.ReadLine());

            DeliveryAddress standardAddress =
                new DeliveryAddress(standardCity, standardStreet, standardBuilding);

            StandardShipment standard = new StandardShipment(
                standardCode, standardDescription, standardWeight, standardFee, standardAddress);

            Console.WriteLine("\n--- Express Shipment ---");

            Console.Write("Tracking Code: ");
            string expressCode = Console.ReadLine();

            Console.Write("Description: ");
            string expressDescription = Console.ReadLine();

            Console.Write("Weight: ");
            decimal expressWeight = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal expressFee = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string expressCity = Console.ReadLine();

            Console.Write("Street: ");
            string expressStreet = Console.ReadLine();

            Console.Write("Building Number: ");
            int expressBuilding = int.Parse(Console.ReadLine());

            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress expressAddress =
                new DeliveryAddress(expressCity, expressStreet, expressBuilding);

            ExpressShipment express = new ExpressShipment(
                expressCode, expressDescription, expressWeight, expressFee, expressAddress, extraFee);

            Console.WriteLine("\n--- International Shipment ---");

            Console.Write("Tracking Code: ");
            string internationalCode = Console.ReadLine();

            Console.Write("Description: ");
            string internationalDescription = Console.ReadLine();

            Console.Write("Weight: ");
            decimal internationalWeight = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal internationalFee = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string internationalCity = Console.ReadLine();

            Console.Write("Street: ");
            string internationalStreet = Console.ReadLine();

            Console.Write("Building Number: ");
            int internationalBuilding = int.Parse(Console.ReadLine());

            Console.Write("Destination Country: ");
            string country = Console.ReadLine();

            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress internationalAddress =
                new DeliveryAddress(internationalCity, internationalStreet, internationalBuilding);

            InternationalShipment international = new InternationalShipment(
                internationalCode, internationalDescription, internationalWeight,
                internationalFee, internationalAddress, country, customsFee);

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            Console.WriteLine("\nShipments added successfully.");

            center.PrintAllShipments();

            Console.WriteLine("\nPrinting Using DeliveryHelper...");
            DeliveryHelper.PrintShipmentDetails(standard);
            DeliveryHelper.PrintShipmentDetails(express);
            DeliveryHelper.PrintShipmentDetails(international);

            Console.WriteLine("\nUpdating Weight...");
            Console.WriteLine($"Original Weight: {standard.Weight} KG");
            standard.UpdateWeight(5m);
            Console.WriteLine($"Updated Weight: {standard.Weight} KG");
            standard.UpdateWeight(5m, 0.5m);
            Console.WriteLine($"Updated Weight After Packing: {standard.Weight} KG");

            Shipment[] mixedShipments = { standard, express, international };
            Console.WriteLine("\nPrinting Using Shipment[]...");
            foreach (Shipment s in mixedShipments)
            {
                s.PrintShipment();
            }

            CompletedShipment completed = new CompletedShipment(
                "SH999", "Completed Order", 1.2m, 50m,
                new DeliveryAddress("Cairo", "Tahrir", 10));

            PriorityInternationalShipment priority = new PriorityInternationalShipment(
                "SH777", "Priority Package", 4.0m, 150m,
                new DeliveryAddress("Giza", "Haram", 22), "Germany", 120m);

            priority.GenerateCustomsReport();

            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine();

            Shipment foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment Found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("\nShipment Not Found.");
            }

            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine();

            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment removed successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.WriteLine("\n--- Remaining Shipments ---");
            center.PrintAllShipments();

            Console.ReadKey();
        }
    }
}
