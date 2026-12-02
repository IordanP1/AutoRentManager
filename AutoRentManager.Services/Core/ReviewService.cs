using AutoRentManager.Data.Data;
using AutoRentManager.Services.Interfaces;

namespace AutoRentManager.Services.Core
{
    public class ReviewService : IReviewService
    {
        private readonly ApplicationDbContext dbContext;
        public ReviewService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public (double AverageRating, int ReviewCount) GetRatingSummary(int carId)
        {
            var reviews = dbContext.Reviews
                 .Where(r => r.CarId == carId);

            int reviewCount = reviews.Count();
            if (reviewCount==0)
            {
                return (0, 0);
            }
            double avarageRating = reviews.Average(r => r.Rating);
            return (avarageRating, reviewCount);
        }
    }
}
