namespace CoreFitness.Application.GymClasses;

public interface IGymClassService
{
    Task<List<GymClassDto>> GetAvailableAsync();

    Task<GymClassDto?> GetByIdAsync(Guid id);

    Task CreateAsync(
        string name,
        DateTime startTime,
        string instructor,
        string category);

    Task UpdateAsync(
        Guid id,
        string name,
        DateTime startTime,
        string instructor,
        string category);

    Task DeleteAsync(Guid id);
}
