using OOPAssignment03;

namespace OOPAssignment03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Theoretical Questions
            /* Q1 a) What is the difference between Method Overloading and Method Overriding?
             * 	Overloading is Same method name, different parameters, but Overriding Same method name and signature,
             * 	but different implementation.
             * 	b) What is the difference between Static Binding and Dynamic Binding?
             * 	Static binding: the method call is resolved at compile time it based on the variables type but 
                Dynamic Binding is the late binding the method call is resolved at runtime and based on the object type.
             * Q2 a) What is the purpose of the sealed keyword when applied to a class?
             * It prevents inheritance.
             * b) Sealed class vs sealed method
             * sealed class cannot be inherted but the sealed method its class can be inherted but the method can not be overiden
             * c) Can a sealed method be overridden? Why?
             * no , the The purpose of sealed on a method make this method as final any attempt to override it causes a compileerror.
             */

            #endregion


            #region Practical
            //a
            Driver driver = new Driver(1, "Mahmoud Mohamed", "01066447213");
            //b
            DeliveryCenter center = new DeliveryCenter("Cairo Center");
            //c
            center.Driver = driver;
            DeliveryAddress address = new DeliveryAddress("Cairo", "Shoubra street", 11);
            //d
            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, address);
            //e
            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, address, 30);
            //f
            InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120, address, "Germany", 100);
            //g
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);
            //h
            center.PrintAllShipments();
            //i
            Console.WriteLine("Printing Using DeliveryHelper...");
            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine("Standard Shipment Printed Successfully.");
            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine("Express Shipment Printed Successfully.");
            DeliveryHelper.PrintShipmentDetails(international);
            Console.WriteLine("International Shipment Printed Successfully.");
            Console.WriteLine("=========================================");
            //j
            Console.WriteLine("Updating Weight...");
            Console.WriteLine("Original Weight : " + standard.Weight + " KG");
            standard.UpdateWeight(5);
            Console.WriteLine("Updated Weight : " + standard.Weight + " KG");
            standard.UpdateWeight(5, 0.5m);
            Console.WriteLine("Updated Weight After Packing : " + standard.Weight + " KG");
            Console.WriteLine("=========================================");
            Console.WriteLine("Printing Using Shipment[]...");

            //k
            Shipment[] all = { standard, express, international };
            foreach (Shipment s in all)
            {
                s.PrintShipment();
                Console.WriteLine();
            }

            // l 
            // class ArchivedShipment : CompletedShipment { } ---> error because cannot inherts from sealed class 'CompletedShipment'
            // class VIPShipment : PriorityInternationalShipment
            // {
            //     public override void GenerateCustomsReport() { }  ---> error because cannot override a sealed method 
            // }


          

            #endregion
        }
    }
}
 
