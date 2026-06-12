using CoreFitness.Domain.Common;
using CoreFitness.Domain.Enums;

namespace CoreFitness.Domain.Entities;

public class Membership : BaseEntity
{
    public string UserId { get; set; } = string.Empty;

    public string MembershipType { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public MembershipStatus Status { get; set; }

    public void Cancel()
    {
        Status = MembershipStatus.Cancelled;
    }

    public void UpdateStatus(DateTime currentDate)
    {
        if (Status == MembershipStatus.Cancelled)
            return;

        Status = currentDate >= EndDate
            ? MembershipStatus.Expired
            : MembershipStatus.Active;
    }
}
