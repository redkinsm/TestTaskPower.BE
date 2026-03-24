# TestTaskPower Backend

Backend реализован на ASP.NET Core Web API с разделением по слоям (Clean Architecture) и использованием MediatR.

## Структура

- `Weather.Api` - HTTP API слой
- `Weather.Application` - use-cases, MediatR queries/handlers
- `Weather.Domain` - доменные модели
- `Weather.Infrastructure` - интеграция с внешним WeatherAPI
- `tests/Weather.Api.FunctionalTests` - функциональные (интеграционные) тесты HTTP API
- `tests/Weather.Application.UnitTests` - юнит-тесты слоя Application (Moq для `IWeatherService`)

## Тесты

```powershell
dotnet test
```

- **Юнит-тесты**: `GetWeatherQueryHandler` тестируется изолированно, `IWeatherService` подменяется через Moq.
- **Функциональные тесты**: приложение поднимается в памяти (`WebApplicationFactory`), `IWeatherService` заменяется фейковой реализацией, внешний WeatherAPI не вызывается.

## Запуск

```powershell
dotnet restore
dotnet run --project src\Weather.Api\Weather.Api.csproj
```

API будет доступен на `http://localhost:5176`.

## Endpoint

- `GET /api/weather` - возвращает:
  - текущую погоду
  - почасовой прогноз (оставшиеся часы текущего дня + следующий день)
  - прогноз на 3 дня
