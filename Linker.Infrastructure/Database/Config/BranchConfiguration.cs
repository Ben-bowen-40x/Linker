using Linker.Domain.Entity;
using Linker.Infrastructure.Database.Config.ConfigExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Linker.Infrastructure.Database.Config;

public sealed class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.ConfigureAuditable();
        builder.Property(b => b.Name).IsRequired().HasMaxLength(200);
        builder.HasIndex(b => b.Name).IsUnique();   // assumes branch names are unique
    }
}
