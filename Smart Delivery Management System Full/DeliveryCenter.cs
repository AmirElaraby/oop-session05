using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Delivery_Management_System_Full
{
    public class DeliveryCenter
    {
        private readonly Shipment[] _shipments = new Shipment[20];

        public string CenterName { get; set; }
        public Driver? Driver { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        public Shipment? this[int index]
        {
            get => (index >= 0 && index < _shipments.Length) ? _shipments[index] : null;
            set
            {
                if (index >= 0 && index < _shipments.Length)
                    _shipments[index] = value!;
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                foreach (var shipment in _shipments)
                {
                    if (shipment != null &&
                        shipment.TrackingCode.Equals(trackingCode, StringComparison.OrdinalIgnoreCase))
                        return shipment;
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null) return false;

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null &&
                    _shipments[i].TrackingCode.Equals(trackingCode, StringComparison.OrdinalIgnoreCase))
                {
                    _shipments[i] = null!;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("========================================");

            foreach (var shipment in _shipments)
            {
                shipment?.PrintShipment();
            }
        }

        public void PrintTrackingStatuses()
        {
            Console.WriteLine("Tracking Status");
            foreach (var shipment in _shipments)
            {
                if (shipment is ITrackable trackable)
                    Console.WriteLine(trackable.GetTrackingStatus());
            }
        }
    }
}
