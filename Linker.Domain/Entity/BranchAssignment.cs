using Linker.Domain.Common;
using Linker.Domain.Enum;

namespace Linker.Domain.Entity;

public class BranchAssignment : AuditableEntity
{
    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;
    public Guid BranchId { get; set; }
    public Branch Branch { get; set; } = null!;
    public AssignmentKind Kind { get; set; } = AssignmentKind.Member;
}
