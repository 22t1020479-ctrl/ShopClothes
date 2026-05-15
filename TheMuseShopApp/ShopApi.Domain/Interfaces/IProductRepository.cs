using Microsoft.AspNetCore.Identity;
namespace ShopApi.Domain.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task AddAsync(Product product);
        Task<Product?> GetByIdAsync(int id);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
        Task<(IEnumerable<Product>, int)> GetPagedAsync(string? search, int pageNumber, int pageSize);
    }
}