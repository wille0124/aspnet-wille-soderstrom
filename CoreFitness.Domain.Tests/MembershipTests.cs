using CoreFitness.Domain.Entities;
using CoreFitness.Domain.Enums;

namespace CoreFitness.Domain.Tests;

public class MembershipTests
{
    [Fact]
    public void Cancel_ShouldSetStatusToCancelled()
    {
        var membership = new Membership
        {
            Status = MembershipStatus.Active
        };

        membership.Cancel();

        Assert.Equal(
            MembershipStatus.Cancelled,
            membership.Status);
    }

    [Fact]
    public void UpdateStatus_WhenEndDateHasPassed_ShouldSetStatusToExpired()
    {
        var membership = new Membership
        {
            EndDate = DateTime.UtcNow.AddDays(-1),
            Status = MembershipStatus.Active
        };

        membership.UpdateStatus(DateTime.UtcNow);

        Assert.Equal(
            MembershipStatus.Expired,
            membership.Status);
    }

    [Fact]
    public void UpdateStatus_WhenCancelled_ShouldRemainCancelled()
    {
        var membership = new Membership
        {
            EndDate = DateTime.UtcNow.AddDays(-1),
            Status = MembershipStatus.Cancelled
        };

        membership.UpdateStatus(DateTime.UtcNow);

        Assert.Equal(
            MembershipStatus.Cancelled,
            membership.Status);
    }
}
