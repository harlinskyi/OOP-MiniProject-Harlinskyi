# Iteration 2 Plan (Lab 35)

## Мета

Розширити систему AutoDealer бізнес-логікою, постійним зберіганням стану та аналітичними запитами.

## Сценарії (Use Cases)

1. Модифікація автомобіля з бізнес-правилами сумісності та знижки.
2. Участь у перегонах із вступним внеском і винагородою за стратегією.
3. Продаж автомобіля з комісією та мінімальною виплатою.

## Класи без змін архітектурної ролі

- `Vehicle`, `IceVehicle`, `ElectricVehicle`, `Player`, `Part` (Domain)
- `GameEngineService` (Application)
- `IPlayerRepository` (Application contract)
- Console UI шари (Presentation)

## Точки розширення

- `IRaceRewardStrategy` + `RaceRewardStrategyFactory` для додавання нових стратегій заїзду.
- JSON repository можна замінити на інший storage без змін доменної логіки.
- `GarageQueryService` із LINQ-запитами легко доповнюється новими аналітичними методами.

## Ризики

1. Пошкоджений JSON-файл (вирішено обробкою `JsonException` і безпечним fallback).
2. Неузгодженість стану при завантаженні (вирішено DTO-мапінгом і контрольованим hydration).
3. Регресії в старих сценаріях (покрито unit-тестами).
