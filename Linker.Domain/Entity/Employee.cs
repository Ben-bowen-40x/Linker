using Linker.Domain.Common;
using Linker.Domain.Enum;
using Linker.Domain.ValueObjects;

namespace Linker.Domain.Entity;

public class Employee : AuditableEntity
{
    public string Username { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;

    public PersonName Name { get; set; } = null!;
    public Email Email { get; set; } = null!;        // OwnsOne, inline
    public PhoneNumber Phone { get; set; } = null!;  // OwnsOne, inline

    public ICollection<BranchAssignment> BranchAssignments { get; set; } = new List<BranchAssignment>();
    public ICollection<PermissionGrant> PermissionGrants { get; set; } = new List<PermissionGrant>();
    public ICollection<Prospect> Prospects { get; set; } = new List<Prospect>();
    public ICollection<Link> FoundLinks { get; set; } = new List<Link>();
    public ICollection<EmployeeGoal> EmployeeGoals { get; set; } = new List<EmployeeGoal>();
}
