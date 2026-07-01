using CSharpFunctionalExtensions;
using Linker.Domain.Common;
using Linker.Domain.Enum;
using System.Security.Cryptography;
using System.Text;

namespace Linker.Domain.Entity;

public class Prospect : AuditableEntity
{
    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public string SourceUrl { get; set; } = null!;
    public string TargetUrl { get; set; } = null!;
    public byte[] UrlPairHash { get; set; } = null!;   // SHA-256 of normalized (source|target); unique
    public ProspectStatus Status { get; set; } = ProspectStatus.Open;

    public Link? Link { get; set; }
    public ICollection<ProspectContact> ProspectContacts { get; set; } = new List<ProspectContact>();

    // Single construction path so the hash can never drift from the URLs.
    public static Result<Prospect> Create(Guid employeeId, string? sourceUrl, string? targetUrl)
    {
        if (string.IsNullOrWhiteSpace(sourceUrl))
            return Result.Failure<Prospect>("Source URL is required.");
        if (string.IsNullOrWhiteSpace(targetUrl))
            return Result.Failure<Prospect>("Target URL is required.");

        var source = sourceUrl.Trim();
        var target = targetUrl.Trim();

        return new Prospect
        {
            EmployeeId = employeeId,
            SourceUrl = source,
            TargetUrl = target,
            UrlPairHash = ComputePairHash(source, target),
            Status = ProspectStatus.Open,
        };
    }

    private static byte[] ComputePairHash(string source, string target)
    {
        // '\n' separator so ("ab","c") and ("a","bc") never collide.
        var canonical = $"{source}\n{target}";
        return SHA256.HashData(Encoding.UTF8.GetBytes(canonical));
    }
}