# Air Astana — Flight Status API

Web API на .NET 6 для управления статусами рейсов авиакомпании. Реализация по техническому заданию на уровне **Senior** (все требования, включая зелёные и жёлтые).

## Стек

- **.NET 6** (минимальный хостинг, `WebApplication`)
- **EF Core 6** + **PostgreSQL** (Code First, миграции)
- **MediatR** (CQRS), **FluentValidation** (входные параметры)
- **Redis** (`IDistributedCache`) — чтение списка рейсов идёт из кэша, изменения инвалидируют кэш
- **JWT Bearer** аутентификация, **PBKDF2** хеширование паролей
- **Serilog** (Console + File rolling daily) — логирует изменения БД (через `SaveChangesInterceptor` с username и timestamp) и исключения
- **Swagger** (Swashbuckle) с кнопкой Authorize
- **xUnit + FluentAssertions + Moq** — unit-тесты
- **`Microsoft.AspNetCore.Mvc.Testing`** — integration-тесты с InMemory DB и MemoryDistributedCache

## Архитектура (DDD / Clean Architecture)

```
src/
  AirAstana.Flights.Domain/           # Entities (Flight, User, Role), enum FlightStatus
  AirAstana.Flights.Application/      # CQRS handlers, validators, MediatR behaviors, интерфейсы
  AirAstana.Flights.Infrastructure/   # EF Core DbContext, Configurations, миграции, JWT, кэш, audit interceptor
  AirAstana.Flights.WebApi/           # Controllers, Program.cs, Swagger, JWT setup, middleware
tests/
  AirAstana.Flights.Application.UnitTests/
  AirAstana.Flights.WebApi.IntegrationTests/
```

Зависимости: `Domain` ⟵ `Application` ⟵ `Infrastructure` ⟵ `WebApi`.

## Запуск

### Требования

- .NET 6 SDK
- Docker (для PostgreSQL и Redis)

### Шаги

```bash
# поднять инфраструктуру
docker compose up -d

# применить миграции и запустить API (миграции и seed выполняются автоматически при старте)
dotnet run --project src/AirAstana.Flights.WebApi
```

Swagger UI: <http://localhost:5000/swagger> (порт см. в выводе `dotnet run`).

### Тесты

```bash
dotnet test
```

Integration-тесты не требуют запущенных Postgres/Redis — фабрика подменяет их на InMemory.

## Тестовые учётные записи

| Username | Password | Роль        |
|----------|----------|-------------|
| admin    | admin    | Moderator   |
| user     | user     | User        |

## Эндпоинты

| Метод   | Путь                              | Доступ          | Описание                                            |
|---------|-----------------------------------|-----------------|-----------------------------------------------------|
| POST    | `/api/auth/login`                 | Anonymous       | Получить JWT по `username/password`                 |
| GET     | `/api/flights?origin=&destination=` | Любая роль    | Список рейсов, читается из кэша, отсортирован по `Arrival`, поддерживаются фильтры |
| POST    | `/api/flights`                    | Moderator       | Создать рейс (валидируется весь объект Flight); инвалидирует кэш |
| PATCH   | `/api/flights/{id}/status`        | Moderator       | Обновить статус рейса; инвалидирует кэш             |

## Конфигурация

Все настройки в `src/AirAstana.Flights.WebApi/appsettings.json`:

- `ConnectionStrings:Postgres` — строка подключения к Postgres
- `ConnectionStrings:Redis` — строка подключения к Redis
- `Jwt:Key/Issuer/Audience/ExpiryMinutes` — параметры JWT (в проде положить ключ в env/secret)
- `Cache:FlightsTtlMinutes/FlightsKey` — TTL и ключ для кэша списка рейсов

## Логирование

Логи пишутся одновременно в Console и в `logs/flightstatus-YYYYMMDD.log`. Каждое изменение БД логируется с указанием пользователя (из JWT) и времени. Исключения в pipeline MediatR логирует `UnhandledExceptionBehavior`, неперехваченные ошибки на уровне HTTP — `ExceptionHandlingMiddleware`.
