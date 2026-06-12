using CoreFitness.Web.ViewModels.Bookings;
using CoreFitness.Web.ViewModels.Memberships;

namespace CoreFitness.Web.ViewModels.MyAccount;

public class MyAccountViewModel
{
    public MembershipDetailsViewModel? Membership { get; set; }

    public List<BookingListItemViewModel> Bookings { get; set; } = [];
}
