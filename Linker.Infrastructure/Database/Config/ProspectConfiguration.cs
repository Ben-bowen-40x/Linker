using Linker.Domain.Entity;
using Linker.Infrastructure.Database.Config.ConfigExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Linker.Infrastructure.Database.Config;

public sealed class ProspectConfiguration : IEntityTypeConfiguration<Prospect>
{
    public void Configure(EntityTypeBuilder<Prospect> builder)
    {
        builder.ConfigureAuditable();
        builder.Property(p => p.SourceUrl).IsRequired().HasMaxLength(2048);
        builder.Property(p => p.TargetUrl).IsRequired().HasMaxLength(2048);
        builder.Property(p => p.Status).IsRequired();

        builder.HasOne(p => p.Employee)
            .WithMany(e => e.Prospects)
            .HasForeignKey(p => p.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.UrlPairHash).IsRequired().HasMaxLength(32);
        builder.HasIndex(p => p.UrlPairHash).IsUnique();
    }
}
