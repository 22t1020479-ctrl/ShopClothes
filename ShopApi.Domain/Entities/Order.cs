using System.ComponentModel.DataAnnotations;
using ShopApi.Domain.Entities;

namespace ShopApi.Domain.Entities;

public class Order
{
    [Key]
    public int OrderId { get; set; }

    // Liên kết với tài khoản người dùng (Kiểu string của IdentityUser)
    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    public DateTime OrderDate { get; set; } = DateTime.Now;

    [Required]
    public decimal TotalAmount { get; set; }

    [Required]
    [StringLength(500)]
    public string ShippingAddress { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;

    // Trạng thái đơn hàng (Ví dụ: Chờ xử lý, Đang giao, Đã hoàn thành, Đã hủy)
    [Required]
    [StringLength(50)]
    public string Status { get; set; } = "Chờ xử lý";

    // Quan hệ một - nhiều: Một đơn hàng sẽ có nhiều món đồ chi tiết bên trong
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}