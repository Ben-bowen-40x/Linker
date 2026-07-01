using Linker.Domain.Entity;
using Linker.Infrastructure.Database.Config.ConfigExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Linker.Infrastructure.Database.Config;

public sealed class LinkStatusCheckConfiguration : IEntityTypeConfiguration<LinkStatusCheck>
{
    public void Configure(EntityTypeBuilder<LinkStatusCheck> builder)
    {
        builder.ConfigureCreatedOnly();
        builder.Property(c => c.CheckedAt).IsRequired();
        builder.Property(c => c.Outcome).IsRequired();
        builder.Property(c => c.Method).IsRequired();
        builder.Property(c => c.FinalUrl).HasMaxLength(2048);
        builder.Property(c => c.FoundHref).HasMaxLength(2048);
        builder.Property(c => c.FoundAnchor).HasMaxLength(512);
        builder.Property(c => c.FoundRel).HasMaxLength(128);
        builder.Property(c => c.InconclusiveReason).HasMaxLength(1024);

        builder.HasOne(c => c.Link)
            .WithMany(l => l.StatusChecks)
            .HasForeignKey(c => c.LinkId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(c => new { c.LinkId, c.CheckedAt });   // derive-from-latest read path
    }
}
