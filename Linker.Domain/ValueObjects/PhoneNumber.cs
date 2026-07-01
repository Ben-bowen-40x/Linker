using CSharpFunctionalExtensions;

namespace Linker.Domain.ValueObjects;

public sealed class PhoneNumber : ValueObject
{
    public string Value { get; }            // normalized: digits, optional leading +
    private PhoneNumber(string value) => Value = value;

    public static Result<PhoneNumber> Create(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return Result.Failure<PhoneNumber>("Phone is required.");

        var trimmed = input.Trim();
        var hasPlus = trimmed.StartsWith('+');
        var digits = new string([.. trimmed.Where(char.IsDigit)]);

        if (digits.Length is < 7 or > 15)
            return Result.Failure<PhoneNumber>($"'{input}' is not a valid phone number.");

        return new PhoneNumber((hasPlus ? "+" : string.Empty) + digits);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}
