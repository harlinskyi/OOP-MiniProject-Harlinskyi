namespace AutoDealer.Domain;

public abstract class Vehicle
{
    public Guid Id { get; }
    public string Model { get; }
    public decimal BasePrice { get; protected set; }

    private readonly List<Part> _installedParts = new();
    private readonly HashSet<string> _installedPartNames = new(StringComparer.OrdinalIgnoreCase);
    public IReadOnlyCollection<Part> InstalledParts => _installedParts.AsReadOnly();

    protected Vehicle(string model, decimal basePrice, Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(model)) throw new ArgumentException("Модель не може бути порожньою.");
        if (basePrice <= 0) throw new ArgumentException("Базова ціна має бути більшою за 0.");
        Id = id ?? Guid.NewGuid();
        Model = model;
        BasePrice = basePrice;
    }

    public void InstallPart(Part part)
    {
        ArgumentNullException.ThrowIfNull(part);

        if (!CanInstallPart(part.Name))
            throw new InvalidOperationException($"Деталь {part.Name} несумісна з авто {Model}.");

        if (_installedPartNames.Contains(part.Name))
            throw new InvalidOperationException($"Модифікація {part.Name} вже встановлена.");

        if (_installedParts.Count >= 5)
            throw new InvalidOperationException("Не можна встановити більше 5 модифікацій на одне авто.");

        _installedParts.Add(part);
        _installedPartNames.Add(part.Name);
    }

    protected abstract bool CanInstallPart(string partName);

    public decimal CalculateTuningValue() => InstalledParts.Sum(p => p.Cost * p.ValueMultiplier);

    public abstract decimal CalculateMarketValue();

    public abstract double GetPerformanceScore();
}