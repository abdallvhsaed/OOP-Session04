using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session04
{
    internal class DeliveryAddress
    {
        public string Country { get; set; }
        public string City { get; set; }
        public string Street { get; set; }

        public DeliveryAddress(string country, string city, string street)
        {
            if (string.IsNullOrWhiteSpace(country))
                throw new ArgumentException("Country is required.", nameof(country));

            Country = country.Trim();
            City = city?.Trim() ?? string.Empty;
            Street = street?.Trim() ?? string.Empty;
        }

        public override string ToString() => $"{Street}, {City}, {Country}".Trim(' ', ',');
    }

}
