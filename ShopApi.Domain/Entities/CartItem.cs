namespace ShopApi.Domain.Entities
{
    public class CartItem
    {
        public int Id { get; set; }
        public Guid ProductId { get; set; } // Liên kết tới sản phẩm
        public string UserId { get; set; } = string.Empty; // Liên kết tới người dùng
        public int Quantity { get; set; }

        // Navigation properties (Nếu bạn đã cấu hình Relationship)
        public Product? Product { get; set; }
    }
}