using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssignment03
{
    public class DeliveryCenter
    {
        public string CenterName { get; set; }

        public Driver Driver { get; set; }
        private Shipment[] shipments;

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            shipments = new Shipment[20];
        }
        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= shipments.Length) return default;
                else return shipments[index];

            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }
                return default;
            }
        }
        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)    
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }
        public bool RemoveShipment(string code)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == code)
                {
                    shipments[i] = null;
                    return true;
                }
            }
            return false;
        }
        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center : " + CenterName);
            Console.WriteLine("==========================================");

            if (Driver != null)
                Console.WriteLine("Driver : " + Driver.FullName);
            Console.WriteLine();

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    shipments[i].PrintShipment();
                    Console.WriteLine();
                    Console.WriteLine("------------------------------------------");
                    Console.WriteLine();
                }
            }
        }
    }
}
