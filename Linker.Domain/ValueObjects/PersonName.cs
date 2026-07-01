using CSharpFunctionalExtensions;

namespace Linker.Domain.ValueObjects;

public sealed class PersonName : ValueObject
{
    public string First { get; }
    public string Last { get; }
    public string Full => $"{First} {Last}";

    private PersonName(string first, string last) => (First, Last) = (first, last);

    public static Result<PersonName> Create(string? first, string? last)
    {
        if (string.IsNullOrWhiteSpace(first))
            return Result.Failure<PersonName>("First name is required.");
        if (string.IsNullOrWhiteSpace(last))
            return Result.Failure<PersonName>("Last name is required.");
        return new PersonName(first.Trim(), last.Trim());
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return First;
        yield return Last;
    }

    public override string ToString() => Full;
}
