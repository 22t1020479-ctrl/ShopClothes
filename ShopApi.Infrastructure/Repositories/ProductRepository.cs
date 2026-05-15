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

        public async Task<Product?> GetByIdAsync(Guid id)
        {
            // Thêm .AsNoTracking() để EF không giữ thực thể này trong bộ nhớ theo dõi
            return await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductId == id);
        }

        public async Task AddAsync(Product product)
        {
            if (product.ProductId == Guid.Empty)
            {
                product.ProductId = Guid.NewGuid();
            }
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<(IEnumerable<Product>, int)> GetPagedAsync(
    string? search,
    int? categoryId,
    decimal? minPrice,
    decimal? maxPrice,
    int pageNumber,
    int pageSize)
        {
            var query = _context.Products.AsNoTracking().AsQueryable();

            // 1. Tìm kiếm theo tên hàng (Search)
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p => p.ProductName.Contains(search));
            }

            // 2. Lọc theo loại hàng (Category) - Đáp ứng mục 4
            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            // 3. Lọc theo khoảng giá (Price Range) - Đáp ứng mục 4
            if (minPrice.HasValue)
            {
                query = query.Where(p => p.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= maxPrice.Value);
            }

            // 4. Đếm tổng số bản ghi sau khi lọc
            int totalCount = await query.CountAsync();

            // 5. Phân trang
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}