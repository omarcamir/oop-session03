using oop_session03;

namespace Assignment2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("OOP 03 – Smart Delivery Management");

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


            StandardShipment standard = new StandardShipment(
                "SH001", "Laptop", 3, 80, new DeliveryAddress()
            );

            ExpressShipment express = new ExpressShipment(
                "SH002", "Mobile Phone", 2, 60, new DeliveryAddress(), 30
            );

            InternationalShipment international = new InternationalShipment(
                "SH003", "Television", 8, 120, new DeliveryAddress(), "Germany", 100
            );


            DeliveryCenter center = new DeliveryCenter("Main Center");


            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);



            Shipment[] shipments =
            {
                standard,
                express,
                international
            };

            foreach (Shipment shipment in shipments)
            {
                Console.WriteLine("\n=====================");
                shipment.PrintShipment();
            }


            Console.WriteLine("\n=========");

            standard.WeightUpdate(5);

            standard.PrintShipment();

            Console.WriteLine("\n=========");

            standard.WeightUpdate(5, 0.5m);
            standard.PrintShipment();

            Console.WriteLine("\n=========");

            PriorityInternationalShipment priority =
            new PriorityInternationalShipment(
                "SH004",
                "Camera",
                4,
                100,
                new DeliveryAddress(),
                "France",
                50
            );

            priority.GenerateCustomsReport();


        }
    }
}

