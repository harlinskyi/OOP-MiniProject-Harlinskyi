namespace AutoDealer.Domain;

public class Player
{
    public Guid Id { get; }
    public string Name { get; }
    public decimal Balance { get; private set; }
    public int RacesCompleted { get; private set; }
    public int UpgradesCompleted { get; private set; }

    private readonly List<Vehicle> _garage = new();
    public IReadOnlyCollection<Vehicle> Garage => _garage.AsReadOnly();

    public Player(string name, decimal initialBalance, Guid? id = null, int racesCompleted = 0, int upgradesCompleted = 0)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Ім'я гравця порожнє.");
        if (initialBalance < 0) throw new ArgumentException("Баланс не може бути від'ємним.");

        Id = id ?? Guid.NewGuid();
        Name = name;
        Balance = initialBalance;
        RacesCompleted = racesCompleted;
        UpgradesCompleted = upgradesCompleted;
    }

    public void BuyVehicle(Vehicle vehicle)
    {
        ArgumentNullException.ThrowIfNull(vehicle);
        if (Balance < vehicle.BasePrice) throw new InvalidOperationException("Недостатньо коштів для купівлі авто.");

        Balance -= vehicle.BasePrice;
        _garage.Add(vehicle);
    }

    public void AddVehicleForRestore(Vehicle vehicle)
    {
        ArgumentNullException.ThrowIfNull(vehicle);
        _garage.Add(vehicle);
    }

    public void UpgradeVehicle(Guid vehicleId, Part part)
    {
        var vehicle = _garage.FirstOrDefault(v => v.Id == vehicleId)
                      ?? throw new KeyNotFoundException("Автомобіль не знайдено в гаражі.");

        if (Balance < part.Cost) throw new InvalidOperationException("Недостатньо коштів для купівлі цієї деталі.");

        vehicle.InstallPart(part);
        Balance -= part.Cost;
        UpgradesCompleted++;
    }

    public void UpgradeVehicle(Guid vehicleId, Part part, decimal discountRate)
    {
        if (discountRate is < 0 or > 0.5m)
            throw new ArgumentException("Некоректний відсоток знижки.");

        var discountedCost = decimal.Round(part.Cost * (1 - discountRate), 2, MidpointRounding.AwayFromZero);
        var discountedPart = new Part(part.Name, discountedCost, part.ValueMultiplier);
        UpgradeVehicle(vehicleId, discountedPart);
    }

    public decimal SellVehicle(Guid vehicleId, decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Сума продажу має бути більшою за 0.");

        var vehicle = _garage.FirstOrDefault(v => v.Id == vehicleId)
                      ?? throw new KeyNotFoundException("Автомобіль не знайдено в гаражі.");

        _garage.Remove(vehicle);
        Balance += amount;
        return amount;
    }

    public void SpendMoney(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Сума списання має бути більшою за 0.");

        if (Balance < amount)
            throw new InvalidOperationException("Недостатньо коштів для виконання операції.");

        Balance -= amount;
    }

    public void EarnMoney(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("Сума заробітку має бути більшою за нуль.");
        Balance += amount;
    }

    public void RegisterRaceCompleted()
    {
        RacesCompleted++;
    }
}