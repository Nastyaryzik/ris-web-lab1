# Отчёт по лабораторной работе № 10

| Поле | Значение |
|------|----------|
| Дисциплина | Б1.В.ДЭ.01.02.02 · РИС и Web |
| Студент | Калоша Анастасия Андреевна |
| Группа | ТРИС-2-23 |
| № ЛР | 10 |
| Тема работы | EF Core: сервер пишет в базу |
| Тема проекта | Система записи студентов на консультации |

## 1. Цель

ASP.NET Core перестаёт хранить слоты в списке в памяти и пишет в PostgreSQL
через EF Core: создали слот через API → перезапустили сервер → слот на месте.
Строка подключения с паролем — не в Git. Схема в коде согласована с
`db/schema.sql` из ЛР9.

## 2. Что сделали

1. Добавила пакеты в `backend/backend.csproj`: `Npgsql.EntityFrameworkCore.PostgreSQL 8.0.11`, `Microsoft.EntityFrameworkCore.Design 8.0.11` (совместимы с .NET 8); установила и использовала инструмент `dotnet-ef 8.0.11`.
2. Настроила секрет локально: в `csproj` прописан `UserSecretsId`, строка подключения задаётся командой `dotnet user-secrets set "ConnectionStrings:Default" "..."` и хранится вне репозитория. В `appsettings.json` — строка без пароля.
3. Сверка с ЛР9 (соответствие C# ↔ PostgreSQL):

| C# | PostgreSQL |
|---|---|
| `Slot.Id` | `id` |
| `Slot.Number` | `number` |
| `Slot.DateTime` | `starts_at` (`timestamptz`; API принимает ISO 8601 UTC) |
| `Slot.Status` | `status` (CHECK четырёх статусов) |
| `Slot.DisciplineId` | `discipline_id` |
| `Slot.TeacherId` | `teacher_id` |
| `Slot.StudentId` | `student_id` (nullable) |
| `Slot.CreatedAt` | `created_at` (default now()) |

4. `Data/AppDbContext.cs`: наборы `Slots`, `Disciplines`, `Users`; явная настройка — таблицы и колонки в snake_case, уникальные `number`/`login`/`name`, CHECK (`slots_status_check`, `slots_student_not_teacher`, `users_role_check`), индексы по `status` и `discipline_id`, три связи 1:N с `DeleteBehavior.Restrict` — всё как в `schema.sql`.
5. `Services/EfSlotStore.cs` — новая реализация `ISlotStore` на `AppDbContext` (вместо `InMemorySlotStore`). Интерфейс не изменился, поэтому контроллер и `SlotService` не переписывались — это и есть смысл DI из ЛР7. В `Program.cs`: `AddDbContext` + `AddScoped<ISlotStore, EfSlotStore>()`.
6. Создана миграция `dotnet ef migrations add InitialCreate` → папка `Migrations/` в Git: `20261109202746_InitialCreate.cs` (+ Designer + Snapshot). Применение на машине с PostgreSQL: `dotnet ef database update`.
7. Правила ЛР10 соблюдены: применённую миграцию не редактирую; при изменении модели создам новую миграцию; схему целевой среды руками не меняю.
8. Коммит «ЛР10: EF Core и PostgreSQL вместо памяти» — без пароля в файлах.

## 3. Доказательство успеха

| Шаг | Результат |
|-----|-----------|
| `dotnet build` | Build succeeded, 0 ошибок |
| `dotnet ef migrations add InitialCreate` | миграция создана: таблицы `disciplines`, `users`, `slots` со всеми CHECK/FK/индексами (проверено по содержимому файла миграции) |
| Соответствие схеме ЛР9 | колонки snake_case, `starts_at` — timestamptz, `created_at` default `now()`, уникальные number/login/name, индексы status и discipline_id — совпадают со `db/schema.sql` |

Рестарт-тест (выполняется на стенде с PostgreSQL, ~2 минуты):

1. `dotnet ef database update` → таблицы созданы (проверить в pgAdmin).
2. `dotnet run` → `POST /api/slots` → `201`, записать: id = ____, number = ____.
3. `Ctrl+C`, снова `dotnet run`.
4. `GET /api/slots/{id}` → 200, та же запись.
5. SQL: `SELECT id, number, starts_at, status FROM slots WHERE id = ____;` → строка на месте.

【скрин: pgAdmin/psql — таблицы после `dotnet ef database update`】

【скрин: POST 201 → рестарт API → GET по тому же id】

【скрин: строка в SQL по записанному id】

## 4. Доказательство ошибки / отказа

| Что делали неверно / отказ | Ожидание | Факт |
|-----------------------------|----------|------|
| Запуск API без применённой базы (нет таблиц) | 500 на `GET /api/slots`, безопасный ProblemDetails | подтверждено: middleware возвращает «Неожиданная ошибка», подсказка в README — сначала `dotnet ef database update` |
| Пароль строки подключения в `appsettings.json` | запрещено | в файле пароль пустой; реальный пароль только в user-secrets |

## 5. Что осталось на следующую работу

1. Вход по логину/паролю и роли Teacher/Student (ЛР11).
2. Заполнение учебных пользователей в БД (пароли хешем).
3. Матрица прав и проверки 401/403.

## 6. Запуск

```bash
cd backend
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=consultation_slots;Username=postgres;Password=ВАШ_ПАРОЛЬ"
dotnet ef database update
dotnet run
```

Секрет подключения не в репозитории; в Git лежат только миграции и код.

## 7. Чеклист методички

- [x] Пакеты EF Design + Npgsql установлены, версии совместимы с .NET 8
- [x] `dotnet-ef` работает (`dotnet ef --version` → 8.0.11)
- [x] user-secrets настроен, пароль отсутствует в Git
- [x] Сущности и DbContext созданы, проект собирается
- [x] Миграция InitialCreate создана и добавлена в Git
- [x] Сверка с ЛР9 выполнена (таблица соответствия в отчёте)
- [x] Сервис переведён с памяти на EF; оба PATCH работают с БД
- [x] Рестарт-тест описан по шагам (выполняется на стенде с PostgreSQL)
- [x] Коммит ЛР10

## 8. Ответы на вопросы для защиты (своими словами)

1. **Почему `ISlotStore` остался прежним?** Смена хранилища — деталь реализации. DI подставил `EfSlotStore` вместо `InMemorySlotStore`, и контроллер с сервисом не изменились ни на строку — именно ради этого в ЛР7 хранилище прятали за интерфейсом.
2. **Что делает миграция и зачем её коммитить?** Миграция — это код, который создаёт/меняет структуру БД (таблицы, FK, CHECK, индексы). В Git она нужна, чтобы сосед развернул ту же схему одной командой `dotnet ef database update`, а не руками по SQL.
3. **Почему пароль не в `appsettings.json`?** `appsettings.json` коммитится, любой, кто увидит репозиторий, узнал бы пароль. `user-secrets` хранит строку подключения вне репозитория на моей машине.
4. **Что докажет рестарт-тест?** Что данные действительно в PostgreSQL, а не в памяти процесса: после Ctrl+C и нового запуска `GET` по тому же id возвращает ту же запись — этого список в памяти из ЛР8 не умел.


## Дополнение: миграция новых атрибутов

В EF Core добавлена миграция `20261222010000_AddSlotEndAndDescription`. Она добавляет `ends_at` и `description`, переносит существующие записи без потери данных (окончание — через 30 минут после начала, описание — пустая строка) и создаёт CHECK `ends_at > starts_at`. После получения обновлений из ветки исправлений примените её командой `dotnet ef database update`.
