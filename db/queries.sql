-- 1. Filter: тикет, которые ждут выполнения
SELECT number, title, status, created_at
FROM tickets
WHERE status = 'New';

-- 2. Sort: показать сначала новые тикеты
SELECT number, title, status, created_at
FROM tickets
ORDER BY created_at DESC;

-- 3. JOIN: показать тикеты с информацией о сайте и пользователях
SELECT
    t.number,
    t.title,
    s.name AS site_name,
    requester.full_name AS requester_name,
    technician.full_name AS assignee_name,
    t.status
FROM tickets AS t
JOIN sites AS s ON s.id = t.site_id
JOIN users AS requester ON requester.id = t.created_by_user_id
LEFT JOIN users AS technician ON technician.id = t.assignee_user_id
ORDER BY t.created_at DESC;

-- 4. GROUP BY: посчитать количество тикетов по статусу
SELECT status, COUNT(*) AS ticket_count
FROM tickets
GROUP BY status
ORDER BY status;
