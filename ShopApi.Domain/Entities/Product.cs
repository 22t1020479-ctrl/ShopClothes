using ShopApi.Domain.Entities;
using System.ComponentModel.DataAnnotations;

public class Product
{
    [Key] // Đánh dấu đây là khóa chính
    public Guid ProductId { get; set; }
    public string? ProductName { get; set; } = string.Empty;
    public string? ProductDescription { get; set; } = string.Empty;
    public string? Unit { get; set; } = string.Empty;
    public decimal? Price { get; set; }
    public string? Photo { get; set; } = string.Empty;
    public bool? IsSelling { get; set; }

    // Thêm dòng này để khớp với Database
    public int StockQuantity { get; set; }

    public int CategoryId { get; set; }
    public virtual Category? Category { get; set; }
}