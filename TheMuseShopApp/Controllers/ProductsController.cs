using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopApi.Domain.Entities;
using ShopApi.Domain.Interfaces;

[Route("api/[controller]")]
[Authorize]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _repo;

    public ProductsController(IProductRepository repo)
    {
        _repo = repo;
    }

    /// <summary>
    /// Lấy danh sách sản phẩm có phân trang và tìm kiếm
    /// </summary>
    /// <param name="search">Từ khóa tìm kiếm theo tên</param>
    /// <param name="pageNumber">Số trang (mặc định 1)</param>
    /// <param name="pageSize">Số lượng sản phẩm mỗi trang (mặc định 10)</param>
    [HttpGet]
    public async Task<IActionResult> GetAll(
    string? search,
    int? categoryId,
    decimal? minPrice,
    decimal? maxPrice,
    int pageNumber = 1,
    int pageSize = 10)
    {
        // Sửa _repository thành _repo để khớp với khai báo ở dòng 12
        var (items, totalCount) = await _repo.GetPagedAsync(
            search, categoryId, minPrice, maxPrice, pageNumber, pageSize);

        return Ok(new
        {
            TotalItems = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize,
            Data = items
        });
    }
    /// <summary>
    /// Xem thông tin chi tiết của một mặt hàng
    /// </summary>
    /// <param name="id">Mã ID của sản phẩm (GUID)</param>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var product = await _repo.GetByIdAsync(id);

        if (product == null)
        {
            return NotFound("Không tìm thấy sản phẩm này.");
        }

        return Ok(product);
    }
    /// <summary>
    /// Thêm mới một sản phẩm vào cửa hàng
    /// </summary>
    /// <remarks>
    /// Yêu cầu đăng nhập. Lưu ý: MaHang và TenHang không được để trống.
    /// </remarks>
    /// <param name="product">Thông tin sản phẩm</param>
    /// <response code="200">Thêm mới thành công</response>
    /// <response code="400">Dữ liệu không hợp lệ</response>
    [HttpPost]
    public async Task<IActionResult> Create(Product product)
    {
        if (string.IsNullOrEmpty(product.ProductName))
        {
            return BadRequest("Tên sản phẩm (ProductName) không được để trống.");
        }

        await _repo.AddAsync(product);
        return Ok(product);
    }

    /// <summary>
    /// Cập nhật thông tin sản phẩm theo mã ID
    /// </summary>
    /// <param name="id">Mã ID sản phẩm</param>
    /// <param name="product">Dữ liệu sản phẩm mới</param>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, Product product)
    {
        if (id != product.ProductId) return BadRequest("ID không khớp!");

        var existingProduct = await _repo.GetByIdAsync(id);
        if (existingProduct == null) return NotFound("Không tìm thấy sản phẩm!");

        await _repo.UpdateAsync(product);
        return NoContent();
    }

    /// <summary>
    /// Xóa sản phẩm khỏi hệ thống
    /// </summary>
    /// <param name="id">Mã ID sản phẩm cần xóa</param>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var existingProduct = await _repo.GetByIdAsync(id);
        if (existingProduct == null) return NotFound("Không tìm thấy sản phẩm!");

        await _repo.DeleteAsync(id);
        return Ok(new { message = "Xóa thành công!" });
    }
}