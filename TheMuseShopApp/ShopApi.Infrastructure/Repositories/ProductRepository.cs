using Microsoft.EntityFrameworkCore;
using ShopApi.Domain.Entities;
using ShopApi.Domain.Interfaces;
using ShopApi.Infrastructure.Persistence;

namespace ShopApi.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ShopDbContext _context;

        public ProductRepository(ShopDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            // Include để lấy luôn thông tin Category nếu cần
            return await _context.Products.Include(p => p.Category).ToListAsync();
        }

        // BẮT ĐẦU THÊM CÁC HÀM CÒN THIẾU DƯỚI ĐÂY:

        public async Task<Product?> GetByIdAsync(int id)
        {
            // Thêm .AsNoTracking() để EF không giữ thực thể này trong bộ nhớ theo dõi
            return await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductId == id);
        }

        public async Task AddAsync(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<(IEnumerable<Product>, int)> GetPagedAsync(string? search, int pageNumber, int pageSize)
        {
            var query = _context.Products.AsNoTracking().AsQueryable();

            // 1. Tìm kiếm (Search)
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p => p.ProductName.Contains(search));
            }

            // 2. Đếm tổng số để báo cho Frontend
            int totalCount = await query.CountAsync();

            // 3. Phân trang (Pagination)
            var items = await query
                .Skip((pageNumber - 1) * pageSize) // Bỏ qua các trang trước
                .Take(pageSize)                   // Lấy đúng số lượng của trang hiện tại
                .ToListAsync();

            return (items, totalCount);
        }
    }
}