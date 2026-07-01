namespace Linker.Domain.Common;

public abstract class AuditableEntity : Entity, IAuditable
{
    public DateTime CreatedAt { get; set; }
    public Guid CreatedByEmployeeId { get; set; }
    public DateTime? ModifiedAt { get; set; }
    public Guid? ModifiedByEmployeeId { get; set; }
    public Guid ConcurrencyToken { get; set; }
}
