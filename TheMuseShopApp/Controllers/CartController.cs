using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopApi.Domain.Entities;
using ShopApi.Infrastructure.Persistence;
using System.Security.Claims;

namespace ShopApi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Yêu cầu người dùng phải đăng nhập (có Token) mới được thao tác với giỏ hàng
    public class CartController : ControllerBase
    {
        private readonly ShopDbContext _context;

        public CartController(ShopDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Thêm một sản phẩm vào giỏ hàng.
        /// Logic: Nếu sản phẩm đã tồn tại thì cộng dồn Quantity, nếu chưa có thì tạo bản ghi mới.
        /// </summary>
        [HttpPost("add-to-cart")]
        public async Task<IActionResult> AddToCart(Guid productId, int quantity = 1)
        {
            // Bước 1: Lấy mã UserId từ các Claim trong Token của người dùng đang đăng nhập
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized("Vui lòng đăng nhập để thực hiện chức năng này.");

            // Bước 2: Kiểm tra xem sản phẩm có thực sự tồn tại trong DB không
            var product = await _context.Products.FindAsync(productId);
            if (product == null) return NotFound("Sản phẩm không tồn tại.");

            // Bước 3: Tìm xem sản phẩm này đã có trong giỏ hàng của User này chưa
            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);

            if (cartItem == null)
            {
                // Nếu chưa có: Tạo một đối tượng CartItem mới
                cartItem = new CartItem
                {
                    ProductId = productId,
                    UserId = userId,
                    Quantity = quantity
                };
                _context.CartItems.Add(cartItem);
            }
            else
            {
                // Nếu đã có: Chỉ cần cập nhật thêm số lượng
                cartItem.Quantity += quantity;
            }

            // Bước 4: Lưu thay đổi xuống cơ sở dữ liệu
            await _context.SaveChangesAsync();
            return Ok("Đã thêm vào giỏ hàng thành công!");
        }

        /// <summary>
        /// Lấy danh sách toàn bộ mặt hàng trong giỏ hàng của người dùng hiện tại.
        /// Sử dụng Include để lấy kèm thông tin chi tiết sản phẩm (Tên, Giá, Ảnh...).
        /// </summary>
        [HttpGet("my-cart")]
        public async Task<IActionResult> GetMyCart()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var cartItems = await _context.CartItems
                .Where(c => c.UserId == userId)
                .Include(c => c.Product) // Liên kết sang bảng Product để lấy thông tin hiển thị
                .ToListAsync();

            return Ok(cartItems);
        }

        /// <summary>
        /// Xóa một món đồ cụ thể khỏi giỏ hàng dựa trên ID của CartItem.
        /// </summary>
        [HttpDelete("remove-item/{id}")]
        public async Task<IActionResult> RemoveFromCart(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Tìm sản phẩm trong giỏ, phải khớp cả ID và UserId để đảm bảo an toàn
            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (cartItem == null) return NotFound("Món hàng không tồn tại trong giỏ.");

            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();

            return Ok("Đã xóa sản phẩm khỏi giỏ hàng.");
        }
        /// <summary>
        /// Thay đổi số lượng món hàng thành một con số cụ thể.
        /// Có kiểm tra xem kho còn đủ hàng để bán không.
        /// </summary>
        [HttpPut("update-quantity")]
        public async Task<IActionResult> UpdateQuantity(Guid productId, int newQuantity)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // 1. Kiểm tra đầu vào cơ bản
            if (newQuantity <= 0)
                return BadRequest("Số lượng phải lớn hơn 0.");

            // 2. Tìm sản phẩm trong giỏ hàng và thông tin sản phẩm trong kho (dùng Include)
            var cartItem = await _context.CartItems
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId && c.ProductId == productId);

            if (cartItem == null)
                return NotFound("Món hàng không tồn tại trong giỏ.");

            // 3. LOGIC QUAN TRỌNG: Kiểm tra tồn kho
            // So sánh số lượng mới người dùng nhập với số lượng thực tế trong bảng Product
            if (cartItem.Product != null && newQuantity > cartItem.Product.StockQuantity)
            {
                return BadRequest($"Rất tiếc, kho chỉ còn {cartItem.Product.StockQuantity} sản phẩm.");
            }

            // 4. Cập nhật nếu mọi thứ hợp lệ
            cartItem.Quantity = newQuantity;

            await _context.SaveChangesAsync();
            return Ok("Đã cập nhật số lượng mới thành công.");
        }

        /// <summary>
        /// Làm trống toàn bộ giỏ hàng của người dùng.
        /// </summary>
        [HttpDelete("clear-cart")]
        public async Task<IActionResult> ClearCart()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var items = await _context.CartItems.Where(c => c.UserId == userId).ToListAsync();

            if (items.Any())
            {
                _context.CartItems.RemoveRange(items);
                await _context.SaveChangesAsync();
            }

            return Ok("Giỏ hàng của bạn đã được dọn sạch.");
        }

        /// <summary>
        /// Chức năng đặt mua hàng chính thức.
        /// Quy trình: Tạo đơn hàng -> Lưu chi tiết món đồ -> Cập nhật số lượng kho -> Xóa giỏ.
        /// </summary>
        [HttpPost("place-order")]
        public async Task<IActionResult> PlaceOrder()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // 1. Lấy toàn bộ món trong giỏ kèm thông tin sản phẩm
            var cartItems = await _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            if (cartItems.Count==0) return BadRequest("Giỏ hàng trống, không thể đặt hàng.");

            // 2. Tính tổng tiền và kiểm tra kho một lần cuối
            decimal total = 0;
            foreach (var item in cartItems)
            {
                if (item.Product == null || item.Quantity > item.Product.StockQuantity)
                    return BadRequest($"Sản phẩm {item.Product?.ProductName} không đủ hàng.");

                total += item.Quantity * (item.Product?.Price ?? 0);
            }

            // 3. Tạo mới Đơn hàng (Order)
            var newOrder = new Order
            {
                UserId = userId,
                OrderDate = DateTime.Now,
                TotalAmount = total,
                Status = "Chờ xử lý"
            };
            _context.Orders.Add(newOrder);
            await _context.SaveChangesAsync(); // Lưu để lấy được OrderId tự tăng

            // 4. Lưu vào Chi tiết đơn hàng và Trừ kho sản phẩm
            foreach (var item in cartItems)
            {
                var detail = new OrderDetail
                {
                    OrderId = newOrder.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    PriceAtPurchase = item.Product?.Price ?? 0 // Lưu giá lúc mua
                };
                _context.OrderDetails.Add(detail);

                // Trừ số lượng tồn kho thực tế
                item.Product.StockQuantity -= item.Quantity;
            }

            // 5. Cuối cùng: Xóa sạch giỏ hàng
            _context.CartItems.RemoveRange(cartItems);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Đặt hàng thành công!",
                OrderId = newOrder.Id,
                Total = total
            });
        }
    }
}