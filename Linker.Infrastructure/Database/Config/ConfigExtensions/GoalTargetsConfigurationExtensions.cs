using Linker.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Linker.Infrastructure.Database.Config.ConfigExtensions;

internal static class GoalTargetsConfigurationExtensions
{
    public static void ConfigureGoalTargets<TOwner>(
        this OwnedNavigationBuilder<TOwner, GoalTargets> t) where TOwner : class
    {
        t.Property(x => x.NewLinkCount).HasColumnName("NewLinkCount").IsRequired();
        t.Property(x => x.RenewalLinkCount).HasColumnName("RenewalLinkCount").IsRequired();
        t.Property(x => x.NewLinkMaxSpend).HasColumnName("NewLinkMaxSpend").HasPrecision(18, 2).IsRequired();
        t.Property(x => x.RenewalMaxSpend).HasColumnName("RenewalMaxSpend").HasPrecision(18, 2).IsRequired();
        t.Property(x => x.TotalMaxSpend).HasColumnName("TotalMaxSpend").HasPrecision(18, 2).IsRequired();
    }
}
