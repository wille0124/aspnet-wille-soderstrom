using System.ComponentModel.DataAnnotations;

namespace CoreFitness.Web.ViewModels.Account;

public class LoginViewModel
{
    [Required(ErrorMessage = "E-post måste anges.")]
    [EmailAddress(ErrorMessage = "Ange en giltig e-postadress.")]
    [Display(Name = "E-post")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Lösenord måste anges.")]
    [DataType(DataType.Password)]
    [Display(Name = "Lösenord")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Kom ihåg mig")]
    public bool RememberMe { get; set; }
}
