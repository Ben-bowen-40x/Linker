using CSharpFunctionalExtensions;

namespace Linker.Domain.ValueObjects;

public sealed class GoalTargets : ValueObject
{
    public int NewLinkCount { get; }
    public int RenewalLinkCount { get; }
    public decimal NewLinkMaxSpend { get; }
    public decimal RenewalMaxSpend { get; }
    public decimal TotalMaxSpend { get; }

    private GoalTargets(int newCount, int renewalCount,
                        decimal newSpend, decimal renewalSpend, decimal totalSpend)
        => (NewLinkCount, RenewalLinkCount, NewLinkMaxSpend, RenewalMaxSpend, TotalMaxSpend)
         = (newCount, renewalCount, newSpend, renewalSpend, totalSpend);

    public static Result<GoalTargets> Create(
        int newLinkCount, int renewalLinkCount,
        decimal newLinkMaxSpend, decimal renewalMaxSpend, decimal totalMaxSpend)
    {
        if (newLinkCount < 0 || renewalLinkCount < 0)
            return Result.Failure<GoalTargets>("Link counts cannot be negative.");
        if (newLinkMaxSpend < 0 || renewalMaxSpend < 0 || totalMaxSpend < 0)
            return Result.Failure<GoalTargets>("Spend caps cannot be negative.");
        if (newLinkMaxSpend + renewalMaxSpend != totalMaxSpend)
            return Result.Failure<GoalTargets>(
                "TotalMaxSpend must equal NewLinkMaxSpend + RenewalMaxSpend.");

        return new GoalTargets(newLinkCount, renewalLinkCount,
                               newLinkMaxSpend, renewalMaxSpend, totalMaxSpend);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return NewLinkCount; yield return RenewalLinkCount;
        yield return NewLinkMaxSpend; yield return RenewalMaxSpend;
        yield return TotalMaxSpend;
    }
}
