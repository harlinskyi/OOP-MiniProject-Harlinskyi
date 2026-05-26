# Test Strategy (Lab 36)

## Мета

Забезпечити стабільну роботу бізнес-логіки AutoDealer на рівні:

- domain інваріантів;
- application сервісів;
- persistence шару (JSON I/O);
- інтеграції між шарами.

## Піраміда тестування

1. Unit тести

- Перевіряють інваріанти сутностей і Result-поведінку сервісів.
- Працюють швидко і не потребують зовнішніх сервісів.

2. Integration тести

- Перевіряють реальні сценарії з файловою системою.
- Валідовують workflow: save/load, race/upgrade/sell, LINQ-запити після reload.

## Fault-handling стратегія

- В Application використовується Result-підхід:
- `OperationResult` для операцій без payload;
- `OperationResult<T>` для операцій з payload.
- В Domain збережено fail-fast через винятки для порушення інваріантів.
- В Infrastructure додано retry для transient I/O помилок (`IOException`, `UnauthorizedAccessException`).

## Ключові ризики

- Пошкоджений JSON.
- Відсутність файлу persistence.
- Невалідні бізнес-операції (недостатньо коштів, несумісні дії).
- Регресії після змін сервісних контрактів.

## Критерії якості

- Unit tests: 20+.
- Integration tests: 8+.
- CI quality gate:
- fail build при падінні тестів;
- coverage threshold по line coverage (total) не нижче 70%.

## Автоматизація

- GitHub Actions запускає `dotnet restore`, `dotnet build`, `dotnet test`.
- Coverage перевіряється через `coverlet.msbuild` параметрами `Threshold*`.
