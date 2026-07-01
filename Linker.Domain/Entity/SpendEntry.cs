using Linker.Domain.Common;
using Linker.Domain.Enum;

namespace Linker.Domain.Entity;

public class SpendEntry : CreatedOnlyEntity        // append-only; Initial row = acquisition
{
    public Guid LinkId { get; set; }
    public Link Link { get; set; } = null!;
    public Guid ContactId { get; set; }            // who we transacted with that time
    public Contact Contact { get; set; } = null!;

    public SpendType Type { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public decimal Amount { get; set; }
    public DateOnly EffectiveDate { get; set; }
    public DateOnly CoveredUntil { get; set; }

    public Document? Invoice { get; set; }         // inverse; at most one, FK lives on Document
}
