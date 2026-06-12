using CoreFitness.Application.Memberships;
using CoreFitness.Infrastructure.Identity;
using CoreFitness.Web.ViewModels.Memberships;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CoreFitness.Web.Controllers;

[Authorize]
public class MembershipController : Controller
{
    private readonly IMembershipService _membershipService;
    private readonly UserManager<ApplicationUser> _userManager;

    public MembershipController(
        IMembershipService membershipService,
        UserManager<ApplicationUser> userManager)
    {
        _membershipService = membershipService;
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

        if (membership is null)
            return RedirectToAction(nameof(Create));

        var model = new MembershipDetailsViewModel
        {
            MembershipType = membership.MembershipType,
            StartDate = membership.StartDate,
            EndDate = membership.EndDate,
            Status = membership.Status
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateMembershipViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var userId = _userManager.GetUserId(User);

        if (userId is null)
            return Unauthorized();

        try
        {
            await _membershipService.CreateAsync(
                userId,
                model.MembershipType);
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(
                string.Empty,
                exception.Message);

            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Plans()
    {
        return View();
    }
}
