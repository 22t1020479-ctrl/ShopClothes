using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ShopApi.Domain.Entities;
using System.Security.Claims;

[Route("api/[controller]")]
[ApiController]
[Authorize] // Bắt buộc phải đăng nhập mới dùng được
public class AccountController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager; // ApplicationUser là class User của bạn

    public AccountController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    // 1. Lấy thông tin cá nhân
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        // Lấy Id của người dùng từ các Claims trong Token
        // Lưu ý: Identity tự động lưu Id vào ClaimTypes.NameIdentifier
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized("Không tìm thấy thông tin định danh trong Token. Vui lòng Login lại!");
        }

        // Tìm user bằng Id
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
        {
            return NotFound($"Tìm kiếm thất bại. Id trong Token ({userId}) không khớp với Id trong DB.");
        }

        return Ok(new
        {
            user.Email,
            user.FullName,
            user.Address,
            user.Province,
            user.PhoneNumber
        });
    }

    // 2. Cập nhật thông tin cá nhân
    // Trong AccountController
    [HttpPut("update-profile")]
    public async Task<IActionResult> UpdateProfile(UserUpdateDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null) return NotFound();

        user.FullName = dto.FullName;
        user.Address = dto.Address;
        user.Province = dto.Province;
        user.PhoneNumber = dto.PhoneNumber; 
        var result = await _userManager.UpdateAsync(user);
        return result.Succeeded ? Ok("Cập nhật thành công") : BadRequest(result.Errors);
    }

    // 3. Đổi mật khẩu
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = await _userManager.FindByIdAsync(userId);

        // Identity sẽ tự kiểm tra mật khẩu cũ có khớp không rồi mới đổi
        var result = await _userManager.ChangePasswordAsync(user, dto.OldPassword, dto.NewPassword);

        return result.Succeeded ? Ok("Đổi mật khẩu thành công") : BadRequest(result.Errors);
    }
}