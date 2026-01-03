using CleanArch.Application.Dtos;
using CleanArch.Domain.Entities;

namespace CleanArch.Application.Contarcts
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllProductAsync(CancellationToken cancellationToken);
        Task AddProductAsync(ProductDto productDto, CancellationToken cancellationToken);
    }
}
