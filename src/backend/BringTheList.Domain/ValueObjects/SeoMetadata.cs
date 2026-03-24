using BringTheList.SharedKernel;

namespace BringTheList.Domain.ValueObjects;

public class SeoMetadata : ValueObject
{
    private SeoMetadata() { }

    public string? MetaTitle { get; private set; }
    public string? MetaDescription { get; private set; }
    public string? Keywords { get; private set; }
    public string? CanonicalUrl { get; private set; }

    public static SeoMetadata Create(string? metaTitle = null, string? metaDescription = null, string? keywords = null, string? canonicalUrl = null)
    {
        return new SeoMetadata
        {
            MetaTitle = metaTitle,
            MetaDescription = metaDescription,
            Keywords = keywords,
            CanonicalUrl = canonicalUrl
        };
    }

    public static SeoMetadata Empty => new();

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return MetaTitle;
        yield return MetaDescription;
        yield return Keywords;
        yield return CanonicalUrl;
    }
}
