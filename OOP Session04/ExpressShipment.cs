using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session04
{
    internal class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        public decimal ExtraFee { get; set; }

        public ExpressShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            decimal extraFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (extraFee < 0)
                throw new ArgumentOutOfRangeException(nameof(extraFee), "ExtraFee cannot be negative.");
            ExtraFee = extraFee;
        }

        // مثال حسابي يخرج 100 EGP عند DeliveryFee = 50 و Weight = 4 و ExtraFee = 30
        public override decimal EstimatedCost => DeliveryFee + (Weight * 5m) + ExtraFee;

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Extra Fee    : {ExtraFee:0.##} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
            Console.WriteLine("--------------------------------------------------");
        }

        public string GetTrackingStatus() => $"Shipment {TrackingCode} is Out for Delivery.";

        public decimal CalculateInsurance() => EstimatedCost * 0.08m;
    }
}
