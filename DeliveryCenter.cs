using System;

namespace o_o_p01
{
    public class DeliveryCenter
    {
        private Shipment[] _shipments = new Shipment[20];

        public string CenterName { get; set; }
        public Driver Driver { get; set; }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < _shipments.Length)
                {
                    return _shipments[index];
                }

                return null;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                foreach (Shipment shipment in _shipments)
                {
                    if (shipment != null &&
                        shipment.TrackingCode == trackingCode)
                    {
                        return shipment;
                    }
                }

                return null;
            }
        }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
            {
                return false;
            }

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
                    _shipments[i].TrackingCode == trackingCode)
                {
                    _shipments[i] = null;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine($"\nDelivery Center: {CenterName}");

            if (Driver != null)
            {
                Console.WriteLine($"Driver: {Driver.FullName}");
            }

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null)
                {
                    Console.WriteLine($"\n--- Shipment {i + 1} ---");
                    _shipments[i].PrintShipment();
                }
            }
        }
    }
}
