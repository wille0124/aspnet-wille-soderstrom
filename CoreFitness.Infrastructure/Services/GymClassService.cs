using CoreFitness.Application.GymClasses;
using CoreFitness.Domain.Entities;
using CoreFitness.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CoreFitness.Infrastructure.Services;

public class GymClassService : IGymClassService
{
    private readonly ApplicationDbContext _dbContext;

    public GymClassService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<GymClassDto>> GetAvailableAsync()
    {
        return await _dbContext.GymClasses
            .AsNoTracking()
            .Where(gymClass => gymClass.StartTime > DateTime.Now)
            .OrderBy(gymClass => gymClass.StartTime)
            .Select(gymClass => new GymClassDto
            {
                Id = gymClass.Id,
                Name = gymClass.Name,
                StartTime = gymClass.StartTime,
                Instructor = gymClass.Instructor,
                Category = gymClass.Category
            })
            .ToListAsync();
    }

    public async Task<GymClassDto?> GetByIdAsync(Guid id)
    {
        if (id == Guid.Empty)
            return null;

        return await _dbContext.GymClasses
            .AsNoTracking()
            .Where(gymClass => gymClass.Id == id)
            .Select(gymClass => new GymClassDto
            {
                Id = gymClass.Id,
                Name = gymClass.Name,
                StartTime = gymClass.StartTime,
                Instructor = gymClass.Instructor,
                Category = gymClass.Category
            })
            .FirstOrDefaultAsync();
    }

    public async Task CreateAsync(
        string name,
        DateTime startTime,
        string instructor,
        string category)
    {
        ValidateInput(name, startTime, instructor, category);

        var gymClass = new GymClass
        {
            Name = name.Trim(),
            StartTime = startTime,
            Instructor = instructor.Trim(),
            Category = category.Trim()
        };

        _dbContext.GymClasses.Add(gymClass);

        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(
        Guid id,
        string name,
        DateTime startTime,
        string instructor,
        string category)
    {
        if (id == Guid.Empty)
        {
            throw new KeyNotFoundException(
                "Träningspasset hittades inte.");
        }

        ValidateInput(name, startTime, instructor, category);

        var gymClass = await _dbContext.GymClasses
            .FirstOrDefaultAsync(gymClass => gymClass.Id == id);

        if (gymClass is null)
        {
            throw new KeyNotFoundException(
                "Träningspasset hittades inte.");
        }

        gymClass.Name = name.Trim();
        gymClass.StartTime = startTime;
        gymClass.Instructor = instructor.Trim();
        gymClass.Category = category.Trim();

        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var gymClass = await _dbContext.GymClasses
            .FirstOrDefaultAsync(gymClass => gymClass.Id == id);

        if (gymClass is null)
        {
            throw new KeyNotFoundException(
                "Träningspasset hittades inte.");
        }

        _dbContext.GymClasses.Remove(gymClass);

        await _dbContext.SaveChangesAsync();
    }

    private static void ValidateInput(
        string name,
        DateTime startTime,
        string instructor,
        string category)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("Namn måste anges.");

        if (string.IsNullOrWhiteSpace(instructor))
            throw new InvalidOperationException("Instruktör måste anges.");

        if (string.IsNullOrWhiteSpace(category))
            throw new InvalidOperationException("Kategori måste anges.");

        if (startTime <= DateTime.Now)
        {
            throw new InvalidOperationException(
                "Träningspasset måste ligga i framtiden.");
        }
    }
}
