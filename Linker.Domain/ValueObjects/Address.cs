using CSharpFunctionalExtensions;

namespace Linker.Domain.ValueObjects;

public sealed class Address : ValueObject
{
    public string Street { get; }
    public string City { get; }
    public string Region { get; }       // state / province
    public string PostalCode { get; }
    public string Country { get; }

    private Address(string street, string city, string region, string postal, string country)
        => (Street, City, Region, PostalCode, Country) = (street, city, region, postal, country);

    public static Result<Address> Create(
        string? street, string? city, string? region, string? postalCode, string? country)
    {
        if (string.IsNullOrWhiteSpace(street)) return Result.Failure<Address>("Street is required.");
        if (string.IsNullOrWhiteSpace(city)) return Result.Failure<Address>("City is required.");
        if (string.IsNullOrWhiteSpace(country)) return Result.Failure<Address>("Country is required.");

        return new Address(
            street.Trim(), city.Trim(),
            (region ?? string.Empty).Trim(),
            (postalCode ?? string.Empty).Trim(),
            country.Trim());
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Street; yield return City; yield return Region;
        yield return PostalCode; yield return Country;
    }
}
