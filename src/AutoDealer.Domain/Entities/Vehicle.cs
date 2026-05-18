namespace AutoDealer.Domain;

public abstract class Vehicle
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Model { get; }
    public decimal BasePrice { get; protected set; }

    // Використання інкапсульованої колекції
    private readonly List<Part> _installedParts = new();
    public IReadOnlyCollection<Part> InstalledParts => _installedParts.AsReadOnly();

    protected Vehicle(string model, decimal basePrice)
    {
        if (string.IsNullOrWhiteSpace(model)) throw new ArgumentException("Модель не може бути порожньою.");
        if (basePrice <= 0) throw new ArgumentException("Базова ціна має бути більшою за 0.");
        Model = model;
        BasePrice = basePrice;
    }

    public void InstallPart(Part part)
    {
        ArgumentNullException.ThrowIfNull(part);

        // Інваріант: не можна ставити ту саму деталь двічі
        if (_installedParts.Any(p => p.Name.Equals(part.Name, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"Модифікація {part.Name} вже встановлена.");

        _installedParts.Add(part);
    }

    public abstract decimal CalculateMarketValue(); // Абстрактний метод для поліморфізму

    public abstract double GetPerformanceScore();
}