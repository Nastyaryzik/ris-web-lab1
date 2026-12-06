# Архитектура

## Схема из трёх узлов

```text
Vue 3 + Vite             ASP.NET Core              PostgreSQL
localhost:5173  ───────►  localhost:5000  ───────►  обычно :5432
                  HTTP                    запросы к БД
```
