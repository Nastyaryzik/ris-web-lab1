# Система записи студентов на консультации

Учебный проект курса «РИС и Web» (Б1.В.ДЭ.01.02.02, КГЭУ, 2026/2027).
Тема №3 — «Запись на консультацию»: преподаватель создаёт слоты консультаций,
студент записывается на свободный слот.

Студент: Калоша Анастасия Андреевна, группа ТРИС-2-23.

## Стек

- Vue 3 + Vite (JavaScript) — клиент, `frontend/`
- ASP.NET Core — API, `backend/` (каркас с ЛР7)
- PostgreSQL — база данных (`db/`, миграции EF Core)

## Запуск клиента (ЛР3)

```bash
cd frontend
npm install
npm run dev
```

Открыть адрес Vite, обычно `http://localhost:5173`.

Экраны: список слотов, создание слота, вход. Справочник дисциплин загружается
из API; в mock-режиме используются учебные данные в памяти вкладки.

## Запуск сервера (ЛР7)

```bash
cd backend
dotnet restore
dotnet run
```

- API: `http://localhost:5000`
- Swagger: `http://localhost:5000/swagger` (режим Development)
- `GET /health` → `200` и `ok`

## Маршруты API (ЛР8, контракт из `docs/lab-02-api.md`)

| Метод и путь | Успех | Ошибки | Назначение |
|---|---|---|---|
| `POST /api/slots` | 201 | 400, 401, 403 | создать слот (тело: `dateTime`, `disciplineId`; преподаватель берётся из сессии) |
| `GET /api/disciplines` | 200 | 401 | получить справочник дисциплин для формы и фильтра |
| `GET /api/slots` | 200 (массив или `[]`) | 401 | список слотов текущего пользователя |
| `GET /api/slots/{id}` | 200 | 401, 403, 404 | один доступный пользователю слот |
| `PATCH /api/slots/{id}/student` | 200 | 401, 403, 404, 409 | текущий студент записывается на слот (`studentId` берётся из сессии и проверяется сервером) |
| `PATCH /api/slots/{id}/status` | 200 | 401, 403, 404, 409 | сменить статус с проверкой роли и владельца (`{"status": "Closed"}`) |

Статусы: `New` (свободен) → `InProgress` (записан студент) → `Closed`
(проведена) / `Cancelled` (отменён); `InProgress → New` — студент отменил
запись. Прямой перевод в `InProgress` через `/status` запрещён — только через
`/student` (иначе `409`). `DELETE` на курсе не используется.

Коллекция запросов: `docs/api-collection/slots.postman_collection.json`
(19 запросов; коллекция сама рассчитывает дату на неделю вперёд, получает `studentId` из ответа входа и проверяет 201/400/401/403/404/409. Cookie сохраняется в Cookie Jar).

Ограничения именно этапа ЛР8 (до ЛР10):

- на этапе ЛР8 данные слотов хранились **в памяти**; начиная с ЛР10 используется PostgreSQL;
- `/health` — только доступность процесса (liveness), не проверка создания.

## База данных (ЛР9)

Файлы в `db/`: `schema.sql` (таблицы, PK/FK, CHECK статусов, индексы),
`seed.sql` (учебные данные: 3 пользователя, 4 дисциплины, 5 слотов со всеми
четырьмя статусами), `queries.sql` (фильтр, сортировка, JOIN, GROUP BY,
проверка CHECK).

**Важно: SQL-сценарий ЛР9 и EF Core используют разные пустые базы.** Не запускайте
`schema.sql` в базе API перед миграциями: скрипт создаёт те же таблицы, и EF Core
не сможет применить InitialCreate поверх уже созданной схемы.

Для отдельной демонстрации SQL-скриптов ЛР9:

```bash
createdb consultation_slots_lab9
psql -d consultation_slots_lab9 -f db/schema.sql
psql -d consultation_slots_lab9 -f db/seed.sql
psql -d consultation_slots_lab9 -f db/queries.sql
```

Пароль БД вводится интерактивно или задаётся локально — в Git его нет.
Повторный запуск `schema.sql` пересоздаёт учебные таблицы
(`DROP TABLE IF EXISTS ... CASCADE`). В `db/` нет дампов с паролями.

## API пишет в PostgreSQL (ЛР10, EF Core)

Хранилище слотов — `backend/Services/EfSlotStore.cs` через `AppDbContext`
(сущности повторяют `db/schema.sql`: snake_case, CHECK статусов, индексы).
После перезапуска API данные остаются в базе.

Пакеты уже добавлены в `backend/backend.csproj`
(`Npgsql.EntityFrameworkCore.PostgreSQL`, `Microsoft.EntityFrameworkCore.Design`).

Пароль задаётся локально через user-secrets (в репозиторий не попадает):

```bash
cd backend
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=consultation_slots;Username=postgres;Password=ВАШ_ПАРОЛЬ"
```

Создание базы для API и применение уже существующей миграции:

```bash
createdb consultation_slots
cd backend
dotnet ef database update
dotnet run
```

Миграция `InitialCreate` уже находится в `backend/Migrations/`; повторно
создавать её командой `migrations add` не нужно.

Рестарт-тест: создать слот через POST → записать `id`/`number` → Ctrl+C →
`dotnet run` → `GET /api/slots/{id}` возвращает ту же запись. В БД:

```sql
SELECT id, number, starts_at, status FROM slots WHERE id = ...;
```

## Вход и права (ЛР11)

Выбор учебной работы: вход по **cookie** (`slotSession`, HttpOnly,
SameSite=Lax); JWT не используется. С ЛР11 все маршруты `/api/slots` требуют
входа: без сессии — `401`, при недостаточных правах — `403` (матрица ролей:
`docs/role-matrix.md`). Преподаватель создаёт слот **от своего имени** —
поле `teacherId` из тела запроса больше не используется (уточнение контракта
ЛР2 после появления авторизации). Пароли проверяет `PasswordHasher`
из ASP.NET Identity (PBKDF2 + соль); в БД лежит только hash.

Учебные учётки (создаются автоматически при старте API, если БД пуста):

| Логин | Роль | Пароль |
|-------|------|--------|
| `smirnova` | преподаватель | `teacher123` |
| `kuznetsov` | преподаватель | `teacher123` |
| `kalosha` | студент | `student123` |

Ограничения: сессии хранятся в памяти API — после рестарта сервера нужно
войти заново. В режиме `VITE_USE_MOCK=true` пользователь и слоты хранятся
только в памяти вкладки. Для проверки реального стенда создайте `frontend/.env`
на основе `.env.example`, задайте `VITE_USE_MOCK=false`, затем перезапустите Vite.

## Справочник дисциплин и интерфейс

`GET /api/disciplines` возвращает список `{ id, name }` для вошедшего пользователя.
Форма создания предлагает выбрать название дисциплины; список слотов показывает
названия дисциплин и русские подписи статусов. Для преподавателя доступны фильтры
по дисциплине и статусу. Запись на слот выполняется атомарным обновлением строки:
при двух одновременных запросах только один студент получит успешную запись.

## Проверка сборки

Из корня репозитория:

```bash
cd frontend
npm ci
npm run build
cd ../backend
dotnet restore
dotnet build --no-restore
```

GitHub Actions при push и Pull Request собирает Vue и ASP.NET Core. Backend job также поднимает временную PostgreSQL, применяет миграцию и выполняет smoke-проверки API: вход, создание, запись, отмена, 401/403/409, CORS и сохранение записи после перезапуска API.
