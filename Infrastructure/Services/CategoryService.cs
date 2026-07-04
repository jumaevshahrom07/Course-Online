using Application.Common;
using Application.DTOs.CategoryDto;
using Application.Interfaces;
using Domain.Entities;
using Domain.Filters;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class CategoryService(
    ICategoryRepository categoryRepository,
    IMemoryCacheService memoryCacheService,
    IRedisCacheService redisCacheService) : ICategoryService
{
    public async Task<Result<List<GetCategoryDto>>> GetAll(CategoryFilter filter)
    {
        const string cacheKey = "categories";

        var categoriesInCache = await redisCacheService.GetData<List<GetCategoryDto>>(cacheKey);

        if (categoriesInCache == null)
        {
            var categories = await categoryRepository.GetAll();
            categoriesInCache = categories.Select(c => new GetCategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description
            }).ToList();

            await redisCacheService.SetData(cacheKey, categoriesInCache, 10);
        }

        if (!string.IsNullOrEmpty(filter.Name))
        {
            categoriesInCache = categoriesInCache
                .Where(c => c.Name.ToLower().Trim()
                .Contains(filter.Name.ToLower().Trim()))
                .ToList();
        }

        return Result<List<GetCategoryDto>>.Ok(categoriesInCache);
    }

    public async Task<Result<string>> CreateCategory(CreateCategoryDto request)
    {
        var category = new Category
        {
            Name = request.Name,
            Description = request.Description
        };

        var result = await categoryRepository.CreateCategory(category);
        if (result != 1)
        {
            return Result<string>.Fail("Failed", ErrorType.Internal);
        }

        await memoryCacheService.DeleteData("categories");
        await redisCacheService.RemoveData("categories");
        return Result<string>.Ok("Success");
    }

    public async Task<Result<string>> UpdateCategory(UpdateCategoryDto request)
    {
        var category = await categoryRepository.GetCategory(c => c.Id == request.Id);
        if (category == null)
        {
            return Result<string>.Fail("Category not found", ErrorType.NotFound);
        }

        category.Name = request.Name;
        category.Description = request.Description;

        var result = await categoryRepository.UpdateCategory(category);
        if (result != 1)
        {
            return Result<string>.Fail("Failed", ErrorType.Internal);
        }

        await memoryCacheService.DeleteData("categories");
        await redisCacheService.RemoveData("categories");
        return Result<string>.Ok("Success");
    }

    public async Task<Result<string>> DeleteCategory(Guid id)
    {
        var category = await categoryRepository.GetCategory(c => c.Id == id);
        if (category == null)
        {
            return Result<string>.Fail("Category not found", ErrorType.NotFound);
        }

        var result = await categoryRepository.DeleteCategory(category);
        if (result != 1)
        {
            return Result<string>.Fail("Failed", ErrorType.Internal);
        }

        await memoryCacheService.DeleteData("categories");
        await redisCacheService.RemoveData("categories");
        return Result<string>.Ok("Success");
    }
}