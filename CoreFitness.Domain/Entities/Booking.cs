using CoreFitness.Domain.Common;

namespace CoreFitness.Domain.Entities;

public class Booking : BaseEntity
{
    public string UserId { get; set; } = string.Empty;

    public Guid GymClassId { get; set; }

    public DateTime BookedAt { get; set; } = DateTime.UtcNow;
}
