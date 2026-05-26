# Iteration 3 Report (Lab 36)

## Що реалізовано

1. Fault-handling рефакторинг

- Додано `OperationResult` і `OperationResult<T>` у `AutoDealer.Application`.
- У `GameEngineService` додано Result-методи:
- `UpgradeVehicleAsync`;
- `ParticipateInRaceAsync`;
- `SellVehicleAsync`.
- Існуючі `Try*` методи залишено як backward-compatible wrappers для UI.

2. Надійність persistence

- У `InMemoryPlayerRepository` додано retry-механізм для I/O:
- до 3 спроб;
- затримка 50мс між спробами;
- обробка `IOException` та `UnauthorizedAccessException`.

3. Розширення тестування

- Додано unit-тести для Result API та негативних сценаріїв.
- Додано 8 інтеграційних тестів із реальним тимчасовим JSON-файлом.
- Покрито сценарії save/load, corrupted JSON, повний end-to-end flow.

4. CI quality gate

- GitHub Actions оновлено на .NET 10.
- Додано перевірку line coverage threshold (total >= 70%).

## Артефакти

- `docs/test-strategy.md`
- `docs/test-matrix.md`
- `TESTING.md`

## Результат

- Реалізовано вимоги Lab 36 щодо якості, fault-handling і тестової дисципліни.
- Проєкт має формалізовану стратегію тестування, матрицю покриття та CI-гейт якості.
