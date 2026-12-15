using System;
using System.Collections.Generic;
using System.Text;

namespace OOPAssignment03
{
    public sealed class CompletedShipment: Shipment
    {
        public CompletedShipment(string code, string desc, decimal w, decimal fee,
                          DeliveryAddress destination) : base(code, desc, w, fee, destination) { 
        }
        
       

    }
}
