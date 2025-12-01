namespace CarRent.Domain.Entities;

public class Car
{
    public int Id { get; private set; }
    public string Brand { get; private set; } = default!;
    public string Model { get; private set; } = default!;
    public int Year { get; private set; }
    public decimal PricePerDay { get; private set; }
    public bool IsAvailable { get; private set; }
    public int CategoryId { get; private set; }
    public Category Category { get; private set; } = default!;
    public string? ImageUrl { get; private set; }
    public string? Description { get; private set; }

    private Car() { }

    public static Car Create(string brand, string model, int year, decimal pricePerDay, int categoryId, string? imageUrl = null, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(brand))
            throw new ArgumentException("Brand cannot be empty.");
        if (string.IsNullOrWhiteSpace(model))
            throw new ArgumentException("Model cannot be empty.");
        if (year < 1900 || year > DateTime.Now.Year + 1)
            throw new ArgumentException("Invalid year.");
        if (pricePerDay <= 0)
            throw new ArgumentException("Price per day must be greater than zero.");

        return new Car
        {
            Brand = brand,
            Model = model,
            Year = year,
            PricePerDay = pricePerDay,
            IsAvailable = true,
            CategoryId = categoryId,
            ImageUrl = imageUrl,
            Description = description
        };
    }

    public void Update(string brand, string model, int year, decimal pricePerDay, int categoryId, string? imageUrl = null, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(brand))
            throw new ArgumentException("Brand cannot be empty.");
        if (string.IsNullOrWhiteSpace(model))
            throw new ArgumentException("Model cannot be empty.");
        if (year < 1900 || year > DateTime.Now.Year + 1)
            throw new ArgumentException("Invalid year.");
        if (pricePerDay <= 0)
            throw new ArgumentException("Price per day must be greater than zero.");

        Brand = brand;
        Model = model;
        Year = year;
        PricePerDay = pricePerDay;
        CategoryId = categoryId;
        ImageUrl = imageUrl;
        Description = description;
    }

    public void SetAvailability(bool isAvailable)
    {
        IsAvailable = isAvailable;
    }
}
