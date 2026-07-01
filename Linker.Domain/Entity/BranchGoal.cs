using Linker.Domain.Common;
using Linker.Domain.ValueObjects;

namespace Linker.Domain.Entity;

public class BranchGoal : AuditableEntity
{
    public Guid BranchId { get; set; }
    public Branch Branch { get; set; } = null!;
    public int Year { get; set; }
    public int Month { get; set; }                    // 1-12
    public GoalTargets Targets { get; set; } = null!; // OwnsOne, inline columns

    public ICollection<EmployeeGoal> EmployeeGoals { get; set; } = new List<EmployeeGoal>();
    // unique (BranchId, Year, Month)
}
