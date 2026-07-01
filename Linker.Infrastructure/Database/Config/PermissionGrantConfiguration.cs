using Linker.Domain.Entity;
using Linker.Infrastructure.Database.Config.ConfigExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Linker.Infrastructure.Database.Config;

public sealed class PermissionGrantConfiguration : IEntityTypeConfiguration<PermissionGrant>
{
    public void Configure(EntityTypeBuilder<PermissionGrant> builder)
    {
        builder.ConfigureAuditable();
        builder.Property(g => g.Capability).IsRequired();
        builder.Property(g => g.Scope).IsRequired();

        builder.HasOne(g => g.Employee)
            .WithMany(e => e.PermissionGrants)
            .HasForeignKey(g => g.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(g => new { g.EmployeeId, g.Capability, g.Scope }).IsUnique();
    }
}
