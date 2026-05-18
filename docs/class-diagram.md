classDiagram

&#x20;   direction UB

&#x20;   

&#x20;   class Vehicle {

&#x20;       <<Abstract>>

&#x20;       +Guid Id

&#x20;       +string Model

&#x20;       +decimal BasePrice

&#x20;       +List\~Part\~ InstalledParts

&#x20;       +decimal CalculateMarketValue()\*

&#x20;       +InstallPart(Part part)

&#x20;   }

&#x20;   

&#x20;   class IceVehicle {

&#x20;       +int EngineVolumeCc

&#x20;       +decimal CalculateMarketValue()

&#x20;   }

&#x20;   

&#x20;   class ElectricVehicle {

&#x20;       +int BatteryStateOfHealth

&#x20;       +decimal CalculateMarketValue()

&#x20;   }

&#x20;   

&#x20;   class Part {

&#x20;       +string Name

&#x20;       +decimal Cost

&#x20;       +decimal ValueMultiplier

&#x20;   }

&#x20;   

&#x20;   class Player {

&#x20;       +Guid Id

&#x20;       +string Name

&#x20;       +decimal Balance

&#x20;       +List\~Vehicle\~ Garage

&#x20;       +BuyVehicle(Vehicle vehicle)

&#x20;       +AddPartToVehicle(Guid vehicleId, Part part)

&#x20;   }

&#x20;   

&#x20;   class IPlayerRepository {

&#x20;       <<Interface>>

&#x20;       +GetById(Guid id) Player

&#x20;       +Save(Player player)

&#x20;   }

&#x20;   

&#x20;   class InMemoryPlayerRepository {

&#x20;       -Dictionary\~Guid, Player\~ \_storage

&#x20;   }

&#x20;   

&#x20;   class GameEngineService {

&#x20;       -IPlayerRepository \_playerRepo

&#x20;       +UpgradePlayerVehicle(Guid playerId, Guid vehicleId, Part part) bool

&#x20;   }

&#x20;   

&#x20;   Vehicle <|-- IceVehicle

&#x20;   Vehicle <|-- ElectricVehicle

&#x20;   Vehicle \*--> Part

&#x20;   Player \*--> Vehicle

&#x20;   IPlayerRepository <|.. InMemoryPlayerRepository

&#x20;   GameEngineService --> IPlayerRepository

