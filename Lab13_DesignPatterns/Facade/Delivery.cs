using System;

namespace Lab13_DesignPatterns.Facade
{
    // Subsystem 3
    public class Delivery
    {
        public void AssignRider()
        {
            Console.WriteLine("Rider assigned.");
        }

        public void DeliverFood()
        {
            Console.WriteLine("Food delivered to the customer.");
        }
    }
}
