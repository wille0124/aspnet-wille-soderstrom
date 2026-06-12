using System.ComponentModel.DataAnnotations;

namespace CoreFitness.Web.ViewModels.Memberships;

public class CreateMembershipViewModel
{
    [Required(ErrorMessage = "Välj en medlemskapstyp.")]
    [Display(Name = "Medlemskap")]
    public string MembershipType { get; set; } = string.Empty;
}
