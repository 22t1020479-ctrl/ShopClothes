using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopApi.Domain.Entities;
using ShopApi.Domain.Interfaces;

namespace ShopApi.WebApi.Controllers;

[Route("api/[controller]")]
[Authorize]
[ApiController]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryRepository _repository;

    public CategoriesController(ICategoryRepository repository)
    {
        _repository = repository;
    }
    /// <summary>
    /// Lấy danh sách tất cả loại hàng hóa
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Category>>> GetCategories()
    {
        var categories = await _repository.GetAllAsync();
        return Ok(categories);
    }
    /// <summary>
    /// Thêm mới một loại hàng hóa
    /// </summary>
    /// <param name="category">Thông tin loại hàng</param>
    /// <response code="201">Tạo mới thành công</response>
    /// <response code="401">Chưa đăng nhập hoặc không có quyền</response>
    [HttpPost]
    public async Task<ActionResult<Category>> CreateCategory(Category category)
    {
        await _repository.AddAsync(category);
        return CreatedAtAction(nameof(GetCategories), new { id = category.CategoryId }, category);
    }
}