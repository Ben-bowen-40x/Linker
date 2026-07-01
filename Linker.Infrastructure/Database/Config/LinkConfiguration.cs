using Linker.Domain.Entity;
using Linker.Infrastructure.Database.Config.ConfigExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Linker.Infrastructure.Database.Config;

public sealed class LinkConfiguration : IEntityTypeConfiguration<Link>
{
    public void Configure(EntityTypeBuilder<Link> builder)
    {
        builder.ConfigureAuditable();
        builder.Property(l => l.PlacementUrl).IsRequired().HasMaxLength(2048);
        builder.Property(l => l.TargetUrl).IsRequired().HasMaxLength(2048);
        builder.Property(l => l.ExpectedAnchor).IsRequired().HasMaxLength(512);

        // 1:0..1 with Prospect; FK on Link, required + unique (WithOne enforces uniqueness)
        builder.HasOne(l => l.Prospect)
            .WithOne(p => p.Link)
            .HasForeignKey<Link>(l => l.ProspectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.FoundByEmployee)
            .WithMany(e => e.FoundLinks)
            .HasForeignKey(l => l.FoundByEmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.Branch)
            .WithMany(b => b.Links)
            .HasForeignKey(l => l.BranchId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
