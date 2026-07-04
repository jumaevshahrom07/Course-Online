using Application.DTOs.CategoryDto;
using Application.Interfaces;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoryController(ICategoryService categoryService) : BaseController
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll([FromQuery] CategoryFilter filter)
    {
        var result = await categoryService.GetAll(filter);
        return Ok(result.Data);
    }

    [HttpPost]
    [Authorize(Policy = "ManageCategories")]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryDto request)
    {
        var result = await categoryService.CreateCategory(request);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }

    [HttpPut]
    [Authorize(Policy = "ManageCategories")]
    public async Task<IActionResult> UpdateCategory([FromBody] UpdateCategoryDto request)
    {
        var result = await categoryService.UpdateCategory(request);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "ManageCategories")]
    public async Task<IActionResult> DeleteCategory(Guid id)
    {
        var result = await categoryService.DeleteCategory(id);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }
        return Ok(result.Data);
    }
}