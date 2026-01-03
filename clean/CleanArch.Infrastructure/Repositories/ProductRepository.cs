using CleanArch.Domain.Entities;
using CleanArch.Domain.Repositories;
using CleanArch.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CleanArch.Infrastructure.Repositories
{
    internal class ProductRepository(ProductDbContext productDbContext) : IProductRepository
    {
        public async Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await productDbContext.Products.ToListAsync(cancellationToken);
        }

        public async Task<Product> AddProductAsync(Product product,CancellationToken cancellationToken)
        {
            await productDbContext.AddAsync(product,cancellationToken);
            await productDbContext.SaveChangesAsync(cancellationToken);
            return product;
        }
    }
}
