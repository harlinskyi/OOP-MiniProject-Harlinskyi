using AutoDealer.Domain;
using Xunit;

namespace AutoDealer.Tests;

public class AutoDealerDomainTests
{
    public void Vehicle_Should_CalculateCorrectPriceWithParts_ForIceVehicle()
    {
        // Arrange
        var car = new IceVehicle("Megane", 200000, 1600);
        var part = new Part("Турбо", 20000, 1.5m);

        // Act
        car.InstallPart(part);

        // Assert
        var expectedPrice = 200000 + (20000 * 1.5m) + (1600 * 0.1m);
        Assert.Equal(expectedPrice, car.CalculateMarketValue());
    }
    public void Vehicle_Should_ThrowException_WhenInstallingDuplicatePart()
    {
        // Arrange
        var car = new IceVehicle("Megane", 200000, 1600);
        var part1 = new Part("ЧипТюнінг", 10000, 1.2m);
        var part2 = new Part("ЧипТюнінг", 12000, 1.3m);

        // Act & Assert
        car.InstallPart(part1);
        Assert.Throws<InvalidOperationException>(() => car.InstallPart(part2));
    }

    public void Player_Should_ReduceBalance_UponBuyingCar()
    {
        var player = new Player("Тест", 100000);
        var car = new IceVehicle("Тачка", 40000, 1400);

        player.BuyVehicle(car);

        Assert.Equal(60000, player.Balance);
        Assert.Single(player.Garage);
    }

    [Fact]
    public void Player_Should_ThrowException_IfInsufficentFundsToUpgrade()
    {
        var player = new Player("Бідний Гравець", 5000);
        var car = new IceVehicle("Тачка", 4000, 1400);
        player.BuyVehicle(car); // Залишок 1000
        var expensivePart = new Part("Диски ВБ", 3000, 1.1m);

        Assert.Throws<InvalidOperationException>(() => player.UpgradeVehicle(car.Id, expensivePart));
    }

    [Fact]
    public void ElectricVehicle_Should_ScalePriceBasedOnSoh()
    {
        var ev = new ElectricVehicle("Leaf", 100000, 80); // 80% SOH

        var price = ev.CalculateMarketValue();

        Assert.Equal(80000, price);
    }
}