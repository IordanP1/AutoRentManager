using AutoRentManager.Data.Data;
using AutoRentManager.Data.Models;
using AutoRentManager.Services.Core;
using Microsoft.EntityFrameworkCore;

namespace AutoRentManager.Tests.Services
{
    public class ReviewServiceTests
    {
        [Fact]
        public void GetRatingSummary_ShouldReturnAverageAndCountWhenReviewsExist()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase1")
                .Options;

            using var context = new ApplicationDbContext(options);

            context.Reviews.AddRange(
               new Review { CarId = 1, CustomerName = "Ivan", Rating = 5, Comment = "Excellent" },
               new Review { CarId = 1, CustomerName = "Peter", Rating = 4, Comment = "Very good" },
               new Review { CarId = 1, CustomerName = "Georgi", Rating = 3, Comment = "Good" }
           );
            context.SaveChanges();

            var service = new ReviewService(context);
            var result = service.GetRatingSummary(1);

            Assert.Equal(4, result.AverageRating);  
            Assert.Equal(3, result.ReviewCount);


        }
        [Fact]
        public void GetRatingSummary_ShouldReturnZeroWhenNoReviewsExist()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase2")
                .Options;
            using var context = new ApplicationDbContext(options);
            var service = new ReviewService(context);
            var result = service.GetRatingSummary(1);

            Assert.Equal(0, result.AverageRating);
            Assert.Equal(0, result.ReviewCount);
        }
    }
}
