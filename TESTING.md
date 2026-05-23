# TESTING Guide

## Запуск усіх тестів

```bash
dotnet test
```

## Запуск лише unit tests (фільтр по класу)

```bash
dotnet test --filter "FullyQualifiedName~GameEngineResultUnitTests"
```

## Запуск лише integration tests

```bash
dotnet test --filter "FullyQualifiedName~PersistenceIntegrationTests"
```

## Запуск з coverage локально

```bash
dotnet test --configuration Release /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura
```

## Quality Gate у CI

У workflow застосовується перевірка:

- tests must pass;
- line coverage (total) >= 70%.

Параметри в CI:

- `/p:CollectCoverage=true`
- `/p:CoverletOutputFormat=cobertura`
- `/p:Threshold=70`
- `/p:ThresholdType=line`
- `/p:ThresholdStat=total`

## Нотатки по integration тестах

- Використовуються тимчасові директорії у `%TEMP%`.
- Кожен тест очищає тимчасові файли після виконання.
- Тести перевіряють реальний файл JSON, а не in-memory заглушки.
