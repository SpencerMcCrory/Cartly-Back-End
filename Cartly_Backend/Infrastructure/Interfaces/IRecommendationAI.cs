namespace Cartly_Backend.Infrastructure.Interfaces
{
    public interface IRecommendationAI
    {
        Task<object> GetRecommendationAsync(string userInput);
    }
}
