namespace Linker.Domain.ValueObjects;

public sealed record PhoneEntry(PhoneNumber Value, string Label, bool IsPrimary);
public sealed record EmailEntry(Email Value, string Label, bool IsPrimary);
public sealed record AddressEntry(Address Value, string Label, bool IsPrimary);
