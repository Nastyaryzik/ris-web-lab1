# ER-модель предметной области

Актуальная ER-модель проекта представлена ниже и подробно описана в
`docs/data-model.md` (поля, ключи, связи и проверка 3НФ).

## ER-диаграмма

```mermaid
erDiagram
    DISCIPLINE ||--o{ SLOT : "дисциплина"
    USER ||--o{ SLOT : "создаёт (teacher_id)"
    USER o|--o{ SLOT : "записывается (student_id)"

    DISCIPLINE {
        int id PK
        string name UK
    }
    USER {
        int id PK
        string name
        string login UK
        string password_hash
        string role
    }
    SLOT {
        int id PK
        string number UK
        datetime starts_at
        datetime ends_at
        string description
        string status
        int discipline_id FK
        int teacher_id FK
        int student_id FK "nullable"
        datetime created_at
    }
```


Связи:

- `disciplines.id → slots.discipline_id`: одна дисциплина — много слотов.
- `users.id → slots.teacher_id`: один преподаватель создаёт много слотов.
- `users.id → slots.student_id`: один студент может быть записан на много
  слотов; для свободного или ещё не подтверждённого слота поле допускает NULL.

В главной таблице хранится только внешний ключ `discipline_id`, а не название
дисциплины. Машинный PK `id` не заменяется человекочитаемым `number`.
