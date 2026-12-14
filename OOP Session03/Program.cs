namespace OOP_Session03
{
    internal class Program
    {
        public static void ProcessPayment(PaymentMethod method, decimal amount)
        {
            if (method == null)
            {
                Console.WriteLine("Invalid payment method.");
                return;
            }

            bool success = method.Charge(amount);
            Console.WriteLine($"{method.GetType().Name} | Charge {amount}: {(success ? "Success" : "Failed")} | Remaining Balance: {method.Balance}");
        }

        static void Main(string[] args)
        {

            #region Part 01 — Theoretical Questions

            /*
             Q1: Abstraction

            a) What is Abstraction in Object-Oriented Programming?
            Hiding complex implementation details and exposing only the essential features (focusing on "what" an object does rather than "how").
            
            b) Why is abstraction considered one of the four pillars of OOP?
            Because it reduces system complexity, enforces a consistent structure, and allows changing internal logic without breaking external code.
            
            Q2: Abstract Classes vs. Interfaces
            
            a) What is the difference between an Abstract Class and an Interface?
            An abstract class can contain fields, constructors, and implemented methods ("is-a" relationship), whereas an interface only defines a contract of member signatures without fields or constructors ("can-do" capability).
            
            b) When would you choose an Interface instead of an Abstract Class?
            When unrelated classes need to share a common behavior, or when a class already inherits from another base class.
            
            c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            - Multiple abstract classes: No (C# supports single class inheritance only).
            - Multiple interfaces: Yes.
             */

            #endregion

            #region Part 02 — Practical

            // a, b, c. Create one shipment of each type
            StandardShipment standard = new StandardShipment(
                "SH001", "Laptop", 3, 80m, "Cairo", "Nasr City", 15);

            ExpressShipment express = new ExpressShipment(
                "SH002", "Mobile Phone", 2, 60m, "Giza", "Dokki", 22, 30m);

            InternationalShipment international = new InternationalShipment(
                "SH003", "Television", 8, 120m, "Alexandria", "Smouha", 5, "Germany", 100m);

            // d. Create DeliveryCenter and add all shipments
            DeliveryCenter center = new DeliveryCenter("Delivery Center");
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // e. Print all shipment details
            center.PrintAllShipments();

            // f. Print the tracking status of every shipment
            center.PrintTrackingStatuses();

            // g. Print the insurance cost of every shipment using DeliveryReport
            DeliveryReport report = new DeliveryReport();
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Insurance");
            Console.WriteLine();
            report.PrintInsurance(standard);
            report.PrintInsurance(express);
            report.PrintInsurance(international);

            // h. Store the shipment objects in an ITrackable[] array and print their tracking statuses
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("ITrackable[] Polymorphism:");
            ITrackable[] trackableItems = { standard, express, international };
            foreach (ITrackable item in trackableItems)
            {
                report.PrintShipment(item);
            }

            // i. Store the shipment objects in an IInsurable[] array and print their insurance values
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("IInsurable[] Polymorphism:");
            IInsurable[] insurableItems = { standard, express, international };
            foreach (IInsurable item in insurableItems)
            {
                report.PrintInsurance(item);
            }

            Console.WriteLine();
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

            #endregion
        }
    }
}
