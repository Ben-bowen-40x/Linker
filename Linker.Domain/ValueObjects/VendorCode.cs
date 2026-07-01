using CSharpFunctionalExtensions;

namespace Linker.Domain.ValueObjects;

public sealed class VendorCode : ValueObject
{
    public long Value { get; }
    private VendorCode(long value) => Value = value;

    public static Result<VendorCode> Create(long value)
        => value > 0
            ? new VendorCode(value)
            : Result.Failure<VendorCode>("Vendor code must be positive.");

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();
}
