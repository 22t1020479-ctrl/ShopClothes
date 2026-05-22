using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopApi.Domain.Entities;

namespace ShopApi.WebApi.Controllers; // Đã bao bọc namespace tránh lỗi Duplicate toàn cục

[Route("api/[controller]")]
[ApiController]
// Sử dụng Primary Constructor để tiêm cả UserManager và DbContext trực tiếp, code cực gọn sạch
public class AuthController(UserManager<ApplicationUser> userManager) : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager = userManager;

    /// <summary>
    /// Đăng ký tài khoản người dùng mới
    /// </summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterModel model)
    {
        if (string.IsNullOrEmpty(model.Email) || string.IsNullOrEmpty(model.Password))
        {
            return BadRequest("Vui lòng nhập đầy đủ Email và Mật khẩu.");
        }

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FullName = model.FullName,
            Address = model.Address,
            Province = model.Province,
            PhoneNumber = model.Phone
        };

        // Identity tự động lưu và mã hóa mật khẩu vào SQL Server
        var result = await _userManager.CreateAsync(user, model.Password);

        if (result.Succeeded)
        {
            return Ok("Đăng ký tài khoản thành công!");
        }
        return BadRequest(result.Errors);
    }

    /// <summary>
    /// Chức năng đăng nhập
    /// </summary>
    [HttpPost("login-direct")]
    public async Task<IActionResult> LoginDirect([FromBody] LoginModel model)
    {
        if (string.IsNullOrEmpty(model.Email) || string.IsNullOrEmpty(model.Password))
        {
            return BadRequest("Vui lòng nhập đầy đủ Email và Mật khẩu.");
        }

        // 1. Tìm tài khoản trong Database SQL
        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            return BadRequest("Tài khoản Email không tồn tại.");
        }

        // 2. Kiểm tra mật khẩu
        var isPasswordValid = await _userManager.CheckPasswordAsync(user, model.Password);
        if (!isPasswordValid)
        {
            return BadRequest("Mật khẩu không chính xác.");
        }

        // 3. ĐĂNG NHẬP THÀNH CÔNG: Trả thẳng thông tin người dùng ra, KHÔNG trả về Token nữa
        return Ok(new
        {
            Message = "Đăng nhập thành công!",
            UserId = user.Id,
            Email = user.Email,
            FullName = user.FullName
        });
    }
}

// --- ĐỊNH NGHĨA CÁC MODEL NHẬN DỮ LIỆU ---

public class RegisterModel
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Province { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
}

public class LoginModel
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}