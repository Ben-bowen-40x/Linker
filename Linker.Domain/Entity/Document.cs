using Linker.Domain.Common;
using Linker.Domain.Enum;

namespace Linker.Domain.Entity;

/// <summary>
/// Append-only. Bytes live behind IDocumentStore; only metadata + StorageKey here.
/// Exactly one owner FK is set (enforced by CHECK in EF config).
/// </summary>
public class Document : CreatedOnlyEntity
{
    public DocumentType DocumentType { get; set; }
    public string FileName { get; set; } = null!;
    public string ContentType { get; set; } = null!;
    public string StorageKey { get; set; } = null!;   // opaque key into IDocumentStore
    public string Hash { get; set; } = null!;         // integrity / dedup

    public Guid? OwnerContactId { get; set; }         // XOR with OwnerSpendEntryId
    public Contact? OwnerContact { get; set; }
    public Guid? OwnerSpendEntryId { get; set; }
    public SpendEntry? OwnerSpendEntry { get; set; }
}
