```mermaid
sequenceDiagram
	autonumber
	actor User as Console UI
	participant Service as GameEngineService
	participant Repo as InMemoryPlayerRepository(JSON)
	participant Player as Player
	participant Vehicle as Vehicle
	participant Factory as RaceRewardStrategyFactory
	participant Strategy as IRaceRewardStrategy

	User->>Service: TryParticipateInRaceAsync(playerId, vehicleId)
	Service->>Repo: GetByIdAsync(playerId)
	Repo-->>Service: Player
	Service->>Player: SpendMoney(entryFee)
	Service->>Factory: Resolve(vehicle)
	Factory-->>Service: strategy
	Service->>Strategy: CalculatePrize(vehicle)
	Strategy-->>Service: prize
	Service->>Player: EarnMoney(prize)
	Service->>Player: RegisterRaceCompleted()
	Service->>Repo: SaveAsync(player)
	Repo->>Repo: Serialize JSON to players.json
	Repo-->>Service: OK
	Service-->>User: Result(prize, message)

	User->>Service: TryUpgradeVehicleAsync(...)
	Service->>Vehicle: InstallPart(part)
	Note over Vehicle: Перевірка сумісності, дублікатів і ліміту деталей
	Service->>Repo: SaveAsync(player)
	Service-->>User: Success/Failure
```
