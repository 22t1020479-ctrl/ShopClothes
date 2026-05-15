using Microsoft.AspNetCore.Mvc;

namespace ShopApi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UploadController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;

        public UploadController(IWebHostEnvironment env)
        {
            _env = env;
        }
        /// <summary>
        /// Tải hình ảnh lên máy chủ
        /// </summary>
        /// <param name="file">File hình ảnh (jpg, png, webp...)</param>
        /// <returns>Đường dẫn URL của ảnh sau khi tải lên thành công</returns>
        [HttpPost("image")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Vui lòng chọn một file ảnh.");

            // 1. Tạo tên file duy nhất để không bị trùng (ví dụ: a3b2-tenfile.jpg)
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

            // 2. Xác định đường dẫn vật lý để lưu file vào thư mục wwwroot/uploads
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            var filePath = Path.Combine(uploadsFolder, fileName);

            // 3. Lưu file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // 4. Trả về đường dẫn tương đối để lưu vào cột 'Photo' trong DB
            var relativePath = $"/uploads/{fileName}";
            return Ok(new { dbPath = relativePath });
        }
    }
}