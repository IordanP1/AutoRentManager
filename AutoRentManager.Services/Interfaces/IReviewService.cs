namespace AutoRentManager.Services.Interfaces
{
    public interface IReviewService
    {
        (double AverageRating, int ReviewCount) GetRatingSummary(int carId);

    }
}
