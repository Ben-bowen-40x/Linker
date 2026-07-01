using Linker.Domain.Entity;
using Linker.Infrastructure.Database.Config.ConfigExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Linker.Infrastructure.Database.Config;

public sealed class ProspectContactConfiguration : IEntityTypeConfiguration<ProspectContact>
{
    public void Configure(EntityTypeBuilder<ProspectContact> builder)
    {
        builder.ConfigureAuditable();

        builder.HasOne(pc => pc.Prospect)
            .WithMany(p => p.ProspectContacts)
            .HasForeignKey(pc => pc.ProspectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(pc => pc.Contact)
            .WithMany(c => c.ProspectContacts)
            .HasForeignKey(pc => pc.ContactId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(pc => new { pc.ProspectId, pc.ContactId }).IsUnique();
    }
}
