using Application.Common;
using Application.DTOs.CategoryDto;
using Domain.Filters;

namespace Application.Interfaces;

public interface ICategoryService
{
    Task<Result<List<GetCategoryDto>>> GetAll(CategoryFilter filter);
    Task<Result<string>> CreateCategory(CreateCategoryDto request);
    Task<Result<string>> UpdateCategory(UpdateCategoryDto request);
    Task<Result<string>> DeleteCategory(Guid id);
}