using CarRent.Domain.Entities;
using CarRent.Domain.Interfaces;
using CarRent.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CarRent.Infrastructure.Repositories;

public class CarRepository : ICarRepository
{
    private readonly ApplicationDbContext _context;

    public CarRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Car?> GetByIdAsync(int id)
    {
        return await _context.Cars
            .Include(c => c.Category)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<List<Car>> GetAllAsync()
    {
        return await _context.Cars
            .Include(c => c.Category)
            .ToListAsync();
    }

    public async Task<List<Car>> GetAvailableCarsAsync()
    {
        return await _context.Cars
            .Include(c => c.Category)
            .Where(c => c.IsAvailable)
            .ToListAsync();
    }

    public async Task<List<Car>> GetCarsByCategoryAsync(int categoryId)
    {
        return await _context.Cars
            .Include(c => c.Category)
            .Where(c => c.CategoryId == categoryId)
            .ToListAsync();
    }

    public async Task AddAsync(Car car)
    {
        _context.Cars.Add(car);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Car car)
    {
        _context.Cars.Update(car);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var car = await _context.Cars.FindAsync(id);
        if (car != null)
        {
            _context.Cars.Remove(car);
            await _context.SaveChangesAsync();
        }
    }
}
