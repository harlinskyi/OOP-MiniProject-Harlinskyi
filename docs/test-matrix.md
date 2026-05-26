# Test Matrix (Lab 36)

| ID   | Рівень      | Сценарій                                 | Очікування                              |
| ---- | ----------- | ---------------------------------------- | --------------------------------------- |
| U-01 | Unit        | Дублікат деталі                          | Викидається `InvalidOperationException` |
| U-02 | Unit        | Несумісна деталь для EV                  | Викидається `InvalidOperationException` |
| U-03 | Unit        | Ліміт деталей > 5                        | Викидається `InvalidOperationException` |
| U-04 | Unit        | Недостатньо коштів на upgrade            | Викидається `InvalidOperationException` |
| U-05 | Unit        | Upgrade через Result: гравця не знайдено | `IsSuccess = false`                     |
| U-06 | Unit        | Upgrade через Result: авто не знайдено   | `IsSuccess = false`                     |
| U-07 | Unit        | Race через Result: недостатній баланс    | `IsSuccess = false`                     |
| U-08 | Unit        | Race через Result: успіх                 | `IsSuccess = true`, `Value > 0`         |
| U-09 | Unit        | Sell через Result: авто не знайдено      | `IsSuccess = false`                     |
| U-10 | Unit        | Sell через Result: успіх                 | `IsSuccess = true`, `Value > 0`         |
| U-11 | Unit        | Loyalty discount після 3 races           | Повідомлення містить знижку             |
| U-12 | Unit        | Query statistics aggregate               | Коректні count/min/max/avg              |
| I-01 | Integration | Save + Load гравця                       | Дані відновлюються коректно             |
| I-02 | Integration | Load без файлу                           | Повертається порожній список            |
| I-03 | Integration | Load з пошкодженого JSON                 | Повертається порожній список            |
| I-04 | Integration | Upgrade + reload                         | Деталь присутня після reload            |
| I-05 | Integration | Race + reload                            | Збільшено `RacesCompleted`              |
| I-06 | Integration | Sell + reload                            | Авто відсутнє у гаражі                  |
| I-07 | Integration | Query після reload                       | Коректне групування та статистика       |
| I-08 | Integration | Повний flow load/race/upgrade/sell       | Фінальний стан узгоджений               |

## Підсумок покриття вимог

- Unit сценарії: 12+.
- Integration сценарії: 8.
- Негативні сценарії: присутні на обох рівнях (`U-05`, `U-06`, `U-07`, `I-03`).
