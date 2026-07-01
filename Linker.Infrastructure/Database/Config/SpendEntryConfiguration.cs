using Linker.Domain.Entity;
using Linker.Infrastructure.Database.Config.ConfigExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Linker.Infrastructure.Database.Config;
public sealed class SpendEntryConfiguration : IEntityTypeConfiguration<SpendEntry>
{
    public void Configure(EntityTypeBuilder<SpendEntry> builder)
    {
        builder.ConfigureCreatedOnly();
        builder.Property(s => s.Type).IsRequired();
        builder.Property(s => s.PaymentMethod).IsRequired();
        builder.Property(s => s.Amount).HasPrecision(18, 2).IsRequired();
        builder.Property(s => s.EffectiveDate).IsRequired();
        builder.Property(s => s.CoveredUntil).IsRequired();

        builder.HasOne(s => s.Link)
            .WithMany(l => l.SpendEntries)
            .HasForeignKey(s => s.LinkId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(s => s.Contact)
            .WithMany(c => c.SpendEntries)
            .HasForeignKey(s => s.ContactId)
            .OnDelete(DeleteBehavior.Restrict);

        // Invoice (Document) relationship is configured from the Document side.
        builder.HasIndex(s => new { s.LinkId, s.EffectiveDate });   // latest CoveredUntil / Contact
    }
}