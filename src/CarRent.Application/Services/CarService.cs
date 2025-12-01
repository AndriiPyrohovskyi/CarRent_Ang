using CarRent.Application.DTOs;
using CarRent.Domain.Entities;
using CarRent.Domain.Interfaces;

namespace CarRent.Application.Services;

public class CarService
{
    private readonly ICarRepository _carRepository;
    private readonly ICategoryRepository _categoryRepository;

    public CarService(ICarRepository carRepository, ICategoryRepository categoryRepository)
    {
        _carRepository = carRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<List<CarDto>> GetAllCarsAsync()
    {
        var cars = await _carRepository.GetAllAsync();
        return cars.Select(MapToDto).ToList();
    }

    public async Task<List<CarDto>> GetAvailableCarsAsync()
    {
        var cars = await _carRepository.GetAvailableCarsAsync();
        return cars.Select(MapToDto).ToList();
    }

    public async Task<List<CarDto>> GetCarsByCategoryAsync(int categoryId)
    {
        var cars = await _carRepository.GetCarsByCategoryAsync(categoryId);
        return cars.Select(MapToDto).ToList();
    }

    public async Task<CarDto?> GetCarByIdAsync(int id)
    {
        var car = await _carRepository.GetByIdAsync(id);
        return car != null ? MapToDto(car) : null;
    }

    public async Task<CarDto> AddCarAsync(CreateCarDto dto)
    {
        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);
        if (category == null)
            throw new Exception("Category not found.");

        var car = Car.Create(dto.Brand, dto.Model, dto.Year, dto.PricePerDay, dto.CategoryId, dto.ImageUrl, dto.Description);
        await _carRepository.AddAsync(car);
        return MapToDto(car);
    }

    public async Task<CarDto> UpdateCarAsync(int id, UpdateCarDto dto)
    {
        var car = await _carRepository.GetByIdAsync(id);
        if (car == null)
            throw new Exception("Car not found.");

        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId);
        if (category == null)
            throw new Exception("Category not found.");

        car.Update(dto.Brand, dto.Model, dto.Year, dto.PricePerDay, dto.CategoryId, dto.ImageUrl, dto.Description);
        await _carRepository.UpdateAsync(car);
        return MapToDto(car);
    }

    public async Task DeleteCarAsync(int id)
    {
        var car = await _carRepository.GetByIdAsync(id);
        if (car == null)
            throw new Exception("Car not found.");

        await _carRepository.DeleteAsync(id);
    }

    private CarDto MapToDto(Car car)
    {
        return new CarDto
        {
            Id = car.Id,
            Brand = car.Brand,
            Model = car.Model,
            Year = car.Year,
            PricePerDay = car.PricePerDay,
            IsAvailable = car.IsAvailable,
            CategoryId = car.CategoryId,
            CategoryName = car.Category?.Name,
            ImageUrl = car.ImageUrl,
            Description = car.Description
        };
    }
}
