namespace OOP_Session03
{
    public sealed class CompletedShipment : Shipment
    {
        public DateTime CompletedAt { get; }

        public override decimal EstimatedCost => DeliveryFee + ((decimal)Weight * 5m);

        public CompletedShipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            DateTime? completedAt = null)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            CompletedAt = completedAt ?? DateTime.Now;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Completed Shipment (Sealed Class)");
            Console.WriteLine();
            PrintBaseFields();
            Console.WriteLine($"Completed At  : {CompletedAt:yyyy-MM-dd HH:mm}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        
    }
}
