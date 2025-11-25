-- Enums
CREATE TYPE user_role AS ENUM (
    'administrator',
    'project_manager',
    'worker',
    'collaborator',
    'contributor'
);

CREATE TYPE group_type AS ENUM (
    'team',
    'organization',
    'committee',
    'personal_group'
);

CREATE TYPE task_status AS ENUM (
    'pending_assignment',
    'in_progress',
    'blocked',
    'completed'
);

CREATE TYPE project_status AS ENUM ('active', 'archived', 'on_hold');

CREATE TYPE priority AS ENUM ('low', 'medium', 'high', 'critical');

CREATE TYPE visibility AS ENUM ('public', 'private');

-- Tables
CREATE TABLE
    users (
        id SERIAL PRIMARY KEY,
        username VARCHAR UNIQUE NOT NULL,
        email VARCHAR UNIQUE NOT NULL,
        password_hash VARCHAR NOT NULL,
        first_name VARCHAR,
        last_name VARCHAR,
        role user_role DEFAULT 'worker',
        created_at TIMESTAMPTZ DEFAULT now (),
        avatar BYTEA,
        last_login TIMESTAMPTZ
    );

CREATE TABLE
    groups (
        id SERIAL PRIMARY KEY,
        name VARCHAR NOT NULL,
        type group_type NOT NULL DEFAULT 'team',
        owner_id INT NOT NULL,
        created_at TIMESTAMPTZ DEFAULT now ()
    );

CREATE TABLE
    projects (
        id SERIAL PRIMARY KEY,
        name VARCHAR NOT NULL,
        description TEXT,
        start_date DATE,
        due_date DATE,
        status project_status DEFAULT 'active',
        priority priority DEFAULT 'medium',
        owner_id INT NOT NULL,
        owning_group_id INT,
        visibility visibility DEFAULT 'public',
        created_at TIMESTAMPTZ DEFAULT now ()
    );

CREATE TABLE
    tasks (
        id SERIAL PRIMARY KEY,
        title VARCHAR NOT NULL,
        description TEXT,
        project_id INT NOT NULL,
        assigned_to_user_id INT,
        status task_status DEFAULT 'pending_assignment',
        priority priority DEFAULT 'medium',
        due_date DATE,
        created_at TIMESTAMPTZ DEFAULT now (),
        updated_at TIMESTAMPTZ
    );

CREATE TABLE
    user_groups (
        user_id INT NOT NULL,
        group_id INT NOT NULL,
        PRIMARY KEY (user_id, group_id)
    );

CREATE TABLE
    user_projects (
        user_id INT NOT NULL,
        project_id INT NOT NULL,
        join_date TIMESTAMPTZ DEFAULT now (),
        PRIMARY KEY (user_id, project_id)
    );

CREATE TABLE
    project_permissions (
        user_id INT NOT NULL,
        project_id INT NOT NULL,
        project_role user_role NOT NULL DEFAULT 'worker',
        PRIMARY KEY (user_id, project_id)
    );

CREATE TABLE
    comments (
        id SERIAL PRIMARY KEY,
        content TEXT NOT NULL,
        task_id INT NOT NULL,
        user_id INT NOT NULL,
        parent_comment_id INT,
        created_at TIMESTAMPTZ DEFAULT now ()
    );

CREATE TABLE
    tags (
        id SERIAL PRIMARY KEY,
        name VARCHAR UNIQUE NOT NULL
    );

CREATE TABLE
    task_tags (
        task_id INT NOT NULL,
        tag_id INT NOT NULL,
        PRIMARY KEY (task_id, tag_id)
    );

-- Comments
COMMENT ON COLUMN users.password_hash IS 'Store securely';

COMMENT ON COLUMN users.role IS 'Global system role';

COMMENT ON COLUMN groups.type IS 'e.g., team, organization, personal group';

COMMENT ON COLUMN groups.owner_id IS 'User who created/manages the group';

COMMENT ON COLUMN projects.owner_id IS 'Individual user who created the project';

COMMENT ON COLUMN projects.owning_group_id IS 'The organization or team officially sponsoring/owning the project';

COMMENT ON COLUMN tasks.assigned_to_user_id IS 'Can be NULL if status is pending_assignment';

COMMENT ON COLUMN project_permissions.project_role IS 'Overrides global role for this project';

COMMENT ON COLUMN comments.task_id IS 'Comment belongs to a task';

COMMENT ON COLUMN comments.user_id IS 'User who made the comment';

COMMENT ON COLUMN comments.parent_comment_id IS 'Self-reference for thread replies. NULL for top-level comments.';

-- Foreign keys
ALTER TABLE groups ADD FOREIGN KEY (owner_id) REFERENCES users (id);

ALTER TABLE projects ADD FOREIGN KEY (owner_id) REFERENCES users (id);

ALTER TABLE projects ADD FOREIGN KEY (owning_group_id) REFERENCES groups (id);

ALTER TABLE tasks ADD FOREIGN KEY (project_id) REFERENCES projects (id);

ALTER TABLE tasks ADD FOREIGN KEY (assigned_to_user_id) REFERENCES users (id);

ALTER TABLE user_groups ADD FOREIGN KEY (user_id) REFERENCES users (id);

ALTER TABLE user_groups ADD FOREIGN KEY (group_id) REFERENCES groups (id);

ALTER TABLE user_projects ADD FOREIGN KEY (user_id) REFERENCES users (id);

ALTER TABLE user_projects ADD FOREIGN KEY (project_id) REFERENCES projects (id);

ALTER TABLE project_permissions ADD FOREIGN KEY (user_id) REFERENCES users (id);

ALTER TABLE project_permissions ADD FOREIGN KEY (project_id) REFERENCES projects (id);

ALTER TABLE comments ADD FOREIGN KEY (task_id) REFERENCES tasks (id);

ALTER TABLE comments ADD FOREIGN KEY (user_id) REFERENCES users (id);

ALTER TABLE comments ADD FOREIGN KEY (parent_comment_id) REFERENCES comments (id);

ALTER TABLE task_tags ADD FOREIGN KEY (task_id) REFERENCES tasks (id);

ALTER TABLE task_tags ADD FOREIGN KEY (tag_id) REFERENCES tags (id);