using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopApi.Domain.Entities;
using ShopApi.Infrastructure.Persistence;

namespace ShopApi.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
// Sử dụng Primary Constructor đúng chuẩn C# để tiêm DbContext, xóa bỏ lỗi cảnh báo hệ thống
public class CartController(ShopDbContext context) : ControllerBase
{
    private readonly ShopDbContext _context = context;

    /// <summary>
    /// Mục 7: Thêm một sản phẩm vào giỏ hàng (Sử dụng Guid ProductId)
    /// </summary>
    [HttpPost("add-to-cart")]
    public async Task<IActionResult> AddToCart(string userId, Guid productId, int quantity)
    {
        if (quantity <= 0) return BadRequest("Số lượng mua phải lớn hơn 0.");

        // Kiểm tra sản phẩm có tồn tại không
        var product = await _context.Products.FindAsync(productId);
        if (product == null) return NotFound("Sản phẩm không tồn tại.");

        // Tìm sản phẩm trong giỏ hàng của User theo cặp UserId và Guid ProductId
        var cartItem = await _context.CartItems
            .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);

        if (cartItem == null)
        {
            cartItem = new CartItem
            {
                UserId = userId,
                ProductId = productId,
                Quantity = quantity
            };
            _context.CartItems.Add(cartItem);
        }
        else
        {
            cartItem.Quantity += quantity;
        }

        await _context.SaveChangesAsync();
        return Ok("Đã thêm vào giỏ hàng thành công!");
    }

    /// <summary>
    /// Mục 7: Lấy danh sách giỏ hàng của người dùng
    /// </summary>
    [HttpGet("my-cart")]
    public async Task<IActionResult> GetMyCart(string userId)
    {
        var cartItems = await _context.CartItems
            .Include(c => c.Product)
            .Where(c => c.UserId == userId)
            .ToListAsync();

        return Ok(cartItems);
    }

    /// <summary>
    /// Mục 7: Cập nhật số lượng món hàng trong giỏ
    /// </summary>
    [HttpPut("update-quantity")]
    public async Task<IActionResult> UpdateQuantity(string userId, Guid productId, int quantity)
    {
        if (quantity <= 0) return BadRequest("Số lượng phải lớn hơn 0.");

        var cartItem = await _context.CartItems
            .Include(c => c.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);

        if (cartItem == null) return NotFound("Không tìm thấy sản phẩm trong giỏ hàng.");

        if (cartItem.Product != null && cartItem.Product.StockQuantity < quantity)
        {
            return BadRequest($"Kho không đủ hàng. Hiện tại sản phẩm này chỉ còn: {cartItem.Product.StockQuantity}");
        }

        cartItem.Quantity = quantity;
        await _context.SaveChangesAsync();
        return Ok("Cập nhật số lượng thành công!");
    }

    /// <summary>
    /// Mục 7: Xóa một món đồ khỏi giỏ hàng
    /// </summary>
    [HttpDelete("remove-item")]
    public async Task<IActionResult> RemoveItem(string userId, Guid productId)
    {
        var cartItem = await _context.CartItems
            .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);

        if (cartItem == null) return NotFound("Không tìm thấy sản phẩm trong giỏ hàng.");

        _context.CartItems.Remove(cartItem);
        await _context.SaveChangesAsync();
        return Ok("Đã xóa sản phẩm khỏi giỏ hàng.");
    }

    /// <summary>
    /// Mục 8: Đặt mua hàng chính thức (Xử lý Đơn hàng, trừ kho, xóa giỏ)
    /// </summary>
    [HttpPost("place-order")]
    public async Task<IActionResult> PlaceOrder(string userId, string address, string phone)
    {
        // Lấy giỏ hàng ra
        var cartItems = await _context.CartItems
            .Include(c => c.Product)
            .Where(c => c.UserId == userId)
            .ToListAsync();

        // Tối ưu: Thay vì dùng !cartItems.Any(), sử dụng .Count == 0 để tăng hiệu năng theo cảnh báo hệ thống
        if (cartItems.Count == 0) return BadRequest("Giỏ hàng rỗng, không thể đặt hàng.");

        decimal totalAmount = 0;

        // Kiểm tra kho và tính tiền
        foreach (var item in cartItems)
        {
            if (item.Product == null) continue;

            if (item.Product.StockQuantity < item.Quantity)
            {
                return BadRequest($"Sản phẩm '{item.Product.ProductName}' không đủ số lượng trong kho.");
            }

            // ĐÃ SỬA LỖI CS0266: Thêm toán tử ?? 0 để xử lý triệt để việc kiểu dữ liệu Price bị null
            totalAmount += (item.Product.Price ?? 0) * item.Quantity;
        }

        // Tạo hóa đơn mới (Order)
        var order = new Order
        {
            UserId = userId,
            OrderDate = DateTime.Now,
            TotalAmount = totalAmount,
            ShippingAddress = address,
            PhoneNumber = phone,
            Status = "Chờ xử lý"
        };
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        // Lưu chi tiết hóa đơn (OrderDetail) và Trừ kho
        foreach (var item in cartItems)
        {
            if (item.Product == null) continue;

            var detail = new OrderDetail
            {
                OrderId = order.OrderId,
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = item.Product.Price ?? 0
            };
            _context.OrderDetails.Add(detail);

            item.Product.StockQuantity -= item.Quantity;
        }

        // Làm trống giỏ hàng sau khi chốt đơn thành công
        _context.CartItems.RemoveRange(cartItems);
        await _context.SaveChangesAsync();

        return Ok(new { Message = "Đặt mua hàng thành công!", OrderId = order.OrderId, Total = totalAmount });
    }
}