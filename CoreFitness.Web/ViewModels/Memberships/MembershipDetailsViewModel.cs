using CoreFitness.Domain.Enums;

namespace CoreFitness.Web.ViewModels.Memberships;

public class MembershipDetailsViewModel
{
    public string MembershipType { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public MembershipStatus Status { get; set; }
}
