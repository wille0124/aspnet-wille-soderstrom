using System.ComponentModel.DataAnnotations;

namespace CoreFitness.Web.ViewModels.Account;

public class RegisterViewModel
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

    [Required(ErrorMessage = "Lösenord måste anges.")]
    [DataType(DataType.Password)]
    [MinLength(6, ErrorMessage = "Lösenordet måste vara minst 6 tecken.")]
    [Display(Name = "Lösenord")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Bekräfta lösenordet.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Lösenorden matchar inte.")]
    [Display(Name = "Bekräfta lösenord")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
