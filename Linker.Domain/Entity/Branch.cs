using Linker.Domain.Common;

namespace Linker.Domain.Entity;

public class Branch : AuditableEntity
{
    public string Name { get; set; } = null!;

    public ICollection<BranchAssignment> BranchAssignments { get; set; } = new List<BranchAssignment>();
    public ICollection<Link> Links { get; set; } = new List<Link>();
    public ICollection<BranchGoal> BranchGoals { get; set; } = new List<BranchGoal>();
}
