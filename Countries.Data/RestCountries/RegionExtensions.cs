using Countries.Domain.Entities;

namespace Countries.Data.RestCountries;

public static class RegionExtensions
{
    public static string ToSubregionQuery(this Region region) => region switch
    {
        Region.NorthAmerica => "North America",
        Region.SouthAmerica => "South America",
        _ => throw new ArgumentOutOfRangeException(nameof(region), region, "Unmapped region.")
    };
}
