using CoreFitness.Application.Bookings;
using CoreFitness.Application.GymClasses;
using CoreFitness.Infrastructure.Identity;
using CoreFitness.Web.ViewModels.GymClasses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CoreFitness.Web.Controllers;

public class GymClassesController : Controller
{
    private readonly IGymClassService _gymClassService;
    private readonly IBookingService _bookingService;
    private readonly UserManager<ApplicationUser> _userManager;

    public GymClassesController(
        IGymClassService gymClassService,
        IBookingService bookingService,
        UserManager<ApplicationUser> userManager)
    {
        _gymClassService = gymClassService;
        _bookingService = bookingService;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var gymClasses = await _gymClassService.GetAvailableAsync();

        var bookedGymClassIds = new HashSet<Guid>();

        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = _userManager.GetUserId(User);

            if (userId is not null)
            {
                var bookings =
                    await _bookingService.GetByUserIdAsync(userId);

                bookedGymClassIds = bookings
                    .Select(booking => booking.GymClassId)
                    .ToHashSet();
            }
        }

        var model = new GymClassIndexViewModel
        {
            GymClasses = gymClasses
                .Select(gymClass =>
                    new GymClassListItemViewModel
                    {
                        Id = gymClass.Id,
                        Name = gymClass.Name,
                        StartTime = gymClass.StartTime,
                        Instructor = gymClass.Instructor,
                        Category = gymClass.Category,
                        IsBooked =
                            bookedGymClassIds.Contains(gymClass.Id)
                    })
                .ToList()
        };

        return View(model);
    }

    [HttpGet]
    [Authorize]
    public IActionResult Create()
    {
        return View(new CreateGymClassViewModel());
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateGymClassViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        await _gymClassService.CreateAsync(
            model.Name,
            model.StartTime,
            model.Instructor,
            model.Category);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Edit(Guid id)
    {
        var gymClass = await _gymClassService.GetByIdAsync(id);

        if (gymClass is null)
            return NotFound();

        var model = new EditGymClassViewModel
        {
            Id = gymClass.Id,
            Name = gymClass.Name,
            StartTime = gymClass.StartTime,
            Instructor = gymClass.Instructor,
            Category = gymClass.Category
        };

        return View(model);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        EditGymClassViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _gymClassService.UpdateAsync(
                model.Id,
                model.Name,
                model.StartTime,
                model.Instructor,
                model.Category);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _gymClassService.DeleteAsync(id);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }
}
