using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssignment03
{
    public  class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string code, string desc, decimal w, decimal fee,
                                      DeliveryAddress destination, string country, decimal customsFee)
                                     : base(code, desc, w, fee, destination, country, customsFee)

        {
        }
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Priority Shipment");
            base.GenerateCustomsReport();
        }

    }
}
