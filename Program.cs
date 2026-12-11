namespace Assignment2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("OOP 02 – Smart Delivery Management");

            //Console.WriteLine("\n Part 01 : Theoretical Questions");

            #region Question 1
            //Console.WriteLine("\n Question 2");

            //a) The difference between Class & Struct

            // Class: 
            //- is Refrence Type 
            //- stored in heap
            //- we use it for huge apps
            //- it supports inheritence
            //- it copies the ref (if I changed the value in one variable it changes in the other variable which copies it)
            //- the default parameterless constructor disappears if I created a constructor with parameters

            // Struct: 
            //- is value Type 
            //- stored in stack
            //- we use it for small apps
            //- it doesn't support inheritence
            //- it copies the value (if I changed the value in one variable it doesn't change in the other variable which copies it)
            //- the default parameterless constructor doesn't disappear if I created a constructor with parameters && in new versions I can create a parameterless constructor

            //=====================================================================================================

            //b) Why are classes more suitable than structs for large applications?

            // Because it supports inheritence so we don't duplicate the same code several times so it makes the code messy in large apps
            // so with class the code is more maintainable and easier to be organized


            #endregion


            #region Question 2
            //Console.WriteLine("\n Question 2");

            //public class Shipment
            //{
            //    public string TrackingCode { get; set; }
            //}


            //public class ExpressShipment : Shipment
            //{
            //    public decimal ExtraFee { get; set; }

            //}

            //a) Which class is the parent class?
            //Answer: Shipment


            //b) Which class is the child class?
            //Answer: ExpressShipment



            //c) What members are inherited by ExpressShipment?
            //Answer: ExpressShipment (child) inherites TrackingCode from Shipment (parent)



            //d) Why is inheritance better than duplicating the same code in multiple classes?
            //Answer: it's easier for maintain and organize, if you want to edit you do it only one time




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

