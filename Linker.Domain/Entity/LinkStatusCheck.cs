using Linker.Domain.Common;
using Linker.Domain.Enum;

namespace Linker.Domain.Entity;

public class LinkStatusCheck : CreatedOnlyEntity   // append-only, never audited
{
    public Guid LinkId { get; set; }
    public Link Link { get; set; } = null!;

    public DateTime CheckedAt { get; set; }        // domain time of attempt (UTC)
    public CheckOutcome Outcome { get; set; }
    public int? HttpStatus { get; set; }
    public string? FinalUrl { get; set; }
    public string? FoundHref { get; set; }
    public string? FoundAnchor { get; set; }
    public string? FoundRel { get; set; }          // nofollow / sponsored / ugc
    public int? ResponseTimeMs { get; set; }
    public CheckMethod Method { get; set; }
    public string? InconclusiveReason { get; set; }
}
