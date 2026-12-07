BEGIN;

INSERT INTO buildings (name)
VALUES ('Корпус А'), ('Корпус Д');

INSERT INTO lifts (name, building_id)
SELECT sample.lift_name, building.id
FROM (VALUES ('Лифт №1', 'Корпус А'), ('Лифт №2', 'Корпус Д')) AS sample(lift_name, building_name)
JOIN buildings AS building ON building.name = sample.building_name;

INSERT INTO users (login, full_name, role, building_id)
SELECT sample.login, sample.full_name, sample.role, building.id
FROM (VALUES
    ('watchman-a', 'Мария Петрова', 'Watchman', 'Корпус А'),
    ('watchman-d', 'Анна Волкова', 'Watchman', 'Корпус Д'),
    ('master', 'Игорь Кузнецов', 'Master', NULL),
    ('mechanic', 'Алексей Иванов', 'Mechanic', NULL)
) AS sample(login, full_name, role, building_name)
LEFT JOIN buildings AS building ON building.name = sample.building_name;

INSERT INTO lift_requests (
    number, title, description, status, created_at, lift_id, created_by_user_id, assignee_user_id
)
SELECT sample.number, sample.title, sample.description, sample.status,
       sample.created_at::timestamptz, lift.id, author.id, assignee.id
FROM (VALUES
    ('ЛФТ-2026-0001', 'Не закрываются двери', 'Двери открываются сразу после попытки закрытия.',
     'New', '2026-11-25 08:15:00+03', 'Корпус А', 'Лифт №1', 'watchman-a', NULL),
    ('ЛФТ-2026-0002', 'Лифт едет рывками', 'Рывки заметны при движении между этажами.',
     'InProgress', '2026-11-25 09:00:00+03', 'Корпус Д', 'Лифт №2', 'watchman-d', 'mechanic'),
    ('ЛФТ-2026-0003', 'Не работает подсветка', 'После замены лампы освещение кабины восстановлено.',
     'Closed', '2026-11-25 10:30:00+03', 'Корпус А', 'Лифт №1', 'watchman-a', 'mechanic'),
    ('ЛФТ-2026-0004', 'Не отвечает кнопка вызова', 'Диспетчер выяснил, что вызов уже зарегистрирован.',
     'Cancelled', '2026-11-25 12:00:00+03', 'Корпус Д', 'Лифт №2', 'watchman-d', NULL),
    ('ЛФТ-2026-0005', 'Шум при открытии дверей', 'На первом этаже слышен скрежет при открытии дверей.',
     'New', '2026-11-25 14:20:00+03', 'Корпус Д', 'Лифт №2', 'watchman-d', NULL)
) AS sample(number, title, description, status, created_at, building_name, lift_name, author_login, assignee_login)
JOIN buildings AS building ON building.name = sample.building_name
JOIN lifts AS lift ON lift.building_id = building.id AND lift.name = sample.lift_name
JOIN users AS author ON author.login = sample.author_login
LEFT JOIN users AS assignee ON assignee.login = sample.assignee_login
ORDER BY sample.number;

COMMIT;
