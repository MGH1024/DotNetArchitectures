namespace OnionArch.Domain
{
    public class Order
    {
        public Guid Id { get; private set; }
        public decimal TotalPrice { get; private set; }

        public Order(decimal totalPrice)
        {
            Id = Guid.NewGuid();
            TotalPrice = totalPrice;
        }
    }
}
