namespace BringTheList.Domain.Services;

public interface IProductivityScoreCalculator
{
    Task<int> CalculateKarmaAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<int> GetCompletionStreakAsync(Guid userId, CancellationToken cancellationToken = default);
}
