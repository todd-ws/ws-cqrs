using BringTheList.SharedKernel;

namespace BringTheList.Domain.ValueObjects;

public class GeoLocation : ValueObject
{
    private GeoLocation() { }

    public double Latitude { get; private set; }
    public double Longitude { get; private set; }
    public string? Label { get; private set; }

    public static GeoLocation Create(double latitude, double longitude, string? label = null)
    {
        if (latitude is < -90 or > 90) throw new ArgumentOutOfRangeException(nameof(latitude));
        if (longitude is < -180 or > 180) throw new ArgumentOutOfRangeException(nameof(longitude));
        return new GeoLocation { Latitude = latitude, Longitude = longitude, Label = label };
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Latitude;
        yield return Longitude;
    }
}
