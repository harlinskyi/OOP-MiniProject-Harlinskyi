# Extension Report (Самостійна №29)

## Реалізований ланцюжок A->B->C

### A. Портфельний зріз гаража

Реалізовано в `GarageQueryService`:

- `GetPortfolioEntriesAsync(...)`
- Формує `VehiclePortfolioEntry` для кожного авто.
- Обчислює `InvestmentPriorityScore` на базі ринкових і ризикових метрик.

### B. Кандидати на апгрейд

Реалізовано в `GarageQueryService`:

- `GetUpgradeCandidatesAsync(...)`
- Працює поверх результату A.
- Відбирає кандидати за продуктивністю і пріоритетом.

### C. План реінвестування

Реалізовано в `GarageQueryService`:

- `BuildReinvestmentPlanAsync(...)`
- Працює поверх результату B.
- Будує бюджетний план (`ReinvestmentPlan`) з рекомендаціями (`ReinvestmentRecommendation`).

## Де видно залежність між кроками

- B залежить від A (`GetUpgradeCandidatesAsync` використовує `GetPortfolioEntriesAsync`).
- C залежить від B (`BuildReinvestmentPlanAsync` використовує `GetUpgradeCandidatesAsync`).

## Інтеграція в UI

У `QueryController` додано:

- пункт 6: портфельний аналіз (A);
- пункт 7: кандидати на апгрейд (B);
- пункт 8: план реінвестування (C).

## Тести

Додані тести в `AutoDealerDomainTests`:

1. `QueryService_Should_BuildPortfolioEntries_ForPlayerGarage`
2. `QueryService_Should_ReturnUpgradeCandidates_BasedOnPortfolio`
3. `QueryService_Should_BuildReinvestmentPlan_FromCandidates`

Це підтверджує як функціональність, так і зв'язність A->B->C.

## Підсумок

Вимога Сам_29 щодо трьох залежних розширень виконана. Розширення вписані в існуючу архітектуру і доступні в демо-сценарії.
