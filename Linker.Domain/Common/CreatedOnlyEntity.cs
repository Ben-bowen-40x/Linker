namespace Linker.Domain.Common;

public abstract class CreatedOnlyEntity : Entity, ICreatedOnly
{
    public DateTime CreatedAt { get; set; }
    public Guid CreatedByEmployeeId { get; set; }
}
