using System.ComponentModel.DataAnnotations;

namespace CoreFitness.Web.ViewModels.Account;

public class ProfileViewModel
{
    [Required(ErrorMessage = "Förnamn måste anges.")]
    [Display(Name = "Förnamn")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Efternamn måste anges.")]
    [Display(Name = "Efternamn")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-post måste anges.")]
    [EmailAddress(ErrorMessage = "Ange en giltig e-postadress.")]
    [Display(Name = "E-post")]
    public string Email { get; set; } = string.Empty;
}
