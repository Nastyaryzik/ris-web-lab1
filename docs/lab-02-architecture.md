# Архитектура

## Схема из трёх узлов

```text
Vue 3 + Vite             ASP.NET Core              PostgreSQL
localhost:5173  ───────► localhost:5000  ───────► localhost:5432
                  HTTP                    Npgsql / EF Core
```

**Архитектура web-ИС семестра.** Браузер работает только с API. Сервер
проверяет авторизацию, права и правила предметной области, затем обращается
к PostgreSQL через EF Core и Npgsql. Прямого соединения браузера с БД нет.

- Vue: список слотов, создание слота, вход.
- ASP.NET Core: HTTP API, cookie-аутентификация, валидация и бизнес-правила.
- PostgreSQL: пользователи, дисциплины и слоты.

Адреса: Vue — `http://localhost:5173`, API — `http://localhost:5000`,
PostgreSQL — обычно `localhost:5432`. Порядок запуска — в корневом README.
