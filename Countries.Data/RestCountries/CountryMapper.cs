using Countries.Domain.Entities;

namespace Countries.Data.RestCountries;

public static class CountryMapper
{
    public static Country ToDomain(this RestCountryObjectDto dto) =>
        new(dto.Codes?.Alpha2 ?? string.Empty, dto.Names?.Common ?? string.Empty, dto.Flag?.UrlPng ?? string.Empty);
}
