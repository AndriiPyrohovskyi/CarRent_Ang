using CarRent.Domain.Entities;

namespace CarRent.Domain.Interfaces;

public interface ICarRepository
{
    Task<Car?> GetByIdAsync(int id);
    Task<List<Car>> GetAllAsync();
    Task<List<Car>> GetAvailableCarsAsync();
    Task<List<Car>> GetCarsByCategoryAsync(int categoryId);
    Task AddAsync(Car car);
    Task UpdateAsync(Car car);
    Task DeleteAsync(int id);
}
