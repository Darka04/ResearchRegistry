# Research Registry API

**Тема:** Research Registry API: реестр научных публикаций и цитирований
**Автор:** Begaly Daryn
**Итоговый проект, Билет №14**

REST API на **ASP.NET Core 8**, **Entity Framework Core** и **PostgreSQL**. Хранит авторов, публикации и ссылки одних публикаций на другие, считает наукометрию автора (число публикаций, цитирований, h-индекс).

## Содержание

1. [Постановка задачи и выбор технологии](#1-постановка-задачи-и-выбор-технологии)
2. [Архитектура и реализация](#2-архитектура-и-реализация)
3. [Функциональность и качество кода](#3-функциональность-и-качество-кода)
4. [Тестирование и документация](#4-тестирование-и-документация)

---

## 1. Постановка задачи и выбор технологии

### 1.1. Описание проекта

**Цель.** Дать научной организации единое место, где учитываются публикации, их авторы и ссылки одних работ на другие.

**Для кого.**
- научный отдел и библиотека вуза или института, ведущие учёт публикаций;
- исследователи, которым нужна собственная наукометрия;
- внешние клиенты (веб-интерфейс, интеграции): сервис отдаёт чистый REST API.

**Какую задачу решает.** Вместо разрозненных таблиц ведётся структурированный реестр. В нём можно найти публикацию по названию и году, увидеть авторов и тех, кто на неё ссылается, и получить показатели автора: число публикаций, суммарное цитирование и h-индекс.

### 1.2. Функции и пользовательские сценарии

| № | Сценарий | Эндпоинт |
|---|---|---|
| 1 | Завести, изменить, удалить автора | `POST /api/authors`, `PUT /api/authors/{id}`, `DELETE /api/authors/{id}` |
| 2 | Посмотреть список авторов или одного автора | `GET /api/authors`, `GET /api/authors/{id}` |
| 3 | Узнать статистику автора: публикации, цитирования, h-индекс | `GET /api/authors/{id}/stats` |
| 4 | Добавить, изменить, удалить публикацию с привязкой к авторам | `POST /api/publications`, `PUT /api/publications/{id}`, `DELETE /api/publications/{id}` |
| 5 | Найти публикации по названию и году, листать по страницам | `GET /api/publications?search=&year=&page=&pageSize=` |
| 6 | Посмотреть публикацию с авторами и числом цитирований | `GET /api/publications/{id}` |
| 7 | Зарегистрировать, что одна работа ссылается на другую | `POST /api/citations` |
| 8 | Увидеть, кто цитирует работу | `GET /api/publications/{id}/citations` |
| 9 | Увидеть список литературы работы (на кого ссылается она сама) | `GET /api/publications/{id}/references` |
| 10 | Удалить ошибочное цитирование | `DELETE /api/citations/{id}` |

**Бизнес-правила:**
- у публикации минимум один автор, все указанные авторы должны существовать;
- ORCID автора и DOI публикации уникальны (конфликт возвращается как `409`);
- публикация не может цитировать саму себя;
- публикация не может цитировать более позднюю по году;
- одно и то же цитирование нельзя зарегистрировать дважды;
- h-индекс считается по числу цитирований публикаций автора.

### 1.3. Почему ASP.NET Core

- Задача классическая: CRUD с реляционной моделью (авторы ↔ публикации ↔ цитирования). EF Core и LINQ выражают связи и запросы кратко, а строгая типизация C# ловит ошибки ещё при компиляции.
- В ASP.NET Core из коробки есть внедрение зависимостей, валидация моделей по атрибутам, `ProblemDetails` (RFC 7807) для единого формата ошибок и интеграция со Swagger. Это закрывает требования к слоям, DTO и документации без самописных обвязок. В Go для того же пришлось бы отдельно подбирать ORM, валидатор и контейнер зависимостей.
- Асинхронная работа с БД (`async/await`, `CancellationToken`) встроена в EF Core.
- Интерфейсы между слоями позволяют тестировать бизнес-логику заглушками (Moq) без реальной базы.
- Хорошая поддержка в VS Code (C# Dev Kit) и зрелая экосистема.

### 1.4. Участники группы и роли

| Участник | Роли |
|---|---|
| **Begaly Daryn** | Проект выполнен индивидуально: проектирование архитектуры и БД, слои данных, сервисов и API, валидация и обработка ошибок, модульные тесты, документация, ведение репозитория |

---

## 2. Архитектура и реализация

### 2.1. Разделение на слои

```
HTTP-запрос
   │
   ▼
Controllers    только HTTP: маршруты, коды ответа, привязка DTO (без SQL и DbContext)
   │
   ▼
Services       бизнес-логика, правила предметной области, преобразование Entity ↔ DTO
   │
   ▼
Repositories   доступ к данным (EF Core); единственный слой, где есть AppDbContext
   │
   ▼
AppDbContext → PostgreSQL
```

Структура проекта:

```
ResearchRegistry/
├── ResearchRegistry.sln
├── README.md
├── requests.http              готовые запросы для REST Client (VS Code)
├── docker-compose.yml         PostgreSQL в Docker (необязательный вариант)
├── .env.example               шаблон пароля для docker-compose
├── .gitignore
├── db/
│   ├── init.sql               схема БД
│   └── seed.sql               демо-данные
├── src/ResearchRegistry.Api/
│   ├── Program.cs             DI, Swagger, обработчик ошибок
│   ├── appsettings.json       строка подключения без пароля
│   ├── Controllers/           AuthorsController, PublicationsController, CitationsController
│   ├── Services/              интерфейсы и реализации, HIndexCalculator
│   ├── Repositories/          интерфейсы и реализации доступа к данным
│   ├── Models/                сущности БД
│   ├── Dtos/                  модели запросов и ответов, валидация
│   ├── Data/                  AppDbContext
│   └── Infrastructure/        исключения и глобальный обработчик ошибок
└── tests/ResearchRegistry.Tests/   модульные тесты (xUnit + Moq)
```

### 2.2. REST API и CRUD по связанным сущностям

Полный CRUD реализован для **авторов** и **публикаций** (связаны отношением «многие ко многим»), плюс ресурс **цитирований**. Ресурсные URL вида `/api/publications/{id}`, методы GET, POST, PUT, DELETE.

**Авторы** `/api/authors`

| Метод | URL | Описание | Успех | Ошибки |
|---|---|---|---|---|
| GET | `/api/authors` | Список авторов | 200 | |
| GET | `/api/authors/{id}` | Автор по id | 200 | 404 |
| GET | `/api/authors/{id}/stats` | Статистика автора | 200 | 404 |
| POST | `/api/authors` | Создать | 201 + `Location` | 400, 409 |
| PUT | `/api/authors/{id}` | Обновить | 200 | 400, 404, 409 |
| DELETE | `/api/authors/{id}` | Удалить | 204 | 404 |

**Публикации** `/api/publications`

| Метод | URL | Описание | Успех | Ошибки |
|---|---|---|---|---|
| GET | `/api/publications` | Список с поиском, фильтром по году и пагинацией | 200 | 400 |
| GET | `/api/publications/{id}` | Публикация с авторами и числом цитирований | 200 | 404 |
| GET | `/api/publications/{id}/citations` | Кто цитирует публикацию | 200 | 404 |
| GET | `/api/publications/{id}/references` | На кого она ссылается | 200 | 404 |
| POST | `/api/publications` | Создать | 201 + `Location` | 400, 409 |
| PUT | `/api/publications/{id}` | Обновить, включая список авторов | 200 | 400, 404, 409 |
| DELETE | `/api/publications/{id}` | Удалить вместе с цитированиями | 204 | 404 |

**Цитирования** `/api/citations`

| Метод | URL | Описание | Успех | Ошибки |
|---|---|---|---|---|
| GET | `/api/citations/{id}` | Цитирование по id | 200 | 404 |
| POST | `/api/citations` | Зарегистрировать: «citing» ссылается на «cited» | 201 + `Location` | 400, 404, 409 |
| DELETE | `/api/citations/{id}` | Удалить | 204 | 404 |

### 2.3. Реальная СУБД, связи и схема

Используется **PostgreSQL**. Схема создаётся скриптом [`db/init.sql`](db/init.sql), демо-данные добавляет [`db/seed.sql`](db/seed.sql).

```mermaid
erDiagram
    AUTHORS ||--o{ PUBLICATION_AUTHORS : "пишет"
    PUBLICATIONS ||--o{ PUBLICATION_AUTHORS : "имеет авторов"
    PUBLICATIONS ||--o{ CITATIONS : "citing (цитирует)"
    PUBLICATIONS ||--o{ CITATIONS : "cited (цитируется)"

    AUTHORS {
        int id PK
        string full_name
        string affiliation
        string orcid UK
    }
    PUBLICATIONS {
        int id PK
        string title
        string abstract
        int year
        string doi UK
        string journal
        timestamptz created_at
    }
    PUBLICATION_AUTHORS {
        int publication_id PK
        int author_id PK
    }
    CITATIONS {
        int id PK
        int citing_publication_id FK
        int cited_publication_id FK
        timestamptz created_at
    }
```

Внешние ключи: `publication_authors` → `authors`, `publications`; `citations` → `publications` (дважды). В БД заданы `UNIQUE` (ORCID, DOI, пара цитирования), `CHECK` (год 1500–2100, запрет самоцитирования) и каскадное удаление связей.

### 2.4. Внедрение зависимостей

Все зависимости передаются через конструкторы по интерфейсам (`IAuthorService`, `IAuthorRepository` и т. д.) и регистрируются в `Program.cs` через `AddScoped`. Внутри классов зависимости не создаются через `new`.

### 2.5. DTO отделены от сущностей БД

Сущности лежат в `Models/`, модели запросов и ответов (`*Request`, `*Response`) в `Dtos/`. Наружу сущности не отдаются, преобразование выполняется в `Dtos/Mappings.cs`.

### 2.6. Асинхронность и контекст запроса

Все операции с БД асинхронные (`async/await`, `ToListAsync`, `SaveChangesAsync`). `CancellationToken` запроса пробрасывается от контроллера через сервис и репозиторий до EF Core, поэтому оборванный клиентом запрос отменяется и в БД.

---

## 3. Функциональность и качество кода

### 3.1. Сборка и запуск по инструкции

**Требования**
- Windows 11, VS Code с расширениями **C# Dev Kit** и **REST Client**
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) или новее (целевая платформа `net8.0`)
- PostgreSQL 14 или новее и pgAdmin

Проверка версий:

```powershell
dotnet --version
dotnet --list-runtimes     # должна быть строка Microsoft.AspNetCore.App 8.x или новее
git --version
```

**Шаг 1. Создать базу данных (pgAdmin)**

1. Откройте pgAdmin, введите пароль пользователя `postgres`.
2. Правой кнопкой по **Databases**, затем **Create → Database…**, имя `research_registry`, **Save**.
3. Правой кнопкой по `research_registry`, затем **Query Tool**.
4. Значок папки (Open File), выберите `db/init.sql`, нажмите **F5**.
5. Тем же способом выполните `db/seed.sql` (демо-данные, необязательно).

*Через командную строку* (если `psql` доступен):

```powershell
$env:PGCLIENTENCODING = "UTF8"
psql -U postgres -c "CREATE DATABASE research_registry;"
psql -U postgres -d research_registry -f db/init.sql
psql -U postgres -d research_registry -f db/seed.sql
```

*Через Docker* (если установлен Docker Desktop):

```powershell
Copy-Item .env.example .env      # задайте POSTGRES_PASSWORD в файле .env
docker compose up -d
```

**Шаг 2. Передать пароль приложению**

Пароль не хранится в коде. Он записывается в защищённое хранилище `user-secrets` на вашем компьютере:

```powershell
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=research_registry;Username=postgres;Password=ВАШ_ПАРОЛЬ" --project src/ResearchRegistry.Api
```

**Шаг 3. Собрать и запустить** (терминал в корне проекта)

```powershell
dotnet restore
dotnet build
dotnet run --project src/ResearchRegistry.Api
```

Адрес API: <http://localhost:5080>. Корень сайта перенаправляет на Swagger UI: <http://localhost:5080/swagger>. Остановка сервера: `Ctrl+C`.

### 3.2. Проверка входных данных

Некорректный запрос отклоняется с кодом `400` и понятным сообщением по каждому полю:

| Поле | Правило |
|---|---|
| `fullName` автора | обязательно, 2–200 символов |
| `orcid` | формат `0000-0000-0000-0000` |
| `title` публикации | обязательно, 3–500 символов |
| `year` | 1500–2100 |
| `doi` | формат `10.xxxx/идентификатор` |
| `authorIds` | минимум один автор |
| `page`, `pageSize` | 1–10000 и 1–100 |

Пример ответа на запрос `POST /api/authors` с телом `{"fullName":"А","orcid":"123"}`:

```json
{
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "FullName": ["ФИО должно содержать от 2 до 200 символов."],
    "Orcid": ["ORCID должен иметь формат 0000-0000-0000-0000."]
  }
}
```

Бизнес-правила (несуществующий автор, самоцитирование, цитирование более поздней работы) проверяются в сервисах и также дают `400`.

### 3.3. Коды ответа

| Код | Когда |
|---|---|
| 200 | успешное чтение и обновление |
| 201 | ресурс создан, заголовок `Location` указывает на него |
| 204 | успешное удаление |
| 400 | не прошла валидация или нарушено бизнес-правило |
| 404 | ресурс не найден |
| 409 | дубликат ORCID, DOI или цитирования |
| 500 | внутренняя ошибка (подробности только в логах) |

Ошибка никогда не возвращается с кодом `200`.

### 3.4. Централизованная обработка ошибок

Все исключения обрабатываются в одном месте, `Infrastructure/GlobalExceptionHandler.cs`, и возвращаются в едином формате `application/problem+json` (RFC 7807):

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Ресурс не найден",
  "status": 404,
  "detail": "Публикация с id=99 не найдена."
}
```

Для внутренних ошибок (`500`) клиенту отдаётся общий текст, детали записываются в лог.

### 3.5. Конфигурация и секреты

- `appsettings.json` содержит строку подключения **без пароля**.
- Пароль хранится в `user-secrets` (или в переменной окружения `ConnectionStrings__Default`), для Docker в файле `.env`.
- `.env`, `secrets.json`, `bin/` и `obj/` исключены через `.gitignore`. Паролей в репозитории нет.

### 3.6. Качество кода

- единый стиль C# (включены `Nullable` и `ImplicitUsings`), понятные имена, по одному классу на файл;
- слои изолированы интерфейсами, бизнес-логика не зависит от HTTP и EF Core;
- нет закомментированного мёртвого кода.

---

## 4. Тестирование и документация

### 4.1. Документация API (Swagger / OpenAPI)

Swagger UI доступен по адресу <http://localhost:5080/swagger>. Описаны все эндпоинты: у каждого есть описание, формат запроса и ответа и возможные коды (`ProducesResponseType`, XML-комментарии). Через Swagger можно сразу выполнять запросы: выберите эндпоинт, нажмите **Try it out**, затем **Execute**.

### 4.2. Модульные тесты

Тесты бизнес-логики написаны на **xUnit** с заглушками репозиториев (**Moq**), база данных для них не нужна. Всего **33 теста**:

| Файл | Тестов | Что проверяют |
|---|---|---|
| `HIndexCalculatorTests` | 7 | расчёт h-индекса |
| `AuthorServiceTests` | 9 | 404, конфликт ORCID, обрезка строк, обновление, удаление, статистика |
| `PublicationServiceTests` | 8 | отсутствующие авторы, конфликт DOI, нормализация DOI, замена авторов, удаление |
| `CitationServiceTests` | 9 | самоцитирование, цитирование более поздней работы, дубликат, 404, удаление |

Запуск:

```powershell
dotnet test
```

Ожидаемый результат: `всего: 33; сбой: 0; успешно: 33`. В VS Code тесты также запускаются через значок **Testing** (колба) в левой панели.

### 4.3. Примеры запросов

**Готовый набор.** Файл [`requests.http`](requests.http) открывается в VS Code с расширением REST Client: над каждым запросом нажмите **Send Request**. В набор входят и негативные сценарии (400, 404, 409).

**Через PowerShell** (латиница в примерах, чтобы не зависеть от кодировки консоли):

```powershell
$base = "http://localhost:5080/api"

# Список публикаций с поиском и пагинацией
Invoke-RestMethod "$base/publications?search=&page=1&pageSize=10"

# Создать автора
Invoke-RestMethod -Method Post -Uri "$base/authors" -ContentType "application/json" `
  -Body '{"fullName":"Ivan Petrov","affiliation":"KazNU","orcid":"0000-0001-2345-6789"}'

# Создать публикацию (авторы с id 1 и 2)
Invoke-RestMethod -Method Post -Uri "$base/publications" -ContentType "application/json" `
  -Body '{"title":"New research work","year":2025,"doi":"10.1000/demo.1","authorIds":[1,2]}'

# Зарегистрировать цитирование: публикация 4 ссылается на публикацию 1
Invoke-RestMethod -Method Post -Uri "$base/citations" -ContentType "application/json" `
  -Body '{"citingPublicationId":4,"citedPublicationId":1}'

# Статистика автора: публикации, цитирования, h-индекс
Invoke-RestMethod "$base/authors/1/stats"
```

Пример ответа `GET /api/authors/1/stats` на демо-данных:

```json
{ "authorId": 1, "publicationsCount": 2, "totalCitations": 5, "hIndex": 2 }
```

### 4.4. Git

- Репозиторий ведётся небольшими коммитами с осмысленными сообщениями на английском в повелительном наклонении (`Add citation business rules`, `Fix DOI normalization`).
- Автор коммитов: Begaly Daryn.
- `.gitignore` исключает сборку (`bin/`, `obj/`), настройки IDE (`.vs/`, `.idea/`) и секреты (`.env`, `secrets.json`, `appsettings.*.local.json`).