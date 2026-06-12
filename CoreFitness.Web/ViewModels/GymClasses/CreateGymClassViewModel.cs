using System.ComponentModel.DataAnnotations;

namespace CoreFitness.Web.ViewModels.GymClasses;

public class CreateGymClassViewModel
{
    [Required(ErrorMessage = "Namn måste anges.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Starttid måste anges.")]
    [Display(Name = "Datum och tid")]
    public DateTime StartTime { get; set; } = DateTime.Now.AddDays(1);

    [Required(ErrorMessage = "Instruktör måste anges.")]
    public string Instructor { get; set; } = string.Empty;

    [Required(ErrorMessage = "Kategori måste anges.")]
    public string Category { get; set; } = string.Empty;
}
