BEGIN;

CREATE TABLE buildings (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name varchar(128) NOT NULL UNIQUE
);

CREATE TABLE lifts (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name varchar(128) NOT NULL,
    building_id integer NOT NULL REFERENCES buildings (id),
    CONSTRAINT lifts_building_name_unique UNIQUE (building_id, name)
);

CREATE TABLE users (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    login varchar(128) NOT NULL UNIQUE,
    full_name varchar(200) NOT NULL,
    role varchar(16) NOT NULL,
    building_id integer REFERENCES buildings (id),
    CONSTRAINT users_role_check CHECK (role IN ('Watchman', 'Master', 'Mechanic')),
    CONSTRAINT users_building_check CHECK ((role = 'Watchman') = (building_id IS NOT NULL))
);

CREATE TABLE lift_requests (
    id integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    number varchar(32) NOT NULL UNIQUE,
    title varchar(80) NOT NULL,
    description varchar(500) NOT NULL,
    status varchar(16) NOT NULL DEFAULT 'New',
    created_at timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP,
    lift_id integer NOT NULL REFERENCES lifts (id),
    created_by_user_id integer NOT NULL REFERENCES users (id),
    assignee_user_id integer REFERENCES users (id),
    CONSTRAINT lift_requests_status_check CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled')),
    CONSTRAINT lift_requests_title_check CHECK (char_length(btrim(title)) >= 5),
    CONSTRAINT lift_requests_description_check CHECK (char_length(btrim(description)) >= 10),
    CONSTRAINT lift_requests_assignee_check CHECK (
        status NOT IN ('InProgress', 'Closed') OR assignee_user_id IS NOT NULL
    )
);

-- Выборка новых заявок использует WHERE status = 'New'.
CREATE INDEX lift_requests_status_idx ON lift_requests (status);

-- Выборка заявок по конкретному лифту фильтрует строки по lift_id.
CREATE INDEX lift_requests_lift_id_idx ON lift_requests (lift_id);

COMMIT;
