using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopApi.Domain.Entities;
using ShopApi.Infrastructure.Persistence;

namespace ShopApi.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrdersController(ShopDbContext context) : ControllerBase
{
    private readonly ShopDbContext _context = context;

    /// <summary>
    /// Tính năng 10: Xem lịch sử mua hàng của cá nhân (Không dùng Token)
    /// </summary>
    /// <param name="userId">ID người dùng cần tra cứu</param>
    [HttpGet("history")]
    public async Task<IActionResult> GetOrderHistory(string userId)
    {
        // Tìm toàn bộ danh sách đơn hàng mà User này đã từng đặt, sắp xếp đơn mới nhất lên đầu
        var orders = await _context.Orders
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

        return Ok(orders);
    }

    /// <summary>
    /// Tính năng 9: Theo dõi trạng thái xử lý và xem Chi Tiết của một Đơn hàng cụ thể
    /// </summary>
    /// <param name="orderId">Mã đơn hàng cần kiểm tra</param>
    [HttpGet("track/{orderId}")]
    public async Task<IActionResult> TrackOrderStatus(int orderId)
    {
        // Lấy thông tin đơn hàng kèm chi tiết danh sách các món đồ bên trong hóa đơn đó
        var order = await _context.Orders
            .Include(o => o.OrderDetails)
            .ThenInclude(od => od.Product)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);

        if (order == null) return NotFound("Không tìm thấy đơn hàng yêu cầu.");

        // Trả về thông tin đầy đủ bao gồm: Ngày đặt, Tổng tiền, Địa chỉ và Trạng thái (Pending/Approved/Shipping/Completed)
        return Ok(new
        {
            order.OrderId,
            order.OrderDate,
            order.TotalAmount,
            order.ShippingAddress,
            order.PhoneNumber,
            order.Status, // Xem trạng thái xử lý đơn hàng đang ở giai đoạn nào
            Details = order.OrderDetails.Select(od => new
            {
                od.Product.ProductName,
                od.Quantity,
                od.UnitPrice,
                SubTotal = od.Quantity * od.UnitPrice
            })
        });
    }
}