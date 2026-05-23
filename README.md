# AutoDealer

Консольний міні-проєкт з ООП (Clean Architecture) для симуляції авторинку.

## Поточний стан (Lab 35 + Lab 36 + Lab 37 + Сам_29)

- Реалізовано 3 use case: тюнінг, перегони, продаж авто.
- Додано 5+ бізнес-правил (сумісність деталей, ліміти, внесок, знижка, комісія).
- Реалізовано persistence у JSON через async `SaveAsync`/`LoadAsync`.
- Додано патерн Strategy для розрахунку винагороди за перегони.
- Додано LINQ-запити та агреговану статистику гаража.
- Додано Result-based fault handling (`OperationResult`, `OperationResult<T>`).
- Додано retry для файлового JSON I/O.
- Розширено unit/integration тестування та coverage quality gate у CI.
- Додано Observer (race analytics) та Decorator (repository metrics).
- Завершено релізний пакет документації для v1.0.0.
- Реалізовано ланцюжок 3 залежних розширень A->B->C для аналітики та реінвестування.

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

Деталі стратегії і матриці покриття:

- `docs/test-strategy.md`
- `docs/test-matrix.md`
- `TESTING.md`

## Релізна документація v1.0.0

- `USER_GUIDE.md`
- `DEVELOPER_GUIDE.md`
- `CHANGELOG.md`
- `FINAL_REPORT.md`
- `DEMO.md`
- `docs/release-plan.md`
- `docs/syllabus-coverage.md`
- `docs/defense-qa.md`
- `docs/presentation-lab37.md`

## Артефакти Сам_29

- `docs/self-audit.md`
- `docs/extension-plan.md`
- `docs/extension-report.md`
- `docs/defense-checklist.md`

## Persistence

- Файл збереження: `players.json` у директорії запуску застосунку.
- Якщо файл відсутній - буде створено демо-гравця.
- Якщо JSON пошкоджений - застосунок стартує з порожнього стану та не падає.
