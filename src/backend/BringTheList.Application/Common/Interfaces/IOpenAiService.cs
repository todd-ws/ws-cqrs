namespace BringTheList.Application.Common.Interfaces;

public interface IOpenAiService
{
    Task<string> GenerateBlogDraftAsync(string topic, List<string> keywords, string? outline, CancellationToken cancellationToken = default);
    Task<List<string>> SuggestKeywordsAsync(string topic, CancellationToken cancellationToken = default);
    Task<SeoScoreResult> AnalyzeSeoAsync(string title, string content, string? metaDescription, List<string> keywords, CancellationToken cancellationToken = default);
}

public record SeoScoreResult(
    int OverallScore,
    int TitleScore,
    int MetaDescriptionScore,
    int KeywordDensityScore,
    int HeadingStructureScore,
    int ReadabilityScore,
    List<string> Suggestions
);
