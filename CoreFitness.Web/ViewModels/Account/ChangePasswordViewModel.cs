using System.ComponentModel.DataAnnotations;

namespace CoreFitness.Web.ViewModels.Account;

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Nuvarande lösenord måste anges.")]
    [DataType(DataType.Password)]
    [Display(Name = "Nuvarande lösenord")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nytt lösenord måste anges.")]
    [DataType(DataType.Password)]
    [MinLength(6, ErrorMessage = "Lösenordet måste vara minst 6 tecken.")]
    [Display(Name = "Nytt lösenord")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Bekräfta det nya lösenordet.")]
    [DataType(DataType.Password)]
    [Compare(nameof(NewPassword), ErrorMessage = "Lösenorden matchar inte.")]
    [Display(Name = "Bekräfta nytt lösenord")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
