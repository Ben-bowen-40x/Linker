using Linker.Domain.Entity;
using Linker.Infrastructure.Database.Config.ConfigExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Linker.Infrastructure.Database.Config;

public sealed class AdministrationConfiguration : IEntityTypeConfiguration<Administration>
{
    public void Configure(EntityTypeBuilder<Administration> builder)
    {
        builder.ConfigureAuditable();

        // self-referential: both FKs to Employee, Restrict to avoid multiple cascade paths
        builder.HasOne(a => a.AdminEmployee)
            .WithMany()
            .HasForeignKey(a => a.AdminEmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.TargetEmployee)
            .WithMany()
            .HasForeignKey(a => a.TargetEmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(a => new { a.AdminEmployeeId, a.TargetEmployeeId }).IsUnique();
    }
}
