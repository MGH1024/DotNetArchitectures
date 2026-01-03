namespace OnionArch.Domain
{
    public interface IOrderRepository
    {
        Task AddAsync(Order order);
    }
}
