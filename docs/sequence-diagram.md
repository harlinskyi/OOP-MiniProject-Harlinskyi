sequenceDiagram

&#x20;   autonumber

&#x20;   actor User as Консольний Інтерфейс

&#x20;   participant Service as GameEngineService (Application)

&#x20;   participant Repo as InMemoryPlayerRepository (Infrastructure)

&#x20;   participant Domain as Player (Domain.Model)

&#x20;   participant Car as Vehicle (Domain.Model)



&#x20;   User->>Service: UpgradePlayerVehicle(playerId, vehicleId, partDto)

&#x20;   Service->>Repo: GetById(playerId)

&#x20;   Repo-->>Service: Player Object

&#x20;   

&#x20;   Service->>Domain: AddPartToVehicle(vehicleId, part)

&#x20;   activate Domain

&#x20;   Domain->>Domain: Знайти авто в гаражі

&#x20;   Domain->>Car: InstallPart(part)

&#x20;   activate Car

&#x20;   Note over Car: Перевірка інваріантів<br/>(чи сумісна деталь, чи не дублікат)

&#x20;   Car-->>Domain: Успішно встановлено

&#x20;   deactivate Car

&#x20;   Domain-->>Service: Операція успішна

&#x20;   deactivate Domain

&#x20;   

&#x20;   Service->>Repo: Save(player)

&#x20;   Service-->>User: Результат: Авто оновлено, нова вартість порахована

