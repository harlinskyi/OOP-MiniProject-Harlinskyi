# DEVELOPER GUIDE

## Архітектура

Проєкт побудований за підходом Clean Architecture:

- `AutoDealer.Domain`: сутності, value objects, інваріанти.
- `AutoDealer.Application`: use-case сервіси, контракти, політики.
- `AutoDealer.Infrastructure`: persistence та адаптери.
- `AutoDealer.Console`: UI і композиція залежностей.
- `AutoDealer.Tests`: unit та integration тести.

## Ключові розширення

1. Strategy + Factory
   : Вибір алгоритму розрахунку винагороди за перегони.

2. Result-підхід
   : Явне повернення результатів бізнес-операцій (`OperationResult`, `OperationResult<T>`).

3. Observer
   : `IRaceEventObserver` для підписки на події завершення перегонів.

4. Decorator
   : `RepositoryMetricsDecorator` для вимірювання звернень до репозиторію.

## Правила розширення

1. Нову бізнес-логіку додавати в Application або Domain, не в UI.
2. Persistence-деталі приховувати за `IPlayerRepository`.
3. Для read-only аналітики використовувати `GarageQueryService`.
4. Для перехресних concern-ів (метрики, логування) використовувати Decorator.
5. Нові події бізнес-процесів публікувати через Observer-контракти.

## XML API docs

Публічні API в Application-шарі мають бути задокументовані через XML-коментарі.

## Запуск і перевірка

```bash
dotnet build --configuration Release
dotnet test --configuration Release
```

## CI quality gate

У workflow налаштовано:

- обов'язковий успішний build/test;
- перевірка line coverage threshold.
