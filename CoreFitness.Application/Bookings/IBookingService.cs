namespace CoreFitness.Application.Bookings;

public interface IBookingService
{
    Task<List<BookingDto>> GetByUserIdAsync(string userId);

    Task BookAsync(string userId, Guid gymClassId);

    Task CancelAsync(string userId, Guid bookingId);
}
