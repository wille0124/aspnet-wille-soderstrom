using CoreFitness.Application.Memberships;
using CoreFitness.Domain.Entities;
using CoreFitness.Domain.Enums;
using CoreFitness.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CoreFitness.Infrastructure.Services;

public class MembershipService : IMembershipService
{
    private readonly ApplicationDbContext _dbContext;

    public MembershipService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<MembershipDto?> GetByUserIdAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return null;

        var membership = await _dbContext.Memberships
            .AsNoTracking()
            .FirstOrDefaultAsync(membership =>
                membership.UserId == userId);

        if (membership is null)
            return null;

        var currentStatus = membership.Status;

        if (currentStatus != MembershipStatus.Cancelled)
        {
            currentStatus = DateTime.UtcNow > membership.EndDate
                ? MembershipStatus.Expired
                : MembershipStatus.Active;
        }

        return new MembershipDto
        {
            Id = membership.Id,
            MembershipType = membership.MembershipType,
            StartDate = membership.StartDate,
            EndDate = membership.EndDate,
            Status = currentStatus
        };
    }

    public async Task CreateAsync(
        string userId,
        string membershipType)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new InvalidOperationException(
                "Du måste vara inloggad för att skapa ett medlemskap.");
        }

        var normalizedMembershipType =
            membershipType?.Trim();

        var validMembershipTypes = new[]
        {
            "Basic",
            "Premium",
            "Annual"
        };

        if (string.IsNullOrWhiteSpace(normalizedMembershipType) ||
            !validMembershipTypes.Contains(
                normalizedMembershipType,
                StringComparer.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Ogiltig medlemskapstyp.");
        }

        var membershipExists = await _dbContext.Memberships
            .AnyAsync(membership =>
                membership.UserId == userId);

        if (membershipExists)
        {
            throw new InvalidOperationException(
                "Användaren har redan ett medlemskap.");
        }

        var selectedMembershipType =
            validMembershipTypes.First(type =>
                type.Equals(
                    normalizedMembershipType,
                    StringComparison.OrdinalIgnoreCase));

        var startDate = DateTime.UtcNow;

        var membership = new Membership
        {
            UserId = userId,
            MembershipType = selectedMembershipType,
            StartDate = startDate,
            EndDate = startDate.AddYears(1),
            Status = MembershipStatus.Active
        };

        _dbContext.Memberships.Add(membership);

        try
        {
            await _dbContext.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            var duplicateExists = await _dbContext.Memberships
                .AsNoTracking()
                .AnyAsync(existingMembership =>
                    existingMembership.UserId == userId);

            if (duplicateExists)
            {
                throw new InvalidOperationException(
                    "Användaren har redan ett medlemskap.");
            }

            throw;
        }
    }
}
