namespace Linker.Domain.Common;

public interface ICreatedOnly
{
    DateTime CreatedAt { get; set; }
    Guid CreatedByEmployeeId { get; set; }   // FK to Employee (incl. seeded system actor)
}
