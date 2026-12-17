using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session04
{
    internal class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            if (shipment == null) throw new ArgumentNullException(nameof(shipment));
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public void PrintInsurance(IInsurable shipment)
        {
            if (shipment == null) throw new ArgumentNullException(nameof(shipment));
            Console.WriteLine($"{shipment.CalculateInsurance():0.00} EGP");
        }
    }
}
