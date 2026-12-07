-- Новые заявки, начиная с последней по времени создания.
SELECT number, title, status, created_at
FROM lift_requests
WHERE status = 'New'
ORDER BY created_at DESC, id DESC;

-- Хронология всех заявок от самой ранней к самой поздней.
SELECT number, title, created_at
FROM lift_requests
ORDER BY created_at, id;

-- Все заявки с названием корпуса и лифта.
SELECT request.number, request.title,
       building.name || ', ' || lift.name AS lift_name,
       request.status
FROM lift_requests AS request
JOIN lifts AS lift ON lift.id = request.lift_id
JOIN buildings AS building ON building.id = lift.building_id
ORDER BY request.created_at DESC, request.id DESC;

-- Сколько заявок находится в каждом статусе.
SELECT status, COUNT(*) AS count
FROM lift_requests
GROUP BY status
ORDER BY status;
