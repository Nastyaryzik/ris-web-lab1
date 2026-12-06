-- ============================================================
-- ЛР9 · Схема PostgreSQL проекта «Запись на консультацию»
-- Сущности соответствуют модели из docs/lab-02-er.md:
--   Discipline (справочник), User (пользователь), Slot (главный объект).
-- Имена в snake_case. Статусы курса: New, InProgress, Closed, Cancelled.
-- Пересоздание учебной схемы: DROP TABLE IF EXISTS ... CASCADE (вариант
-- из методички, только для учебной базы).
-- ============================================================

DROP TABLE IF EXISTS slots CASCADE;
DROP TABLE IF EXISTS users CASCADE;
DROP TABLE IF EXISTS disciplines CASCADE;

-- Справочник дисциплин: название хранится один раз (3НФ),
-- в слоте — только числовой FK discipline_id.
CREATE TABLE disciplines (
    id   serial       PRIMARY KEY,
    name text NOT NULL UNIQUE
);

-- Пользователи: преподаватели (создают слоты) и студенты (записываются).
-- Пароль хранится только в виде хеша (ASP.NET Identity V3), не открытым текстом.
CREATE TABLE users (
    id            serial       PRIMARY KEY,
    name          text         NOT NULL,
    login         text         NOT NULL UNIQUE,
    password_hash text         NOT NULL,
    role          text         NOT NULL CHECK (role IN ('Teacher', 'Student'))
);

-- Главный объект: слот консультации.
CREATE TABLE slots (
    id            serial      PRIMARY KEY,
    number        text        NOT NULL UNIQUE,
    starts_at     timestamptz NOT NULL,
    status        text        NOT NULL
                  CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled')),
    discipline_id int NOT NULL REFERENCES disciplines (id),
    teacher_id    int NOT NULL REFERENCES users (id),
    student_id    int         REFERENCES users (id),
    created_at    timestamptz NOT NULL DEFAULT now(),

    -- студент не может быть записан на слот, который сам же и ведёт
    CONSTRAINT slots_student_not_teacher CHECK (student_id IS NULL OR student_id <> teacher_id)
);

-- Индексы обязательного набора.
-- slots_status_idx ускоряет выборку свободных слотов:
--   SELECT ... FROM slots WHERE status = 'New' ORDER BY starts_at;
CREATE INDEX slots_status_idx ON slots (status);

-- slots_discipline_id_idx ускоряет фильтр по дисциплине (ТЗ: студент смотрит
-- свободные слоты по выбранной дисциплине) и JOIN со справочником.
CREATE INDEX slots_discipline_id_idx ON slots (discipline_id);
