using CoreFitness.Domain.Common;

namespace CoreFitness.Domain.Entities;

public class GymClass : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public DateTime StartTime { get; set; }

    public string Instructor { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;
}