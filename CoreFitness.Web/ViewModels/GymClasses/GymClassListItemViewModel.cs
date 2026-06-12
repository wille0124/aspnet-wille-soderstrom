namespace CoreFitness.Web.ViewModels.GymClasses;

public class GymClassListItemViewModel
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateTime StartTime { get; set; }

    public string Instructor { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public bool IsBooked { get; set; }
}
