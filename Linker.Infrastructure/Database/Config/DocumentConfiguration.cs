using Linker.Domain.Entity;
using Linker.Infrastructure.Database.Config.ConfigExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Linker.Infrastructure.Database.Config;

public sealed class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.ConfigureCreatedOnly();
        builder.Property(d => d.DocumentType).IsRequired();
        builder.Property(d => d.FileName).IsRequired().HasMaxLength(512);
        builder.Property(d => d.ContentType).IsRequired().HasMaxLength(256);
        builder.Property(d => d.StorageKey).IsRequired().HasMaxLength(1024);
        builder.Property(d => d.Hash).IsRequired().HasMaxLength(128);

        builder.HasOne(d => d.OwnerContact)
            .WithMany(c => c.Documents)
            .HasForeignKey(d => d.OwnerContactId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        // one invoice per spend entry: WithOne makes OwnerSpendEntryId unique (nullable → many null)
        builder.HasOne(d => d.OwnerSpendEntry)
            .WithOne(s => s.Invoice)
            .HasForeignKey<Document>(d => d.OwnerSpendEntryId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        // exactly one owner set
        builder.ToTable(t => t.HasCheckConstraint(
            "CK_Document_SingleOwner",
            "(OwnerContactId IS NULL) <> (OwnerSpendEntryId IS NULL)"));
    }
}
