using CoreFitness.Application.Bookings;
using CoreFitness.Infrastructure.Identity;
using CoreFitness.Web.ViewModels.Bookings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CoreFitness.Web.Controllers;

[Authorize]
public class BookingsController : Controller
{
    private readonly IBookingService _bookingService;
    private readonly UserManager<ApplicationUser> _userManager;

    public BookingsController(
        IBookingService bookingService,
        UserManager<ApplicationUser> userManager)
    {
        _bookingService = bookingService;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);

        if (userId is null)
            return Unauthorized();

        var bookings =
            await _bookingService.GetByUserIdAsync(userId);

        var model = new BookingIndexViewModel
        {
            Bookings = bookings
                .Select(booking => new BookingListItemViewModel
                {
                    Id = booking.Id,
                    GymClassId = booking.GymClassId,
                    GymClassName = booking.GymClassName,
                    StartTime = booking.StartTime,
                    Instructor = booking.Instructor,
                    Category = booking.Category
                })
                .ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Book(Guid gymClassId)
    {
        var userId = _userManager.GetUserId(User);

        if (userId is null)
            return Unauthorized();

        try
        {
            await _bookingService.BookAsync(userId, gymClassId);
        }
        catch (InvalidOperationException exception)
        {
            TempData["BookingError"] = exception.Message;
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }

        return RedirectToAction("Index", "GymClasses");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(Guid id)
    {
        var userId = _userManager.GetUserId(User);

        if (userId is null)
            return Unauthorized();

        try
        {
            await _bookingService.CancelAsync(userId, id);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }
}
