# AutoDealer

Консольний міні-проєкт з ООП (Clean Architecture) для симуляції авторинку.

## Поточний стан (Lab 35)

- Реалізовано 3 use case: тюнінг, перегони, продаж авто.
- Додано 5+ бізнес-правил (сумісність деталей, ліміти, внесок, знижка, комісія).
- Реалізовано persistence у JSON через async `SaveAsync`/`LoadAsync`.
- Додано патерн Strategy для розрахунку винагороди за перегони.
- Додано LINQ-запити та агреговану статистику гаража.
- Додано unit-тести для нової логіки.

## Структура

- `src/AutoDealer.Domain` - сутності та інваріанти
- `src/AutoDealer.Application` - use case сервіси та контракти
- `src/AutoDealer.Infrastructure` - JSON persistence
- `src/AutoDealer.Console` - консольний UI
- `tests/AutoDealer.Tests` - unit-тести
- `docs` - візія, беклог, діаграми та звіти ітерацій

## Запуск

```bash
dotnet run --project src/AutoDealer.Console/AutoDealer.Console.csproj
```

## Тести

```bash
dotnet test
```

## Persistence

- Файл збереження: `players.json` у директорії запуску застосунку.
- Якщо файл відсутній - буде створено демо-гравця.
- Якщо JSON пошкоджений - застосунок стартує з порожнього стану та не падає.
