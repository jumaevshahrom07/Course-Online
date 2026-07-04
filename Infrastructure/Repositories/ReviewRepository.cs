using System.Linq.Expressions;
using Application.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Repositories;

public class ReviewRepository(AppDbContext context, ILogger<ReviewRepository> logger) : IReviewRepository
{
    public Task<IQueryable<Review>> GetAll()
    {
        var query = context.Reviews
            .Include(r => r.Course)
            .Include(r => r.Student)
            .AsQueryable();
        return Task.FromResult(query);
    }

    public async Task<Review?> GetReview(Expression<Func<Review, bool>> filter)
    {
        return await context.Reviews
            .Include(r => r.Course)
            .Include(r => r.Student)
            .FirstOrDefaultAsync(filter);
    }

    public async Task<int> CreateReview(Review review)
    {
        try
        {
            await context.Reviews.AddAsync(review);
            return await context.SaveChangesAsync();
        }

        catch (Exception e)
        {
            logger.LogError(e.Message);
            return 0;
        }
    }

    public async Task<int> UpdateReview(Review review)
    {
        try
        {
            context.Reviews.Update(review);
            return await context.SaveChangesAsync();
        }

        catch (Exception e)
        {
            logger.LogError(e.Message);
            return 0;
        }
    }

    public async Task<int> DeleteReview(Review review)
    {
        try
        {
            context.Reviews.Remove(review);
            return await context.SaveChangesAsync();
        }
        
        catch (Exception e)
        {
            logger.LogError(e.Message);
            return 0;
        }
    }
}