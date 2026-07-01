using Linker.Domain.Common;
using Linker.Domain.ValueObjects;

namespace Linker.Domain.Entity;

public class EmployeeGoal : AuditableEntity
{
    public Guid BranchGoalId { get; set; }            // parent; inherits Branch/Year/Month
    public BranchGoal BranchGoal { get; set; } = null!;
    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;
    public GoalTargets Targets { get; set; } = null!; // OwnsOne, inline columns
    // unique (BranchGoalId, EmployeeId)
}
