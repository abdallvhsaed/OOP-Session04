using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session04
{
    internal class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        public string DestinationCountry { get; set; }

        public InternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            string destinationCountry,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (string.IsNullOrWhiteSpace(destinationCountry))
                throw new ArgumentException("DestinationCountry is required.", nameof(destinationCountry));
            DestinationCountry = destinationCountry.Trim();
        }

        // مثال حسابي يخرج 260 EGP عند DeliveryFee = 100 و Weight = 8
        public override decimal EstimatedCost => DeliveryFee + (Weight * 20m);

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine($"Tracking Code      : {TrackingCode}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Estimated Cost     : {EstimatedCost:0.##} EGP");
            Console.WriteLine("--------------------------------------------------");
        }

        public string GetTrackingStatus() => $"Shipment {TrackingCode} has been Delivered.";

        public decimal CalculateInsurance() => EstimatedCost * 0.12m;
    }
}
