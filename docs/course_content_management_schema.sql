-- =============================================================================
-- Course & Content Management — Database Schema (DDL)
-- Compatible: MySQL 8+ / PostgreSQL 15+
-- Notes:
--   • MySQL:      CHAR(36) for UUIDs, LONGTEXT for JSON snapshots
--   • PostgreSQL: UUID type, JSONB for snapshots (used by the EF Core project)
--   • snake_case naming matches EF Core entity configurations in this project
-- =============================================================================

-- ─────────────────────────────────────────────
-- Prerequisite: existing tables (already present)
-- courses (id, title, slug, description, thumbnail_url, price,
--          instructor_id, category_id, status, level,
--          created_at, updated_at, is_deleted)
--
-- sections (id, title, order_index, course_id,
--           created_at, updated_at, is_deleted)
--           [sections == "Modules/Chapters" in user-facing language]
--
-- lessons  (id, title, type, video_url, duration_seconds, order_index,
--           is_free, section_id, created_at, updated_at, is_deleted)
-- ─────────────────────────────────────────────

-- ─────────────────────────────────────────────
-- ALTER: extend lessons with content management columns
-- ─────────────────────────────────────────────
ALTER TABLE lessons
    ADD COLUMN description        VARCHAR(2000)  NULL,
    ADD COLUMN content_type       VARCHAR(32)    NOT NULL DEFAULT 'Video',
    -- Allowed: 'Video' | 'PDF' | 'Slides' | 'SCORM' | 'xAPI' | 'Article'
    ADD COLUMN content_url        VARCHAR(1024)  NULL,
    -- Primary content URL (alternative to legacy video_url)
    ADD COLUMN content_size_bytes BIGINT         NOT NULL DEFAULT 0;

-- Index to speed up content-type filtering (e.g., "show all SCORM lessons")
CREATE INDEX idx_lessons_content_type ON lessons (content_type);


-- ─────────────────────────────────────────────
-- NEW: lesson_prerequisites
--   Defines which lesson must be completed before another lesson is unlocked.
--   A lesson can have multiple prerequisites (AND-logic: ALL must be completed).
-- ─────────────────────────────────────────────
CREATE TABLE lesson_prerequisites (
    id                      CHAR(36)      NOT NULL,          -- UUID
    lesson_id               CHAR(36)      NOT NULL,          -- the lesson being locked
    prerequisite_lesson_id  CHAR(36)      NOT NULL,          -- must complete this first
    created_at              DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at              DATETIME      NULL,
    is_deleted              TINYINT(1)    NOT NULL DEFAULT 0, -- soft-delete

    PRIMARY KEY (id),
    -- A lesson cannot require itself
    CONSTRAINT chk_no_self_prerequisite CHECK (lesson_id <> prerequisite_lesson_id),
    -- Each prerequisite relationship is unique
    UNIQUE KEY uq_lesson_prerequisite (lesson_id, prerequisite_lesson_id),

    CONSTRAINT fk_prereq_lesson
        FOREIGN KEY (lesson_id)              REFERENCES lessons (id) ON DELETE CASCADE,
    CONSTRAINT fk_prereq_required_lesson
        FOREIGN KEY (prerequisite_lesson_id) REFERENCES lessons (id) ON DELETE RESTRICT
);

CREATE INDEX idx_prereq_lesson_id        ON lesson_prerequisites (lesson_id);
CREATE INDEX idx_prereq_required_lesson  ON lesson_prerequisites (prerequisite_lesson_id);


-- ─────────────────────────────────────────────
-- NEW: shared_resources
--   Global repository of reusable files (PDFs, videos, slide decks, SCORM
--   packages). Resources can be referenced from multiple lessons without
--   duplication. Soft-deleted so audit trails are preserved.
-- ─────────────────────────────────────────────
CREATE TABLE shared_resources (
    id               CHAR(36)      NOT NULL,
    name             VARCHAR(512)  NOT NULL,
    description      VARCHAR(2000) NULL,
    file_url         VARCHAR(1024) NOT NULL,
    file_type        VARCHAR(32)   NOT NULL,
    -- Allowed: 'Video' | 'PDF' | 'Slides' | 'SCORM' | 'xAPI' | 'Image' | 'Other'
    file_size_bytes  BIGINT        NOT NULL DEFAULT 0,
    mime_type        VARCHAR(128)  NULL,
    tags             VARCHAR(1024) NULL,     -- comma-separated or JSON array of tags
    uploaded_by_id   CHAR(36)      NOT NULL, -- FK → users.id
    created_at       DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at       DATETIME      NULL,
    is_deleted       TINYINT(1)    NOT NULL DEFAULT 0,

    PRIMARY KEY (id),
    CONSTRAINT fk_resource_uploaded_by
        FOREIGN KEY (uploaded_by_id) REFERENCES users (id) ON DELETE RESTRICT
);

CREATE INDEX idx_shared_resources_file_type    ON shared_resources (file_type);
CREATE INDEX idx_shared_resources_uploaded_by  ON shared_resources (uploaded_by_id);
-- Full-text search on name and description (MySQL 8+ InnoDB)
-- PostgreSQL equivalent: CREATE INDEX idx_shared_resources_fts ON shared_resources USING gin(to_tsvector('english', name || ' ' || coalesce(description,'')));
CREATE FULLTEXT INDEX idx_shared_resources_name_desc ON shared_resources (name, description);


-- ─────────────────────────────────────────────
-- NEW: course_versions
--   Immutable snapshots of a course (including its sections and lessons)
--   taken before every significant update. Enables full rollback to any
--   prior state. VersionNumber is monotonically increasing per course.
-- ─────────────────────────────────────────────
CREATE TABLE course_versions (
    id              CHAR(36)      NOT NULL,
    course_id       CHAR(36)      NOT NULL,
    version_number  INT           NOT NULL,         -- auto-incremented per course
    snapshot        LONGTEXT      NOT NULL,         -- JSON blob of the full course tree
    -- PostgreSQL: use JSONB for indexable JSON
    change_notes    VARCHAR(2000) NULL,             -- human-readable summary of changes
    created_by_id   CHAR(36)      NOT NULL,         -- FK → users.id (who triggered the snapshot)
    created_at      DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at      DATETIME      NULL,
    is_deleted      TINYINT(1)    NOT NULL DEFAULT 0,

    PRIMARY KEY (id),
    -- Each version number is unique per course
    UNIQUE KEY uq_course_version (course_id, version_number),

    CONSTRAINT fk_version_course
        FOREIGN KEY (course_id)      REFERENCES courses (id) ON DELETE CASCADE,
    CONSTRAINT fk_version_created_by
        FOREIGN KEY (created_by_id)  REFERENCES users  (id) ON DELETE RESTRICT
);

CREATE INDEX idx_course_versions_course_id ON course_versions (course_id, version_number DESC);
-- ^ Descending index so "latest version" queries skip full scans


-- ─────────────────────────────────────────────
-- NEW: lesson_shared_resources  (join table)
--   Many-to-many: a lesson can reference multiple shared resources,
--   and a shared resource can be reused across many lessons.
-- ─────────────────────────────────────────────
CREATE TABLE lesson_shared_resources (
    id                  CHAR(36)  NOT NULL,
    lesson_id           CHAR(36)  NOT NULL,
    shared_resource_id  CHAR(36)  NOT NULL,
    created_at          DATETIME  NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at          DATETIME  NULL,
    is_deleted          TINYINT(1) NOT NULL DEFAULT 0,

    PRIMARY KEY (id),
    UNIQUE KEY uq_lesson_shared_resource (lesson_id, shared_resource_id),

    CONSTRAINT fk_lsr_lesson
        FOREIGN KEY (lesson_id)          REFERENCES lessons          (id) ON DELETE CASCADE,
    CONSTRAINT fk_lsr_shared_resource
        FOREIGN KEY (shared_resource_id) REFERENCES shared_resources (id) ON DELETE CASCADE
);

CREATE INDEX idx_lsr_lesson_id          ON lesson_shared_resources (lesson_id);
CREATE INDEX idx_lsr_shared_resource_id ON lesson_shared_resources (shared_resource_id);


-- ─────────────────────────────────────────────
-- Summary of all indexes added for performance
-- ─────────────────────────────────────────────
-- lessons.content_type          → filter lessons by format
-- lesson_prerequisites          → lookup by lesson_id (lock check) and prerequisite_lesson_id
-- shared_resources.file_type    → filter resources by type
-- shared_resources.uploaded_by  → audit queries per user
-- shared_resources (fulltext)   → search by name/description
-- course_versions               → latest version lookup per course (DESC)
-- lesson_shared_resources       → both sides of the join


-- ─────────────────────────────────────────────
-- PostgreSQL-specific equivalents (for reference)
-- The EF Core project targets PostgreSQL — the migration file handles this.
-- ─────────────────────────────────────────────
/*
-- PostgreSQL DDL equivalents:
ALTER TABLE lessons
    ADD COLUMN description        VARCHAR(2000),
    ADD COLUMN content_type       VARCHAR(32)   NOT NULL DEFAULT 'Video',
    ADD COLUMN content_url        VARCHAR(1024),
    ADD COLUMN content_size_bytes BIGINT        NOT NULL DEFAULT 0;

CREATE TABLE lesson_prerequisites (
    id                     UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    lesson_id              UUID NOT NULL REFERENCES lessons(id) ON DELETE CASCADE,
    prerequisite_lesson_id UUID NOT NULL REFERENCES lessons(id) ON DELETE RESTRICT,
    created_at             TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at             TIMESTAMPTZ,
    is_deleted             BOOLEAN NOT NULL DEFAULT FALSE,
    UNIQUE (lesson_id, prerequisite_lesson_id),
    CHECK (lesson_id <> prerequisite_lesson_id)
);

CREATE TABLE shared_resources (
    id              UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name            VARCHAR(512)  NOT NULL,
    description     VARCHAR(2000),
    file_url        VARCHAR(1024) NOT NULL,
    file_type       VARCHAR(32)   NOT NULL,
    file_size_bytes BIGINT        NOT NULL DEFAULT 0,
    mime_type       VARCHAR(128),
    tags            TEXT,
    uploaded_by_id  UUID NOT NULL REFERENCES users(id) ON DELETE RESTRICT,
    created_at      TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at      TIMESTAMPTZ,
    is_deleted      BOOLEAN NOT NULL DEFAULT FALSE
);
CREATE INDEX idx_shared_resources_fts ON shared_resources
    USING gin(to_tsvector('english', name || ' ' || coalesce(description, '')));

CREATE TABLE course_versions (
    id             UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    course_id      UUID NOT NULL REFERENCES courses(id) ON DELETE CASCADE,
    version_number INT  NOT NULL,
    snapshot       JSONB NOT NULL,
    change_notes   VARCHAR(2000),
    created_by_id  UUID NOT NULL REFERENCES users(id) ON DELETE RESTRICT,
    created_at     TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at     TIMESTAMPTZ,
    is_deleted     BOOLEAN NOT NULL DEFAULT FALSE,
    UNIQUE (course_id, version_number)
);
CREATE INDEX idx_course_versions_course_id ON course_versions (course_id, version_number DESC);

CREATE TABLE lesson_shared_resources (
    id                 UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    lesson_id          UUID NOT NULL REFERENCES lessons(id) ON DELETE CASCADE,
    shared_resource_id UUID NOT NULL REFERENCES shared_resources(id) ON DELETE CASCADE,
    created_at         TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at         TIMESTAMPTZ,
    is_deleted         BOOLEAN NOT NULL DEFAULT FALSE,
    UNIQUE (lesson_id, shared_resource_id)
);
*/
