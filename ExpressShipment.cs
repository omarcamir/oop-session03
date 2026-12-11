namespace Assignment2
{
    internal class ExpressShipment : Shipment
    {
        private decimal extraFee;
        public decimal ExtraFee
        {
            get { return this.extraFee; }
            set
            {
                if (value >= 0)
                {
                    this.extraFee = value;

                }
            }
        }
        public override decimal EstimatedCost => this.DeliveryFee + (this.Weight * 5) + this.ExtraFee;


        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            this.ExtraFee = extraFee;


        }


    }
}
