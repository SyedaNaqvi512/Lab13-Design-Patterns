using System;

namespace Lab13_DesignPatterns.Facade
{
    // Subsystem 1
    public class Restaurant
    {
        public void ConfirmOrder()
        {
            Console.WriteLine("Restaurant confirmed the order.");
        }

        public void PrepareFood()
        {
            Console.WriteLine("Food is being prepared.");
        }
    }
}
