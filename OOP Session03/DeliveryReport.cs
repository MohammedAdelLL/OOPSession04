using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Session03
{
    internal class DeliveryReport
    {

        public void PrintShipment(ITrackable shipment) =>
            Console.WriteLine(shipment.GetTrackingStatus());

        public void PrintInsurance(IInsurable shipment)
        {
            string label = shipment switch
            {
                StandardShipment => "Standard Shipment",
                ExpressShipment => "Express Shipment",
                InternationalShipment => "International Shipment",
                _ => shipment.GetType().Name
            };

            Console.WriteLine($"{label} Insurance: {shipment.CalculateInsurance():F2} EGP");
        }
    }
}
