using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session04
{
    internal class DeliveryCenter
    {
        private readonly List<Shipment> _shipments = new List<Shipment>();

        public void AddShipment(Shipment shipment)
        {
            if (shipment == null) throw new ArgumentNullException(nameof(shipment));
            _shipments.Add(shipment);
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==================================================");
            foreach (var shipment in _shipments)
            {
                shipment.PrintShipment();
            }
        }

        public void PrintTrackingStatuses()
        {
            Console.WriteLine("Tracking Status");
            foreach (var shipment in _shipments)
            {
                if (shipment is ITrackable trackable)
                {
                    Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
        }
        public void PrintAllInsurances()
        {
            Console.WriteLine("Insurance");
            foreach (var shipment in _shipments)
            {
                if (shipment is IInsurable insurable)
                {
                    string label = shipment switch
                    {
                        StandardShipment => "Standard Shipment Insurance",
                        ExpressShipment => "Express Shipment Insurance",
                        InternationalShipment => "International Shipment Insurance",
                        _ => $"{shipment.GetType().Name} Insurance"
                    };
                    Console.WriteLine($"{label}: {insurable.CalculateInsurance():0.00} EGP");
                }
            }
        }
    }
}
