using Linker.Domain.Entity;
using Linker.Infrastructure.Database.Config.ConfigExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Linker.Infrastructure.Database.Config;

public sealed class BranchAssignmentConfiguration : IEntityTypeConfiguration<BranchAssignment>
{
    public void Configure(EntityTypeBuilder<BranchAssignment> builder)
    {
        builder.ConfigureAuditable();
        builder.Property(a => a.Kind).IsRequired();

        builder.HasOne(a => a.Employee)
            .WithMany(e => e.BranchAssignments)
            .HasForeignKey(a => a.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Branch)
            .WithMany(b => b.BranchAssignments)
            .HasForeignKey(a => a.BranchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(a => new { a.EmployeeId, a.BranchId }).IsUnique();
    }
}
