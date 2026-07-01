using CSharpFunctionalExtensions;
using Linker.Domain.Common;
using Linker.Domain.ValueObjects;

namespace Linker.Domain.Entity;

public class Contact : AuditableEntity
{
    public PersonName Name { get; set; } = null!;
    public VendorCode? VendorCode { get; set; }   // null until onboarded as a payee; unique when set

    private readonly List<EmailEntry> _emails = new();
    private readonly List<PhoneEntry> _phones = new();
    private readonly List<AddressEntry> _addresses = new();

    public IReadOnlyCollection<EmailEntry> Emails => _emails.AsReadOnly();
    public IReadOnlyCollection<PhoneEntry> Phones => _phones.AsReadOnly();
    public IReadOnlyCollection<AddressEntry> Addresses => _addresses.AsReadOnly();

    public ICollection<ProspectContact> ProspectContacts { get; set; } = new List<ProspectContact>();
    public ICollection<SpendEntry> SpendEntries { get; set; } = new List<SpendEntry>();
    public ICollection<Document> Documents { get; set; } = new List<Document>();

    // ----- Email -----
    public Result AddEmail(Email value, string label, bool makePrimary)
    {
        if (_emails.Any(e => e.Value == value))
            return Result.Failure("That email is already on this contact.");

        var primary = makePrimary || _emails.Count == 0;   // first is primary by default
        if (primary) DemoteEmailPrimaries();

        _emails.Add(new EmailEntry(value, label, primary));
        return Result.Success();
    }

    public Result SetPrimaryEmail(Email value)
    {
        var idx = _emails.FindIndex(e => e.Value == value);
        if (idx < 0) return Result.Failure("Email not found on this contact.");

        DemoteEmailPrimaries();
        _emails[idx] = _emails[idx] with { IsPrimary = true };
        return Result.Success();
    }

    private void DemoteEmailPrimaries()
    {
        for (var i = 0; i < _emails.Count; i++)
            if (_emails[i].IsPrimary)
                _emails[i] = _emails[i] with { IsPrimary = false };
    }

    // ----- Phone -----
    public Result AddPhone(PhoneNumber value, string label, bool makePrimary)
    {
        if (_phones.Any(p => p.Value == value))
            return Result.Failure("That phone is already on this contact.");

        var primary = makePrimary || _phones.Count == 0;
        if (primary) DemotePhonePrimaries();

        _phones.Add(new PhoneEntry(value, label, primary));
        return Result.Success();
    }

    public Result SetPrimaryPhone(PhoneNumber value)
    {
        var idx = _phones.FindIndex(p => p.Value == value);
        if (idx < 0) return Result.Failure("Phone not found on this contact.");

        DemotePhonePrimaries();
        _phones[idx] = _phones[idx] with { IsPrimary = true };
        return Result.Success();
    }

    private void DemotePhonePrimaries()
    {
        for (var i = 0; i < _phones.Count; i++)
            if (_phones[i].IsPrimary)
                _phones[i] = _phones[i] with { IsPrimary = false };
    }

    // ----- Address -----
    public Result AddAddress(Address value, string label, bool makePrimary)
    {
        if (_addresses.Any(a => a.Value == value))
            return Result.Failure("That address is already on this contact.");

        var primary = makePrimary || _addresses.Count == 0;
        if (primary) DemoteAddressPrimaries();

        _addresses.Add(new AddressEntry(value, label, primary));
        return Result.Success();
    }

    public Result SetPrimaryAddress(Address value)
    {
        var idx = _addresses.FindIndex(a => a.Value == value);
        if (idx < 0) return Result.Failure("Address not found on this contact.");

        DemoteAddressPrimaries();
        _addresses[idx] = _addresses[idx] with { IsPrimary = true };
        return Result.Success();
    }

    private void DemoteAddressPrimaries()
    {
        for (var i = 0; i < _addresses.Count; i++)
            if (_addresses[i].IsPrimary)
                _addresses[i] = _addresses[i] with { IsPrimary = false };
    }
}
