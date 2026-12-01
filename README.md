# Лабораторна робота №3 — Тестування Web API (RestSharp + Reqnroll + MSTest)

Курс «Автоматизовані системи тестування програмного продукту».

1. **Restful Booker** (https://restful-booker.herokuapp.com) — CRUD: POST, GET, PUT, PATCH, DELETE + авторизація.
2. **PokeAPI** (https://pokeapi.co, категорія *Games & Comics* у public-api-lists) — GET-запити.

## Запуск
```
dotnet test
dotnet test --filter "TestCategory=smoke"
dotnet test --filter "TestCategory=negative"
dotnet test --filter "TestCategory=booking"
```
Або Visual Studio → Test → Test Explorer → Run All.

## Структура
- `Features/` — сценарії Gherkin (.feature)
- `StepDefinitions/` — прив'язки кроків до C#
- `Clients/` — обгортки над RestClient (RestSharp)
- `Models/` — моделі JSON
- `Context/` — спільний стан сценарію (context injection)
- `Hooks/` — BeforeScenario / AfterScenario
- `TestData/`, `Support/`, `Config/` — тестові дані, десеріалізація, налаштування
