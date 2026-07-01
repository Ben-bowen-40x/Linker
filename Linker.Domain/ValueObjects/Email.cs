using System.Text.RegularExpressions;
using CSharpFunctionalExtensions;

namespace Linker.Domain.ValueObjects;

public sealed partial class Email : ValueObject
{
    public string Value { get; }
    private Email(string value) => Value = value;

    public static Result<Email> Create(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return Result.Failure<Email>("Email is required.");
        input = input.Trim();
        return EmailRegex().IsMatch(input)
            ? new Email(input)
            : Result.Failure<Email>($"'{input}' is not a valid email.");
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value.ToLowerInvariant();
    }

    public override string ToString() => Value;
    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled)]
    private static partial Regex EmailRegex();
}
