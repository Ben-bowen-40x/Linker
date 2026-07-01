using Linker.Domain.Common;
using Linker.Domain.Enum;

namespace Linker.Domain.Entity;

public class PermissionGrant : AuditableEntity
{
    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;
    public Capability Capability { get; set; }
    public Scope Scope { get; set; }
}
