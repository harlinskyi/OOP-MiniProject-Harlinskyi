```mermaid
classDiagram
	direction LR

	class Vehicle {
		<<abstract>>
		+Guid Id
		+string Model
		+decimal BasePrice
		+IReadOnlyCollection~Part~ InstalledParts
		+InstallPart(Part)
		+CalculateMarketValue() decimal
		+GetPerformanceScore() double
	}

	class IceVehicle {
		+int EngineVolumeCc
	}

	class ElectricVehicle {
		+int BatteryStateOfHealth
	}

	class Part {
		+string Name
		+decimal Cost
		+decimal ValueMultiplier
	}

	class Player {
		+Guid Id
		+string Name
		+decimal Balance
		+int RacesCompleted
		+int UpgradesCompleted
		+BuyVehicle(Vehicle)
		+UpgradeVehicle(Guid, Part, decimal)
		+SellVehicle(Guid, decimal)
	}

	class IPlayerRepository {
		<<interface>>
		+GetByIdAsync(Guid) Task~Player?~
		+GetAllAsync() Task~IReadOnlyCollection~Player~~
		+SaveAsync(Player) Task
		+LoadAsync() Task~IReadOnlyCollection~Player~~
	}

	class InMemoryPlayerRepository {
		-Dictionary~Guid, Player~ storage
		+SaveAsync(Player)
		+LoadAsync()
	}

	class GameEngineService {
		+TryUpgradeVehicleAsync(...) Task
		+TryParticipateInRaceAsync(...) Task
		+TrySellVehicleAsync(...) Task
	}

	class IRaceRewardStrategy {
		<<interface>>
		+CalculatePrize(Vehicle) decimal
	}

	class ElectricRaceRewardStrategy
	class IceRaceRewardStrategy
	class RaceRewardStrategyFactory

	class GarageQueryService {
		+GetVehiclesSortedByMarketValueAsync()
		+GetVehiclesWithAtLeastPartsAsync()
		+GetElectricVehiclesBySohAsync()
		+GetVehicleCountByTypeAsync()
		+GetStatisticsAsync()
	}

	Vehicle <|-- IceVehicle
	Vehicle <|-- ElectricVehicle
	Vehicle *-- Part
	Player *-- Vehicle
	IPlayerRepository <|.. InMemoryPlayerRepository
	GameEngineService --> IPlayerRepository
	GameEngineService --> RaceRewardStrategyFactory
	IRaceRewardStrategy <|.. ElectricRaceRewardStrategy
	IRaceRewardStrategy <|.. IceRaceRewardStrategy
	RaceRewardStrategyFactory --> IRaceRewardStrategy
	GarageQueryService --> IPlayerRepository
```
