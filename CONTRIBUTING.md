# Участие в разработке

Удивлен что кто то хочет мой проект развивать *(очень сомневаюсь но все же когда нибудь)*.
Ниже — как подготовить окружение, внести изменение и отправить его на ревью.

## Требования

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Docker и Docker Compose — для запуска API с PostgreSQL
- [Bruno](https://www.usebruno.com/) — опционально, для ручной проверки API
- Git

## Быстрый старт

```bash
git clone <repo-url>
cd TodoApi

dotnet restore TodoApi.slnx
dotnet build TodoApi.slnx
dotnet test TodoApi.slnx
```

Запуск API с базой данных:

```bash
cp .env.example .env
# заполните DB_PASSWORD, DB_APP_PASSWORD и JWT_SECRET
docker compose up --build
```

API: `http://localhost:5000`. Документация Scalar: `http://localhost:5000/scalar`
(доступна при `ASPNETCORE_ENVIRONMENT=Development`).

## Структура проекта

- `src/TodoApi.WebApi` — HTTP-слой: контроллеры и middleware
- `src/TodoApi.BusinessLogic` — бизнес-логика и DTO
- `src/TodoApi.DataAccess` — EF Core, репозитории и миграции
- `src/TodoApi.Auth` — регистрация, вход и выдача JWT
- `src/TodoApi.Shared` — общие лимиты, исключения и валидация
- `tests/TodoApi.UnitTests` — модульные тесты
- `tests/TodoApi.IntegrationTests` — интеграционные тесты
- `api-tests/bruno` — коллекция HTTP-запросов
- `.github/workflows/ci.yml` — сборка и тесты в GitHub Actions

## Правила кода

- Соблюдайте настройки `.editorconfig`.
- Namespace проекта совпадает с именем сборки: `TodoApi.<Project>`; используйте file-scoped namespace.
- Держите включёнными nullable-аннотации, избегайте `!` без необходимости.
- Публичные контракты описывайте интерфейсами; регистрацию зависимостей размещайте в `Extensions.cs` соответствующего проекта.
- Не коммитьте секреты. Локальные значения храните в `.env` или user secrets.
- Новое поведение сопровождайте тестами.

## Ветки и коммиты

- Создавайте ветку от `main`: `feature/<short-name>`, `fix/<short-name>` или `docs/<short-name>`.
- Используйте [Conventional Commits](https://www.conventionalcommits.org/):
  `feat: ...`, `fix: ...`, `refactor: ...`, `test: ...`, `docs: ...`, `chore: ...`.
- Делайте коммиты атомарными, а историю перед PR — линейной (rebase).

## Тесты

```bash
dotnet test TodoApi.slnx
```

- Юнит- и интеграционные тесты должны проходить без реальной БД и Docker.
- Изменения в API, валидации или бизнес-логике сопровождайте тестами в соответствующем проекте.
- Отчёт о покрытии:

```bash
dotnet test TodoApi.slnx --collect:"XPlat Code Coverage"
```

## Миграции EF Core

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add <MigrationName> \
  --project src/TodoApi.DataAccess/TodoApi.DataAccess.csproj \
  --startup-project src/TodoApi.WebApi/TodoApi.WebApi.csproj \
  --output-dir Migrations
```

- Не редактируйте уже применённые миграции — создавайте новую.
- Проверяйте сгенерированный `AppDbContextModelSnapshot.cs`.
- В Docker миграции применяет отдельный сервис `migrator`.

## API-тесты (Bruno)

Коллекция находится в `api-tests/bruno`, окружение `Local` указывает на `http://localhost:5000`.
Значения `token`, `noteId` и `taskId` хранятся локально и не коммитятся.

## Pull request

- Опишите проблему и решение, привяжите связанные issue.
- Убедитесь, что `dotnet build` и `dotnet test` проходят локально и в CI.
- Обновите README и docs, если меняется поведение или структура проекта.
- Держите PR небольшим и сфокусированным, отвечайте на замечания ревьюера.

## Лицензия

Проект распространяется под лицензией [MIT](LICENSES\MIT.txt)
Отправляя PR, вы соглашаетесь, что ваш вклад распространяется под той же лицензией.
а так же с тем что вам явно нечего делать сегодня :<
