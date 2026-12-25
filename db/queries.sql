-- ============================================================
-- ЛР9 · Фильтр, сортировка, JOIN, GROUP BY и проверка CHECK.
-- ============================================================
SELECT number, starts_at, ends_at, status, discipline_id
FROM slots WHERE status = 'New' ORDER BY starts_at;

SELECT s.number, s.starts_at, s.ends_at, s.description,
       d.name AS discipline, t.name AS teacher, st.name AS student, s.status
FROM slots AS s
JOIN disciplines AS d ON d.id = s.discipline_id
JOIN users AS t ON t.id = s.teacher_id
LEFT JOIN users AS st ON st.id = s.student_id
ORDER BY s.starts_at;

SELECT status, COUNT(*) AS count
FROM slots GROUP BY status ORDER BY status;

SELECT d.name AS discipline, u.name AS teacher, COUNT(*) AS slots_count
FROM slots AS s
JOIN disciplines AS d ON d.id = s.discipline_id
JOIN users AS u ON u.id = s.teacher_id
GROUP BY d.name, u.name ORDER BY d.name, u.name;

-- Окончание раньше начала должно быть отклонено ограничением CHECK.
BEGIN;
INSERT INTO slots (number, starts_at, ends_at, description, status, discipline_id, teacher_id)
VALUES ('CON-2026-XXX', '2026-11-30 10:00:00+03', '2026-11-30 09:00:00+03', 'Некорректный интервал', 'New', 1, 1);
ROLLBACK;
