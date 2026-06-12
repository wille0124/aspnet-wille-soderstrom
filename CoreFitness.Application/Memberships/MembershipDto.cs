using CoreFitness.Domain.Enums;

namespace CoreFitness.Application.Memberships;

public class MembershipDto
{
    public Guid Id { get; set; }

    public string MembershipType { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public MembershipStatus Status { get; set; }
}