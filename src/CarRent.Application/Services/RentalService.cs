using CarRent.Application.DTOs;
using CarRent.Domain.Entities;
using CarRent.Domain.Interfaces;

namespace CarRent.Application.Services;

public class RentalService
{
    private readonly IRentalRepository _rentalRepository;
    private readonly ICarRepository _carRepository;
    private readonly IUserRepository _userRepository;

    public RentalService(IRentalRepository rentalRepository, ICarRepository carRepository, IUserRepository userRepository)
    {
        _rentalRepository = rentalRepository;
        _carRepository = carRepository;
        _userRepository = userRepository;
    }

    public async Task<List<RentalDto>> GetAllRentalsAsync()
    {
        var rentals = await _rentalRepository.GetAllAsync();
        return rentals.Select(MapToDto).ToList();
    }

    public async Task<List<RentalDto>> GetUserRentalsAsync(int userId)
    {
        var rentals = await _rentalRepository.GetByUserIdAsync(userId);
        return rentals.Select(MapToDto).ToList();
    }

    public async Task<RentalDto?> GetRentalByIdAsync(int id)
    {
        var rental = await _rentalRepository.GetByIdAsync(id);
        return rental != null ? MapToDto(rental) : null;
    }

    public async Task<RentalDto> CreateRentalAsync(int userId, CreateRentalDto dto)
    {
        var car = await _carRepository.GetByIdAsync(dto.CarId);
        if (car == null)
            throw new Exception("Car not found.");

        if (!car.IsAvailable)
            throw new Exception("Car is not available for rental.");

        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw new Exception("User not found.");

        var rental = Rental.Create(userId, dto.CarId, dto.StartDate, dto.EndDate, car.PricePerDay);
        await _rentalRepository.AddAsync(rental);

        car.SetAvailability(false);
        await _carRepository.UpdateAsync(car);

        return MapToDto(rental);
    }

    public async Task<RentalDto> CompleteRentalAsync(int id)
    {
        var rental = await _rentalRepository.GetByIdAsync(id);
        if (rental == null)
            throw new Exception("Rental not found.");

        rental.Complete();
        await _rentalRepository.UpdateAsync(rental);

        var car = await _carRepository.GetByIdAsync(rental.CarId);
        if (car != null)
        {
            car.SetAvailability(true);
            await _carRepository.UpdateAsync(car);
        }

        return MapToDto(rental);
    }

    public async Task<RentalDto> CancelRentalAsync(int id)
    {
        var rental = await _rentalRepository.GetByIdAsync(id);
        if (rental == null)
            throw new Exception("Rental not found.");

        rental.Cancel();
        await _rentalRepository.UpdateAsync(rental);

        var car = await _carRepository.GetByIdAsync(rental.CarId);
        if (car != null)
        {
            car.SetAvailability(true);
            await _carRepository.UpdateAsync(car);
        }

        return MapToDto(rental);
    }

    private RentalDto MapToDto(Rental rental)
    {
        return new RentalDto
        {
            Id = rental.Id,
            UserId = rental.UserId,
            Username = rental.User?.Username ?? string.Empty,
            CarId = rental.CarId,
            CarBrand = rental.Car?.Brand ?? string.Empty,
            CarModel = rental.Car?.Model ?? string.Empty,
            StartDate = rental.StartDate,
            EndDate = rental.EndDate,
            TotalPrice = rental.TotalPrice,
            Status = rental.Status,
            CreatedAt = rental.CreatedAt
        };
    }
}
