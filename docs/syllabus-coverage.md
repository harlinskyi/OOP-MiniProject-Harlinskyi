# Syllabus Coverage Matrix

## Покриття тем курсу у проєкті

| Тема                                       | Реалізація в проєкті                                                 | Статус  |
| ------------------------------------------ | -------------------------------------------------------------------- | ------- |
| ООП: інкапсуляція/наслідування/поліморфізм | `Vehicle` + `ElectricVehicle`/`IceVehicle`, доменні моделі           | Covered |
| SOLID                                      | Розділення Domain/Application/Infrastructure, інтерфейси репозиторію | Covered |
| LINQ                                       | `GarageQueryService` (фільтрація, групування, сортування, агрегати)  | Covered |
| Колекції та структури даних                | `Dictionary<Guid, Player>`, `HashSet`/списки для деталей і гаража    | Covered |
| Асинхронність                              | `LoadAsync`/`SaveAsync` та async use cases                           | Covered |
| Обробка помилок                            | Result-підхід + доменні винятки + retry I/O                          | Covered |
| Патерни проєктування: Strategy             | Розрахунок race reward                                               | Covered |
| Патерни проєктування: Factory              | Вибір стратегії race reward                                          | Covered |
| Тестування: unit                           | Domain та service unit tests                                         | Covered |
| Тестування: integration                    | Persistence/end-to-end сценарії                                      | Covered |
| CI/CD базовий                              | GitHub Actions build/test/coverage gate                              | Covered |
| Документування API                         | XML-коментарі для ключових публічних API                             | Covered |

## Додатково реалізовано в Lab 37

1. Observer pattern

- `IRaceEventObserver`, `InMemoryRaceAnalyticsObserver`.

2. Decorator pattern

- `RepositoryMetricsDecorator` для observability persistence-операцій.

## Висновок

Курсові теми покриті повним наскрізним прикладом (архітектура, якість, тестування, релізна дисципліна).
