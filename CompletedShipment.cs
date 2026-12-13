using Assignment2;

namespace oop_session03
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment()
        {
        }

        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
    }
}
