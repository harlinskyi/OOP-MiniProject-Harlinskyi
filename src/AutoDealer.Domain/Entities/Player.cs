namespace AutoDealer.Domain;

public class Player
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; }
    public decimal Balance { get; private set; }

    private readonly List<Vehicle> _garage = new();
    public IReadOnlyCollection<Vehicle> Garage => _garage.AsReadOnly();

    public Player(string name, decimal initialBalance)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Ім'я гравця порожнє.");
        if (initialBalance < 0) throw new ArgumentException("Баланс не може бути від'ємним.");
        Name = name;
        Balance = initialBalance;
    }

    public void BuyVehicle(Vehicle vehicle)
    {
        ArgumentNullException.ThrowIfNull(vehicle);
        if (Balance < vehicle.BasePrice) throw new InvalidOperationException("Недостатньо коштів для купівлі авто.");

        Balance -= vehicle.BasePrice;
        _garage.Add(vehicle);
    }

    public void UpgradeVehicle(Guid vehicleId, Part part)
    {
        var vehicle = _garage.FirstOrDefault(v => v.Id == vehicleId)
                      ?? throw new KeyNotFoundException("Автомобіль не знайдено в гаражі.");

        if (Balance < part.Cost) throw new InvalidOperationException("Недостатньо коштів для купівлі цієї деталі.");

        vehicle.InstallPart(part);
        Balance -= part.Cost;
    }

    public void EarnMoney(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("Сума заробітку має бути більшою за нуль.");
        Balance += amount;
    }
}