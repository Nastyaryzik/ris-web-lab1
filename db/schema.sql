-- ============================================================
-- ЛР9 · Схема PostgreSQL проекта «Запись на консультацию»
-- ============================================================
DROP TABLE IF EXISTS slots CASCADE;
DROP TABLE IF EXISTS users CASCADE;
DROP TABLE IF EXISTS disciplines CASCADE;

CREATE TABLE disciplines (
    id serial PRIMARY KEY,
    name text NOT NULL UNIQUE
);

CREATE TABLE users (
    id serial PRIMARY KEY,
    name text NOT NULL,
    login text NOT NULL UNIQUE,
    password_hash text NOT NULL,
    role text NOT NULL CHECK (role IN ('Teacher', 'Student')),
    is_admin boolean NOT NULL DEFAULT false
);

CREATE TABLE slots (
    id serial PRIMARY KEY,
    number text NOT NULL UNIQUE,
    starts_at timestamptz NOT NULL,
    ends_at timestamptz NOT NULL,
    description varchar(2000) NOT NULL DEFAULT '',
    status text NOT NULL CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled')),
    discipline_id int NOT NULL REFERENCES disciplines (id),
    teacher_id int NOT NULL REFERENCES users (id),
    student_id int REFERENCES users (id),
    created_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT slots_student_not_teacher CHECK (student_id IS NULL OR student_id <> teacher_id),
    CONSTRAINT slots_time_range_check CHECK (ends_at > starts_at)
);

CREATE INDEX slots_status_idx ON slots (status);
CREATE INDEX slots_discipline_id_idx ON slots (discipline_id);
