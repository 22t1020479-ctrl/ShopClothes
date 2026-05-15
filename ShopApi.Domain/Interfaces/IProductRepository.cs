using Microsoft.AspNetCore.Identity;
namespace ShopApi.Domain.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task AddAsync(Product product);
        Task<Product?> GetByIdAsync(Guid id);
        Task UpdateAsync(Product product);
        Task DeleteAsync(Guid id);
        Task<(IEnumerable<Product>, int)> GetPagedAsync(
            string? search,
            int? categoryId,
            decimal? minPrice,
            decimal? maxPrice,
            int pageNumber,
            int pageSize);
    }
}