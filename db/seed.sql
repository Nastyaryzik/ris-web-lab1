-- ============================================================
-- ЛР9 · Учебные данные «Запись на консультацию».
-- Минимум методички: 2+ пользователя, 2+ строки справочника,
-- 4 статуса представлены. Здесь: 2 преподавателя + 1 студент,
-- 4 дисциплины, 5 слотов со всеми четырьмя статусами.
-- Пароли учебных учёток (можно указывать в README): teacher123 / student123.
-- В таблице лежит hash (ASP.NET Identity V3), а не сам пароль.
-- ============================================================

INSERT INTO users (id, name, login, password_hash, role) VALUES
    (1, 'Смирнова Ольга Ивановна',        'smirnova',  'AQAAAAIAAYagAAAAEM3jg+7o7npEAK33oV9xbxdT/Su1SU8Q55eqCemNdJ42jTcvYY07G3qcDeedIKcJO8N/AIcYbH2jy4dAmM1fxwd2e9CjhzQU/Jdjt33t9WFW', 'Teacher'),
    (2, 'Кузнецов Дмитрий Сергеевич',     'kuznetsov', 'AQAAAAIAAYagAAAAEM3jg+7o7npEAK33oV9xbxdT/Su1SU8Q55eqCemNdJ42jTcvYY07G3qcDeedIKcJO8N/AIcYbH2jy4dAmM1fxwd2e9CjhzQU/Jdjt33t9WFW', 'Teacher'),
    (3, 'Калоша Анастасия Андреевна',     'kalosha',   'AQAAAAIAAYagAAAAEHA7Cj1q11tkmiit3n2DxiXbmDynhnLyrSC85LD2q0vYiHaztAygpzC6+noGQgkTlSpP0zW7L8Vf+kM0cBrpnd71B1QAEJmFuKEWyTC6dt2F', 'Student');
SELECT setval('users_id_seq', (SELECT MAX(id) FROM users));

INSERT INTO disciplines (id, name) VALUES
    (1, 'Веб-программирование'),
    (2, 'Базы данных'),
    (3, 'Операционные системы'),
    (4, 'Информационная безопасность');
SELECT setval('disciplines_id_seq', (SELECT MAX(id) FROM disciplines));

-- Слоты со всеми четырьмя статусами:
--   New (свободен), InProgress (записан студент),
--   Closed (проведена), Cancelled (отменён).
INSERT INTO slots (id, number, starts_at, status, discipline_id, teacher_id, student_id, created_at) VALUES
    (1, 'CON-2026-001', '2026-11-17 14:00:00+03', 'New',        1, 1, NULL,     '2026-11-09 10:00:00+03'),
    (2, 'CON-2026-002', '2026-11-18 10:30:00+03', 'InProgress', 2, 1, 3,        '2026-11-09 10:05:00+03'),
    (3, 'CON-2026-003', '2026-11-12 16:00:00+03', 'Closed',     1, 2, 3,        '2026-11-05 09:30:00+03'),
    (4, 'CON-2026-004', '2026-11-10 09:00:00+03', 'Cancelled',  3, 2, NULL,     '2026-11-04 12:00:00+03'),
    (5, 'CON-2026-005', '2026-11-24 18:00:00+03', 'New',        4, 1, NULL,     '2026-11-09 11:15:00+03');
SELECT setval('slots_id_seq', (SELECT MAX(id) FROM slots));
