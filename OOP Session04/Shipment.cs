using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session04
{
    internal abstract class Shipment
    {
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;
        private DeliveryAddress _destination;

        protected Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public string TrackingCode
        {
            get => _trackingCode;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("TrackingCode cannot be empty.", nameof(TrackingCode));
                _trackingCode = value.Trim();
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Description cannot be empty.", nameof(Description));
                _description = value.Trim();
            }
        }

        public decimal Weight
        {
            get => _weight;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(Weight), "Weight must be greater than zero.");
                _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get => _deliveryFee;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(DeliveryFee), "DeliveryFee cannot be negative.");
                _deliveryFee = value;
            }
        }

        public DeliveryAddress Destination
        {
            get => _destination;
            set => _destination = value ?? throw new ArgumentNullException(nameof(Destination));
        }

        
        public abstract decimal EstimatedCost { get; }
        public abstract void PrintShipment();
    }
}
