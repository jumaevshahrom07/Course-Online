using System.Linq.Expressions;
using Domain.Entities;

namespace Application.Repositories;

public interface IReviewRepository
{
    Task<IQueryable<Review>> GetAll();
    Task<Review?> GetReview(Expression<Func<Review, bool>> filter);
    Task<int> CreateReview(Review review);
    Task<int> UpdateReview(Review review);
    Task<int> DeleteReview(Review review);
}