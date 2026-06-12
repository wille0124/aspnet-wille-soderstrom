namespace CoreFitness.Application.Memberships;

public interface IMembershipService
{
    Task<MembershipDto?> GetByUserIdAsync(string userId);

    Task CreateAsync(
        string userId,
        string membershipType);
}
