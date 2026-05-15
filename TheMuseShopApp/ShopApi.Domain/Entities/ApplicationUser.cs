using Microsoft.AspNetCore.Identity;

namespace ShopApi.Domain.Entities
{
    public class ApplicationUser : IdentityUser
    {
        // IdentityUser đã có sẵn: Id, Email, UserName, PasswordHash, PhoneNumber
        // Chúng ta chỉ thêm các trường còn thiếu:
        public string FullName { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? Province { get; set; }
        public int IsLocked { get; set; } = 0; // Giống trong ảnh của bạn
    }
}