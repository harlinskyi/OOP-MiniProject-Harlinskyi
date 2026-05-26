# Changelog

## [1.0.0] - 2026-05-23

### Added

- Observer pattern: `IRaceEventObserver`, `InMemoryRaceAnalyticsObserver`.
- Decorator pattern: `RepositoryMetricsDecorator` і snapshot метрик.
- Релізна документація: `USER_GUIDE.md`, `DEVELOPER_GUIDE.md`, `DEMO.md`, `FINAL_REPORT.md`, `docs/release-plan.md`, `docs/syllabus-coverage.md`, `docs/defense-qa.md`.
- Презентаційний outline: `docs/presentation-lab37.md`.

### Changed

- `GameEngineService` рефакторинг: винесено спільну логіку пошуку гравця/авто.
- Додано XML-коментарі до ключових публічних API в Application.
- Оновлено `README.md` під реліз v1.0.0.

### Fixed

- Зменшено дублювання в Application-сервісі перегонів/апгрейду/продажу.
- Посилено релізну узгодженість документації та коду.
