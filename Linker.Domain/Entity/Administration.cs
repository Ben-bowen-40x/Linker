using Linker.Domain.Common;

namespace Linker.Domain.Entity;

/// <summary>
/// Admin-set: self-referential bundle on Employee. One row = admin manages target,
/// applies to ALL admin-scoped capabilities the admin holds.
/// </summary>
public class Administration : AuditableEntity
{
    public Guid AdminEmployeeId { get; set; }
    public Employee AdminEmployee { get; set; } = null!;
    public Guid TargetEmployeeId { get; set; }
    public Employee TargetEmployee { get; set; } = null!;
}
