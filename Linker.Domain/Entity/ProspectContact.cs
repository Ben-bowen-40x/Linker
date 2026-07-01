using Linker.Domain.Common;

namespace Linker.Domain.Entity;

public class ProspectContact : AuditableEntity   // M:N join, room to grow outreach metadata
{
    public Guid ProspectId { get; set; }
    public Prospect Prospect { get; set; } = null!;
    public Guid ContactId { get; set; }
    public Contact Contact { get; set; } = null!;
}
