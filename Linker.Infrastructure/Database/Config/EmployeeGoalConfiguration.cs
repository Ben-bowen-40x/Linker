using Linker.Domain.Entity;
using Linker.Infrastructure.Database.Config.ConfigExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Linker.Infrastructure.Database.Config;

public sealed class EmployeeGoalConfiguration : IEntityTypeConfiguration<EmployeeGoal>
{
    public void Configure(EntityTypeBuilder<EmployeeGoal> builder)
    {
        builder.ConfigureAuditable();

        builder.OwnsOne(g => g.Targets, t => t.ConfigureGoalTargets());
        builder.Navigation(g => g.Targets).IsRequired();

        builder.HasOne(g => g.BranchGoal)
            .WithMany(bg => bg.EmployeeGoals)
            .HasForeignKey(g => g.BranchGoalId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(g => g.Employee)
            .WithMany(e => e.EmployeeGoals)
            .HasForeignKey(g => g.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(g => new { g.BranchGoalId, g.EmployeeId }).IsUnique();
    }
}
