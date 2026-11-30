namespace Lab13_DesignPatterns.Facade
{
    // Facade Class (Structural pattern)
    // Hides the four subsystems behind one simple method.
    public class FoodOrderFacade
    {
        private readonly Restaurant restaurant = new Restaurant();
        private readonly Payment payment = new Payment();
        private readonly Delivery delivery = new Delivery();
        private readonly Notification notification = new Notification();

        public void PlaceOrder()
        {
            restaurant.ConfirmOrder();
            payment.ProcessPayment();
            notification.SendConfirmation();
            restaurant.PrepareFood();
            delivery.AssignRider();
            delivery.DeliverFood();
        }
    }
}
