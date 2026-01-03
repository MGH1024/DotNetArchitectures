using System;
using OnionArch.Domain;

namespace OnionArch.Infrastructure
{
    public class EfOrderRepository : IOrderRepository
    {
        private readonly AppDbContext _dbContext;

        public EfOrderRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(Order order)
        {
            _dbContext.Orders.Add(order);
            await _dbContext.SaveChangesAsync();
        }
    }

}
