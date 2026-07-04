using System.Linq.Expressions;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface ICategoryRepository
{
    Task<IQueryable<Category>> GetAll();
    Task<Category?> GetCategory(Expression<Func<Category, bool>>? filter = null);
    Task<int> CreateCategory(Category request);
    Task<int> UpdateCategory(Category request);
    Task<int> DeleteCategory(Category request);
}