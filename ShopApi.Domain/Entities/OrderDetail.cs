using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShopApi.Domain.Entities;

public class OrderDetail
{
    [Key]
    public int OrderDetailId { get; set; }

    // Khóa ngoại liên kết tới bảng Order
    [Required]
    public int OrderId { get; set; }

    // Khóa ngoại liên kết tới bảng Product
    [Required]
    public Guid ProductId { get; set; }
    [Required]
    public int Quantity { get; set; }

    [Required]
    public decimal UnitPrice { get; set; }

    // Quan hệ liên kết ngược (Navigation Properties) giúp EF Core hiểu cấu trúc bảng
    [ForeignKey("OrderId")]
    public Order? Order { get; set; }

    [ForeignKey("ProductId")]
    public Product? Product { get; set; }
}