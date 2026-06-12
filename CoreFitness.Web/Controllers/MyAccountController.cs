using CoreFitness.Application.Bookings;
using CoreFitness.Application.Memberships;
using CoreFitness.Infrastructure.Identity;
using CoreFitness.Web.ViewModels.Bookings;
using CoreFitness.Web.ViewModels.Memberships;
using CoreFitness.Web.ViewModels.MyAccount;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CoreFitness.Web.Controllers;

[Authorize]
public class MyAccountController : Controller
{
    private readonly IMembershipService _membershipService;
    private readonly IBookingService _bookingService;
    private readonly UserManager<ApplicationUser> _userManager;

    public MyAccountController(
        IMembershipService membershipService,
        IBookingService bookingService,
        UserManager<ApplicationUser> userManager)
    {
        _membershipService = membershipService;
        _bookingService = bookingService;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);

        if (userId is null)
            return Unauthorized();

        var membership =
            await _membershipService.GetByUserIdAsync(userId);

        var bookings =
            await _bookingService.GetByUserIdAsync(userId);

        var model = new MyAccountViewModel
        {
            Membership = membership is null
                ? null
                : new MembershipDetailsViewModel
                {
                    MembershipType = membership.MembershipType,
                    StartDate = membership.StartDate,
                    EndDate = membership.EndDate,
                    Status = membership.Status
                },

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
}
