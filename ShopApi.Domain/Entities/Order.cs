using System.ComponentModel.DataAnnotations;

namespace ShopApi.Domain.Entities
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty; // ID người mua

        public DateTime OrderDate { get; set; } = DateTime.Now; // Ngày đặt hàng

        [Required]
        public decimal TotalAmount { get; set; } // Tổng tiền hóa đơn

        public string Status { get; set; } = "Chờ xử lý"; // Trạng thái: Chờ xử lý, Đã giao, Hủy...

        // Quan hệ: Một đơn hàng có nhiều chi tiết món đồ
        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}