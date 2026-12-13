namespace Assignment2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("OOP 02 – Smart Delivery Management");

            //Console.WriteLine("\n Part 01 : Theoretical Questions");

            #region Q1 Overloading, Overriding, and Binding
            //Console.WriteLine("\nQ1 Overloading, Overriding, and Binding");


            // a) What is the difference between Method Overloading and Method Overriding?

            // Answer: 
            // - Method Overloading: is to create the same Method with the same name but the difference is
            // the number, types, arrangement of the parameters

            // - Method Overriding: is to inherit the method inside the child but with different behavior



            //b) What is the difference between Static Binding and Dynamic Binding?

            // Answer: 
            // - Static Binding: 
            // at compile time
            // Faster before running program
            // Reference Type decides
            // like : Method Overloading - Method Hiding (new)


            // - Dynamic Binding:
            // at run time
            // slightly slower with every call
            // Object Type decides
            // like : Method overriding (virtual/override)





            #endregion
            #region Q2 Sealed Classes and Methods
            //Console.WriteLine("\nQ2 Sealed Classes and Methods");


            // a) What is the purpose of the sealed keyword when applied to a class?

            // Answer: 
            // - When Sealed is applied to class it stops the chain of inheritence, no child can inherit it




            //b) What is the difference between a sealed class and a sealed method?

            // Answer: 
            // - Sealed Class: 
            //  prevents the inheritance for the class with all its members 

            // - Sealed Method: 
            //  it's for a specific method inside the class so you cannot override this method,
            //  but you still can inherit the class with its other members



            //c) Can a sealed method be overridden? Why?

            // Answer: 
            // sealed method cannot be overridden 
            // because the sealed keyword prevents overriding 





            #endregion


            Console.WriteLine("\n Part 02 : Practical Questions");

            Shipment sh1 = new Shipment("TRK123");
            Shipment sh2 = new Shipment();

            //sh2.TrackingCode = "TRk123";
            sh2.Description = "TRk123 Desc";
            sh2.Destination = new DeliveryAddress("cairo", "tahreer streer", 10);
            sh2.Weight = 67.5m;

            Console.Write("sh1: ");
            sh1.PrintShipment();

            Console.WriteLine("\nsh2: ");
            sh2.PrintShipment();

            sh2.UpdateDeliveryFee(47m);

            Console.WriteLine($"sh2-EstimatedCost: {sh2.EstimatedCost}");


            Shipment sh = new ExpressShipment(
                "SH802", "Mobile", 2, 60,
                new DeliveryAddress(), 30
            );

            Console.WriteLine($"\nsh.EstimatedCost : {sh.EstimatedCost}");


            #region 3. DeliveryCenter Class

            // 1. Create DeliveryCenter

            Console.Write("\nEnter Delivery Center Name: ");
            string centerName = Console.ReadLine();

            DeliveryCenter center = new DeliveryCenter(centerName);


            // 2. Create StandardShipment

            Console.WriteLine("\nEnter Standard Shipment Data");

            Console.Write("Tracking Code: ");
            string trackingCode1 = Console.ReadLine();

            Console.Write("Description: ");
            string description1 = Console.ReadLine();

            Console.Write("Weight: ");
            decimal weight1 = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal deliveryFee1 = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string city1 = Console.ReadLine();

            Console.Write("Street: ");
            string street1 = Console.ReadLine();

            Console.Write("Building Number: ");
            int buildingNumber1 = int.Parse(Console.ReadLine());

            DeliveryAddress address1 = new DeliveryAddress(
                city1, street1, buildingNumber1
            );

            StandardShipment shipment1 = new StandardShipment(
                trackingCode1,
                description1,
                weight1,
                deliveryFee1,
                address1
            );

            center.AddShipment(shipment1);


            // 3. Create ExpressShipment

            Console.WriteLine("\nEnter Express Shipment Data");

            Console.Write("Tracking Code: ");
            string trackingCode2 = Console.ReadLine();

            Console.Write("Description: ");
            string description2 = Console.ReadLine();

            Console.Write("Weight: ");
            decimal weight2 = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal deliveryFee2 = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string city2 = Console.ReadLine();

            Console.Write("Street: ");
            string street2 = Console.ReadLine();

            Console.Write("Building Number: ");
            int buildingNumber2 = int.Parse(Console.ReadLine());

            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress address2 = new DeliveryAddress(
                city2, street2, buildingNumber2
            );

            ExpressShipment shipment2 = new ExpressShipment(
                trackingCode2,
                description2,
                weight2,
                deliveryFee2,
                address2,
                extraFee
            );

            center.AddShipment(shipment2);


            // 4. Create InternationalShipment

            Console.WriteLine("\nEnter International Shipment Data");

            Console.Write("Tracking Code: ");
            string trackingCode3 = Console.ReadLine();

            Console.Write("Description: ");
            string description3 = Console.ReadLine();

            Console.Write("Weight: ");
            decimal weight3 = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal deliveryFee3 = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string city3 = Console.ReadLine();

            Console.Write("Street: ");
            string street3 = Console.ReadLine();

            Console.Write("Building Number: ");
            int buildingNumber3 = int.Parse(Console.ReadLine());

            Console.Write("Destination Country: ");
            string destinationCountry = Console.ReadLine();

            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress address3 = new DeliveryAddress(
                city3, street3, buildingNumber3
            );

            InternationalShipment shipment3 = new InternationalShipment(
                trackingCode3,
                description3,
                weight3,
                deliveryFee3,
                address3,
                destinationCountry,
                customsFee
            );

            center.AddShipment(shipment3);


            // 5. Print All Shipments

            Console.WriteLine("\nAll Shipments");

            center.PrintAllShipments();


            // 6. Search using String Indexer

            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine();

            Shipment result = center[searchCode];

            if (result != null)
            {
                Console.WriteLine("\nShipment Found:");
                result.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }


            // 7. Remove Shipment

            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine();

            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }


            // 8. Print Remaining Shipments

            Console.WriteLine("\nRemaining Shipments");

            center.PrintAllShipments();


            #endregion

        }
    }
}

