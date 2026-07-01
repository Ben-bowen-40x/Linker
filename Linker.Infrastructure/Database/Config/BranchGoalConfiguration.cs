using Linker.Domain.Entity;
using Linker.Infrastructure.Database.Config.ConfigExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Linker.Infrastructure.Database.Config;

public sealed class BranchGoalConfiguration : IEntityTypeConfiguration<BranchGoal>
{
    public void Configure(EntityTypeBuilder<BranchGoal> builder)
    {
        builder.ConfigureAuditable();
        builder.Property(g => g.Year).IsRequired();
        builder.Property(g => g.Month).IsRequired();

        builder.OwnsOne(g => g.Targets, t => t.ConfigureGoalTargets());
        builder.Navigation(g => g.Targets).IsRequired();

        builder.HasOne(g => g.Branch)
            .WithMany(b => b.BranchGoals)
            .HasForeignKey(g => g.BranchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(g => new { g.BranchId, g.Year, g.Month }).IsUnique();
        builder.ToTable(t => t.HasCheckConstraint("CK_BranchGoal_Month", "Month BETWEEN 1 AND 12"));
    }
}
