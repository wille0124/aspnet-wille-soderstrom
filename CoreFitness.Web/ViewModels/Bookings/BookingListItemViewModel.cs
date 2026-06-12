namespace CoreFitness.Web.ViewModels.Bookings;

public class BookingListItemViewModel
{
    public Guid Id { get; set; }

    public Guid GymClassId { get; set; }

    public string GymClassName { get; set; } = string.Empty;

    public DateTime StartTime { get; set; }

    public string Instructor { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;
}
