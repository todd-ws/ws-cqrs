using System.Text.RegularExpressions;
using BringTheList.SharedKernel;

namespace BringTheList.Domain.ValueObjects;

public partial class TagColor : ValueObject
{
    private TagColor(string hexCode) => HexCode = hexCode;

    public string HexCode { get; private set; }

    public static TagColor Create(string hexCode)
    {
        if (!HexColorRegex().IsMatch(hexCode))
            throw new ArgumentException("Invalid hex color code", nameof(hexCode));
        return new TagColor(hexCode.ToUpperInvariant());
    }

    public static TagColor Default => new("#3B82F6");

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return HexCode;
    }

    [GeneratedRegex(@"^#[0-9A-Fa-f]{6}$")]
    private static partial Regex HexColorRegex();
}
