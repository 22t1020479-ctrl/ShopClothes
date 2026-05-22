using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ShopApi.Domain.Entities;
using System.Security.Claims;

namespace ShopApi.WebApi.Controllers
{
    [Route("api/Accounts")] // Cố định đường dẫn là api/Accounts (có s) cho khớp Front-end
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        // ==========================================
        // 1. CHỨC NĂNG ĐĂNG KÝ (Không cần đăng nhập)
        // ==========================================
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (dto == null) return BadRequest("Dữ liệu không hợp lệ.");

            // Kiểm tra xem Username hoặc Email đã tồn tại chưa
            var userExists = await _userManager.FindByNameAsync(dto.Username);
            if (userExists != null) return BadRequest(new { message = "Tên tài khoản này đã tồn tại!" });

            var emailExists = await _userManager.FindByEmailAsync(dto.Email);
            if (emailExists != null) return BadRequest(new { message = "Email này đã được sử dụng!" });

            // Tạo đối tượng User mới
            var user = new ApplicationUser
            {
                UserName = dto.Username,
                Email = dto.Email,
                FullName = dto.Username // Tạm thời lấy trùng tên đăng nhập
            };

            // Tiến hành tạo tài khoản và mã hóa mật khẩu
            var result = await _userManager.CreateAsync(user, dto.Password);

            if (result.Succeeded)
            {
                return Ok(new { message = "Đăng ký tài khoản thành công!" });
            }

            // Nếu lỗi (ví dụ mật khẩu không đủ độ phức tạp), trả về lỗi của Identity
            var firstError = result.Errors.FirstOrDefault()?.Description ?? "Đăng ký thất bại.";
            return BadRequest(new { message = firstError });
        }

        // ==========================================
        // 2. CHỨC NĂNG ĐĂNG NHẬP (Không cần đăng nhập)
        // ==========================================
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (dto == null) return BadRequest("Dữ liệu không hợp lệ.");

            // Tìm user theo Username
            var user = await _userManager.FindByNameAsync(dto.Username);
            if (user == null)
            {
                return BadRequest(new { message = "Tên đăng nhập hoặc mật khẩu không chính xác!" });
            }

            // Kiểm tra mật khẩu
            var isPasswordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!isPasswordValid)
            {
                return BadRequest(new { message = "Tên đăng nhập hoặc mật khẩu không chính xác!" });
            }

            // ĐĂNG NHẬP THÀNH CÔNG -> Trả thông tin về cho Front-end lưu vào localStorage
            // Lưu ý: Nếu bạn có dùng JWT Token, hãy tạo token ở đây rồi gán vào biến token
            return Ok(new
            {
                message = "Đăng nhập thành công!",
                username = user.UserName,
                token = "fake-jwt-token-cho-den-khi-ban-viet-ham-tao-token"
            });
        }

        // ==========================================
        // 3. LẤY THÔNG TIN CÁ NHÂN (Bắt buộc Token)
        // ==========================================
        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId)) return Unauthorized("Vui lòng đăng nhập lại!");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound("Không tìm thấy người dùng.");

            return Ok(new
            {
                user.Email,
                user.FullName,
                user.Address,
                user.Province,
                user.PhoneNumber
            });
        }

        // ==========================================
        // 4. CẬP NHẬT THÔNG TIN CÁ NHÂN (Bắt buộc Token)
        // ==========================================
        [Authorize]
        [HttpPut("update-profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UserUpdateDto dto)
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

        // ==========================================
        // 5. ĐỔI MẬT KHẨU (Bắt buộc Token)
        // ==========================================
        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            var result = await _userManager.ChangePasswordAsync(user, dto.OldPassword, dto.NewPassword);
            return result.Succeeded ? Ok("Đổi mật khẩu thành công") : BadRequest(result.Errors);
        }
    }

    // --- Các class DTO bổ sung để nhận dữ liệu từ Front-end gửi lên ---
    public class RegisterDto
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class LoginDto
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class UserUpdateDto
    {
        public string FullName { get; set; }
        public string Address { get; set; }
        public string Province { get; set; }
        public string PhoneNumber { get; set; }
    }

    public class ChangePasswordDto
    {
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
    }
}