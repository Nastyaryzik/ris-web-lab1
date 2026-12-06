-- ============================================================
-- ЛР9 · Обязательные запросы (фильтр, сортировка, JOIN, GROUP BY)
-- и проверка ограничения CHECK.
-- ============================================================

-- 6.1. Фильтр и сортировка: свободные слоты по времени начала
-- (ускоряется индексом slots_status_idx).
SELECT number, starts_at, status, discipline_id
FROM slots
WHERE status = 'New'
ORDER BY starts_at;

-- 6.2. JOIN: слот + название дисциплины из справочника + имена
-- преподавателя и студента. Результат показывает названия, а не только id.
SELECT s.number,
       s.starts_at,
       d.name  AS discipline,
       t.name  AS teacher,
       st.name AS student,
       s.status
FROM slots AS s
JOIN disciplines AS d ON d.id = s.discipline_id
JOIN users AS t       ON t.id = s.teacher_id
LEFT JOIN users AS st ON st.id = s.student_id
ORDER BY s.starts_at;

-- 6.3. GROUP BY: количество слотов по каждому статусу
-- (seed позволяет увидеть все четыре группы).
SELECT status, COUNT(*) AS count
FROM slots
GROUP BY status
ORDER BY status;

-- 6.4 (бонус). GROUP BY по справочнику: нагрузка преподавателей
-- по дисциплинам.
SELECT d.name AS discipline,
       u.name AS teacher,
       COUNT(*) AS slots_count
FROM slots AS s
JOIN disciplines AS d ON d.id = s.discipline_id
JOIN users AS u       ON u.id = s.teacher_id
GROUP BY d.name, u.name
ORDER BY d.name, u.name;

-- 6.5. Проверка CHECK: вставка статуса 'Done' должна быть отклонена
-- PostgreSQL (check constraint "slots_status_check"). Ошибочную вставку
-- не оставляем — откатываем транзакцию.
BEGIN;
INSERT INTO slots (number, starts_at, status, discipline_id, teacher_id)
VALUES ('CON-2026-XXX', '2026-11-30 10:00:00+03', 'Done', 1, 1);
ROLLBACK;
