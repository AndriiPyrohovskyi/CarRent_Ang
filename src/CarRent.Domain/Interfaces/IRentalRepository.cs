using CarRent.Domain.Entities;

namespace CarRent.Domain.Interfaces;

public interface IRentalRepository
{
    Task<Rental?> GetByIdAsync(int id);
    Task<List<Rental>> GetAllAsync();
    Task<List<Rental>> GetByUserIdAsync(int userId);
    Task<List<Rental>> GetActiveRentalsAsync();
    Task AddAsync(Rental rental);
    Task UpdateAsync(Rental rental);
    Task DeleteAsync(int id);
}
