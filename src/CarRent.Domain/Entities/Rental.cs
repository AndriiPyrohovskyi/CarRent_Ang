namespace CarRent.Domain.Entities;

public class Rental
{
    public int Id { get; private set; }
    public int UserId { get; private set; }
    public User User { get; private set; } = default!;
    public int CarId { get; private set; }
    public Car Car { get; private set; } = default!;
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public decimal TotalPrice { get; private set; }
    public string Status { get; private set; } = default!; // "Active", "Completed", "Cancelled"
    public DateTime CreatedAt { get; private set; }

    private Rental() { }

    public static Rental Create(int userId, int carId, DateTime startDate, DateTime endDate, decimal pricePerDay)
    {
        if (startDate >= endDate)
            throw new ArgumentException("Start date must be before end date.");
        if (startDate < DateTime.UtcNow.Date)
            throw new ArgumentException("Start date cannot be in the past.");

        var days = (endDate - startDate).Days;
        if (days < 1)
            days = 1;

        var totalPrice = days * pricePerDay;

        return new Rental
        {
            UserId = userId,
            CarId = carId,
            StartDate = startDate,
            EndDate = endDate,
            TotalPrice = totalPrice,
            Status = "Active",
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Complete()
    {
        if (Status != "Active")
            throw new InvalidOperationException("Only active rentals can be completed.");

        Status = "Completed";
    }

    public void Cancel()
    {
        if (Status != "Active")
            throw new InvalidOperationException("Only active rentals can be cancelled.");

        Status = "Cancelled";
    }
}
