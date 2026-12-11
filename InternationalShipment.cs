namespace Assignment2
{
    internal class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customsFee;

        public string DestinationCountry
        {
            get
            {
                return this.destinationCountry;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    this.destinationCountry = value;

                }
            }
        }
        public decimal CustomsFee
        {
            get
            {
                return this.customsFee;
            }
            set
            {
                if (value >= 0)
                {
                    this.customsFee = value;

                }
            }

        }

        public override decimal EstimatedCost => this.DeliveryFee + (this.Weight * 5) + this.CustomsFee;

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            this.DestinationCountry = destinationCountry;
            this.CustomsFee = customsFee;

        }
    }
}
