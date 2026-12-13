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

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            base.PrintShipment();
            //Console.WriteLine($"TrackingCode: {this.TrackingCode}");
            //Console.WriteLine($"Description: {this.Description}");
            //Console.WriteLine($"Weight: {this.Weight}");
            //Console.WriteLine($"Delivery Fee: {this.DeliveryFee}");
            Console.WriteLine($"Delivery Fee: {this.ExtraFee}");
        }


    }
}
