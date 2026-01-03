using OnionArch.Domain;

namespace OnionArch.Application
{
    public class OrderService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task CreateOrderAsync(decimal price)
        {
            var order = new Order(price);
            await _orderRepository.AddAsync(order);
        }
    }

}
