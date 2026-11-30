using System;

namespace Lab13_DesignPatterns.Facade
{
    // Subsystem 4
    public class Notification
    {
        public void SendConfirmation()
        {
            Console.WriteLine("Order confirmation sent to the customer.");
        }
    }
}
