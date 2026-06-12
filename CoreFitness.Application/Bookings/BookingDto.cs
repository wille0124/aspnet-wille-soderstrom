namespace CoreFitness.Application.Bookings;

public class BookingDto
{
    public Guid Id { get; set; }

    public Guid GymClassId { get; set; }

    public string GymClassName { get; set; } = string.Empty;

    public DateTime StartTime { get; set; }

    public string Instructor { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;
}
