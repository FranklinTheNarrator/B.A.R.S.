BEGIN;

INSERT INTO sites (name, description)
VALUES
    ('Главный корпус', 'Учебные аудитории и административные кабинеты'),
    ('Библиотека', 'Читальные залы и рабочие места')
ON CONFLICT (name) DO UPDATE
SET description = EXCLUDED.description;

INSERT INTO users (login, full_name, role)
VALUES
    ('student.one', 'Студент', 'student'),
    ('teacher.one', 'Преподаватель', 'teacher'),
    ('sysadmin.one', 'Системный администратор', 'sysadmin'),
    ('sysadmin.two', 'Второй системный администратор', 'sysadmin')
ON CONFLICT (login) DO UPDATE
SET full_name = EXCLUDED.full_name,
    role = EXCLUDED.role;

INSERT INTO tickets (
    number,
    title,
    description,
    site_id,
    status,
    created_at,
    created_by_user_id,
    assignee_user_id
)
VALUES
    (
        'IT-2026-001',
        'Не работает Wi-Fi в аудитории',
        'Компьютеры не подключаются к университетской сети.',
        (SELECT id FROM sites WHERE name = 'Главный корпус'),
        'New',
        '2026-12-01 09:00:00+03',
        (SELECT id FROM users WHERE login = 'student.one'),
        NULL
    ),
    (
        'IT-2026-002',
        'Принтер не печатает',
        'Задания остаются в очереди печати в библиотеке.',
        (SELECT id FROM sites WHERE name = 'Библиотека'),
        'InProgress',
        '2026-12-02 10:30:00+03',
        (SELECT id FROM users WHERE login = 'teacher.one'),
        (SELECT id FROM users WHERE login = 'sysadmin.one')
    ),
    (
        'IT-2026-003',
        'Не запускается учебная программа',
        'После обновления программа закрывается при запуске.',
        (SELECT id FROM sites WHERE name = 'Главный корпус'),
        'Closed',
        '2026-12-03 14:15:00+03',
        (SELECT id FROM users WHERE login = 'student.one'),
        (SELECT id FROM users WHERE login = 'sysadmin.one')
    ),
    (
        'IT-2026-004',
        'Нет доступа к сетевой папке',
        'Папка отдела недоступна с рабочего компьютера.',
        (SELECT id FROM sites WHERE name = 'Библиотека'),
        'Cancelled',
        '2026-12-04 11:45:00+03',
        (SELECT id FROM users WHERE login = 'teacher.one'),
        NULL
    )
ON CONFLICT (number) DO UPDATE
SET title = EXCLUDED.title,
    description = EXCLUDED.description,
    site_id = EXCLUDED.site_id,
    status = EXCLUDED.status,
    created_at = EXCLUDED.created_at,
    created_by_user_id = EXCLUDED.created_by_user_id,
    assignee_user_id = EXCLUDED.assignee_user_id;

COMMIT;
