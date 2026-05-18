namespace AutoDealer.Domain;

public class Part
{
    public string Name { get; }
    public decimal Cost { get; }
    public decimal ValueMultiplier { get; }

    public Part(string name, decimal cost, decimal valueMultiplier)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Назва деталі не може бути порожньою.");
        if (cost < 0) throw new ArgumentException("Вартість не може бути від'ємною.");
        if (valueMultiplier < 1.0m) throw new ArgumentException("Мультиплікатор не може бути меншим за 1.0.");

        Name = name;
        Cost = cost;
        ValueMultiplier = valueMultiplier;
    }
}