using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Delivery_Management_System_Full
{
    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public override decimal EstimatedCost => DeliveryFee + (Weight * 5m);

        public StandardShipment(string trackingCode) : base(trackingCode) { }

        public StandardShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination) { }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine("----------------------------------------");
        }

        public string GetTrackingStatus() => $"Shipment {TrackingCode} is Ready.";

        public decimal CalculateInsurance() => EstimatedCost * 0.05m;
    }
}
