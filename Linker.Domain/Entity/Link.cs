using Linker.Domain.Common;

namespace Linker.Domain.Entity;

public class Link : AuditableEntity
{
    public Guid ProspectId { get; set; }             // required + unique: no link without a prospect
    public Prospect Prospect { get; set; } = null!;

    public string PlacementUrl { get; set; } = null!;
    public string TargetUrl { get; set; } = null!;
    public string ExpectedAnchor { get; set; } = null!;

    public Guid FoundByEmployeeId { get; set; }
    public Employee FoundByEmployee { get; set; } = null!;
    public Guid BranchId { get; set; }
    public Branch Branch { get; set; } = null!;

    public ICollection<LinkStatusCheck> StatusChecks { get; set; } = new List<LinkStatusCheck>();
    public ICollection<SpendEntry> SpendEntries { get; set; } = new List<SpendEntry>();
    // current expiry / status / contact are DERIVED from latest child rows — never stored here
}
