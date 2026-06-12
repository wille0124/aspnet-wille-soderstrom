using CoreFitness.Application.Bookings;
using CoreFitness.Domain.Entities;
using CoreFitness.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CoreFitness.Infrastructure.Services;

public class BookingService : IBookingService
{
    private readonly ApplicationDbContext _dbContext;

    public BookingService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<BookingDto>> GetByUserIdAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return [];

        return await (
            from booking in _dbContext.Bookings.AsNoTracking()
            join gymClass in _dbContext.GymClasses.AsNoTracking()
                on booking.GymClassId equals gymClass.Id
            where booking.UserId == userId
            orderby gymClass.StartTime
            select new BookingDto
            {
                Id = booking.Id,
                GymClassId = gymClass.Id,
                GymClassName = gymClass.Name,
                StartTime = gymClass.StartTime,
                Instructor = gymClass.Instructor,
                Category = gymClass.Category
            })
            .ToListAsync();
    }

    public async Task BookAsync(string userId, Guid gymClassId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new InvalidOperationException(
                "Du måste vara inloggad för att boka.");
        }

        var gymClass = await _dbContext.GymClasses
            .AsNoTracking()
            .FirstOrDefaultAsync(gymClass =>
                gymClass.Id == gymClassId);

        if (gymClass is null)
        {
            throw new KeyNotFoundException(
                "Träningspasset hittades inte.");
        }

        if (gymClass.StartTime <= DateTime.UtcNow)
        {
            throw new InvalidOperationException(
                "Det går inte att boka ett pass som redan har börjat.");
        }

        var alreadyBooked = await _dbContext.Bookings
            .AnyAsync(booking =>
                booking.UserId == userId &&
                booking.GymClassId == gymClassId);

        if (alreadyBooked)
        {
            throw new InvalidOperationException(
                "Du har redan bokat detta pass.");
        }

        var booking = new Booking
        {
            UserId = userId,
            GymClassId = gymClassId
        };

        _dbContext.Bookings.Add(booking);

        try
        {
            await _dbContext.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            var duplicateExists = await _dbContext.Bookings
                .AsNoTracking()
                .AnyAsync(existingBooking =>
                    existingBooking.UserId == userId &&
                    existingBooking.GymClassId == gymClassId);

            if (duplicateExists)
            {
                throw new InvalidOperationException(
                    "Du har redan bokat detta pass.");
            }

            throw;
        }
    }

    public async Task CancelAsync(string userId, Guid bookingId)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new InvalidOperationException(
                "Du måste vara inloggad för att avboka.");
        }

        var booking = await _dbContext.Bookings
            .FirstOrDefaultAsync(booking =>
                booking.Id == bookingId &&
                booking.UserId == userId);

        if (booking is null)
        {
            throw new KeyNotFoundException(
                "Bokningen hittades inte.");
        }

        _dbContext.Bookings.Remove(booking);

        await _dbContext.SaveChangesAsync();
    }
}
