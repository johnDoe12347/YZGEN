-- =========================
-- 1. BASE TABLES
-- =========================
CREATE TABLE `departments` (
    `id` BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `name` VARCHAR(255) NOT NULL UNIQUE,
    `code` VARCHAR(255) NOT NULL UNIQUE,
    `extension_phone` VARCHAR(255) NULL,
    `email` VARCHAR(255) NULL,
    `created_at` TIMESTAMP NOT NULL,
    `updated_at` TIMESTAMP NULL,
    `deleted_at` TIMESTAMP NULL,
    `is_delete` TINYINT(1) DEFAULT 0
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;

CREATE TABLE `menus` (
    `id` BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `name` VARCHAR(255) NOT NULL UNIQUE,
    `slug` VARCHAR(255) NOT NULL UNIQUE,
	`menu_route` VARCHAR(255) NULL,
	`icon_class_name` VARCHAR(255) NULL,
	`route_parameter` VARCHAR(255) NULL,
    `is_delete` TINYINT(1) DEFAULT 0,
    `created_at` TIMESTAMP NOT NULL,
    `updated_at` TIMESTAMP NULL,
    `deleted_at` TIMESTAMP NULL
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;

CREATE TABLE `permissions` (
    `id` BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `name` VARCHAR(255) NOT NULL UNIQUE,
    `slug` VARCHAR(255) NOT NULL UNIQUE,
    `is_delete` TINYINT(1) DEFAULT 0,
    `created_at` TIMESTAMP NULL DEFAULT NULL,
    `updated_at` TIMESTAMP NULL DEFAULT NULL,
    `deleted_at` TIMESTAMP NULL DEFAULT NULL
);

CREATE TABLE `menu_items` (
    `id` BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `menu_id` BIGINT UNSIGNED NOT NULL,
    `parent_id` BIGINT UNSIGNED NULL,
    `permission_id` BIGINT UNSIGNED NULL,
    `title` JSON NOT NULL,
    `route_url` VARCHAR(255) NULL,
    `icon_class_name` VARCHAR(255) NULL,
    `route_parameter` VARCHAR(255) NULL,
    `sort_order` INT DEFAULT 0,
    `is_delete` TINYINT(1) DEFAULT 0,
    `created_at` TIMESTAMP NULL DEFAULT NULL,
    `updated_at` TIMESTAMP NULL DEFAULT NULL,
    `deleted_at` TIMESTAMP NULL DEFAULT NULL,

    -- Foreign Keys
    CONSTRAINT fk_menu_items_menu_id 
        FOREIGN KEY (menu_id) REFERENCES menus(id) ON DELETE CASCADE,

    CONSTRAINT fk_menu_items_parent_id 
        FOREIGN KEY (parent_id) REFERENCES menu_items(id) ON DELETE CASCADE,

    CONSTRAINT fk_menu_items_permission_id 
        FOREIGN KEY (permission_id) REFERENCES permissions(id) ON DELETE SET NULL
);

CREATE TABLE `regions_states` (
    `id` BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `region_state_name` VARCHAR(255) NOT NULL,
    `order_no` INT NOT NULL,
    `created_at` TIMESTAMP NULL,
    `updated_at` TIMESTAMP NULL
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;

ALTER TABLE regions_states
DROP COLUMN region_state_name;

ALTER TABLE regions_states
DROP COLUMN name_ch;

ALTER TABLE regions_states
ADD COLUMN name_en VARCHAR(255) NULL,
ADD COLUMN name_my VARCHAR(255) NULL,
ADD COLUMN name_ch VARCHAR(255) NULL,
ADD COLUMN is_delete TINYINT(1) NOT NULL DEFAULT 0;

ALTER TABLE regions_states
ADD UNIQUE (name_en),
ADD UNIQUE (name_my),
ADD UNIQUE (name_ch);

CREATE TABLE `distincts` (
    `id` BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `distinct_name` VARCHAR(255) NOT NULL,
    `order_no` INT NOT NULL,
    `regions_state_id` BIGINT UNSIGNED,
    `created_at` TIMESTAMP NULL,
    `updated_at` TIMESTAMP NULL,
    FOREIGN KEY (`regions_state_id`) REFERENCES `regions_states` (`id`)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;

ALTER TABLE distincts
DROP COLUMN distinct_name;

ALTER TABLE distincts
DROP COLUMN name_ch;

ALTER TABLE distincts
ADD COLUMN name_en VARCHAR(255) NOT NULL,
ADD COLUMN name_my VARCHAR(255) NULL,
ADD COLUMN name_ch VARCHAR(255) NULL,
ADD COLUMN is_delete TINYINT(1) NOT NULL DEFAULT 0;

ALTER TABLE distincts
ADD UNIQUE (name_en),
ADD UNIQUE (name_my),
ADD UNIQUE (name_ch);

CREATE TABLE `townships` (
    `id` BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `township_name` VARCHAR(255) NOT NULL,
    `distinct_id` BIGINT UNSIGNED NOT NULL,
    `created_at` TIMESTAMP NULL,
    `updated_at` TIMESTAMP NULL,
    FOREIGN KEY (`distinct_id`) REFERENCES `distincts` (`id`)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;

ALTER TABLE townships
DROP COLUMN township_name;

ALTER TABLE townships
DROP COLUMN name_ch;

ALTER TABLE townships
ADD COLUMN name_en VARCHAR(255) NOT NULL,
ADD COLUMN name_my VARCHAR(255) NULL,
ADD COLUMN name_ch VARCHAR(255) NULL,
ADD COLUMN is_delete TINYINT(1) NOT NULL DEFAULT 0;

ALTER TABLE townships
ADD UNIQUE (name_en),
ADD UNIQUE (name_my),
ADD UNIQUE (name_ch);

CREATE TABLE `cities` (
    `id` BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `city_name` VARCHAR(255) NOT NULL,
    `township_id` BIGINT UNSIGNED NOT NULL,
    `created_at` TIMESTAMP NULL,
    `updated_at` TIMESTAMP NULL,
    FOREIGN KEY (`township_id`) REFERENCES `townships` (`id`)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;

ALTER TABLE cities
DROP COLUMN city_name;

ALTER TABLE cities
DROP COLUMN name_ch;

ALTER TABLE cities
ADD COLUMN name_en VARCHAR(255) NOT NULL,
ADD COLUMN name_my VARCHAR(255) NULL,
ADD COLUMN name_ch VARCHAR(255) NULL,
ADD COLUMN is_delete TINYINT(1) NOT NULL DEFAULT 0,
ADD COLUMN code CHAR(150) NOT NULL;

ALTER TABLE cities
ADD UNIQUE (name_en),
ADD UNIQUE (name_my),
ADD UNIQUE (name_ch);
-- =========================
-- 2. USERS TABLE
-- =========================

CREATE TABLE `users` (
    `id` BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    `first_name` VARCHAR(255),
    `last_name` VARCHAR(255) NOT NULL,
    `username` VARCHAR(255) NOT NULL,
    `email` VARCHAR(255) NOT NULL,
    `profile_image_path` VARCHAR(255),
    `department_id` BIGINT UNSIGNED,
    `city_id` BIGINT UNSIGNED,
    `township_id` BIGINT UNSIGNED,
    `email_verified_at` TIMESTAMP NULL,
    `password` VARCHAR(255) NOT NULL,
    `remember_token` VARCHAR(100),
    `is_remember_me` TINYINT(1) DEFAULT 0,
    `signin_attempts` INT DEFAULT 0,
    `is_locked` TINYINT(1) DEFAULT 0,
    `is_active` TINYINT(1) DEFAULT 1,
    `last_login_at` TIMESTAMP NULL,
    `deleted_at` TIMESTAMP NULL,
    `created_at` TIMESTAMP NULL,
    `updated_at` TIMESTAMP NULL,
    PRIMARY KEY (`id`),
    UNIQUE KEY `users_username_unique` (`username`),
    UNIQUE KEY `users_email_unique` (`email`),
    INDEX (`department_id`),
    INDEX (`city_id`),
    INDEX (`township_id`),
    FOREIGN KEY (`department_id`) REFERENCES `departments` (`id`),
    FOREIGN KEY (`city_id`) REFERENCES `cities` (`id`),
    FOREIGN KEY (`township_id`) REFERENCES `townships` (`id`)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;

-- =========================
-- 3. RBAC (ROLES & PERMISSIONS)
-- =========================

CREATE TABLE `roles` (
    `id` BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `name` VARCHAR(255) NOT NULL,
    `guard_name` VARCHAR(255) NOT NULL,
    `created_at` TIMESTAMP NULL,
    `updated_at` TIMESTAMP NULL,
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;

CREATE TABLE `permissions` (
    `id` BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `name` VARCHAR(255) NOT NULL,
    `guard_name` VARCHAR(255) NOT NULL,
    `created_at` TIMESTAMP NULL,
    `updated_at` TIMESTAMP NULL
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;

CREATE TABLE `model_has_roles` (
    `role_id` BIGINT UNSIGNED NOT NULL,
    `model_type` VARCHAR(255) NOT NULL,
    `model_id` BIGINT UNSIGNED NOT NULL,
    FOREIGN KEY (`role_id`) REFERENCES `roles` (`id`)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;

CREATE TABLE `role_has_permissions` (
    `permission_id` BIGINT UNSIGNED NOT NULL,
    `role_id` BIGINT UNSIGNED NOT NULL,
    FOREIGN KEY (`permission_id`) REFERENCES `permissions` (`id`),
    FOREIGN KEY (`role_id`) REFERENCES `roles` (`id`)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;

-- =========================
-- 4. MENUS
-- =========================

CREATE TABLE `menu_permissions` (
    `id` BIGINT AUTO_INCREMENT PRIMARY KEY,
    `menu_id` BIGINT NOT NULL,
    `access_level` VARCHAR(2) NOT NULL,
    `role_name` VARCHAR(255) NOT NULL,
    FOREIGN KEY (`menu_id`) REFERENCES `menus` (`id`)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;

-- =========================
-- 5. CACHE & TOKENS
-- =========================

CREATE TABLE `cache` (
    `key` VARCHAR(255) PRIMARY KEY,
    `value` MEDIUMTEXT NOT NULL,
    `expiration` INT NOT NULL
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;

CREATE TABLE `cache_locks` (
    `key` VARCHAR(255) PRIMARY KEY,
    `owner` VARCHAR(255) NOT NULL,
    `expiration` INT NOT NULL
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;

CREATE TABLE `password_reset_tokens` (
    `email` VARCHAR(255) PRIMARY KEY,
    `token` VARCHAR(255) NOT NULL,
    `created_at` TIMESTAMP NULL
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;

CREATE TABLE `personal_access_tokens` (
    `id` BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `tokenable_type` VARCHAR(255) NOT NULL,
    `tokenable_id` BIGINT UNSIGNED NOT NULL,
    `name` TEXT NOT NULL,
    `token` VARCHAR(64) NOT NULL,
    `abilities` TEXT,
    `last_used_at` TIMESTAMP NULL,
    `expires_at` TIMESTAMP NULL,
    `created_at` TIMESTAMP NULL,
    `updated_at` TIMESTAMP NULL,
    UNIQUE KEY (`token`)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;

-- =========================
-- 6. SEED DATA
-- =========================

-- Roles
INSERT INTO
    `roles` (`id`, `name`, `guard_name`)
VALUES (1, 'Admin', 'web'),
    (2, 'Staff', 'web');

-- Department
INSERT INTO
    `departments` (
        id,
        name,
        code,
        extension_phone,
        email
    )
VALUES (
        1,
        'IT',
        'IT-001',
        '+66123456',
        'it@info.com'
    );

-- Region / Distinct / Township / City (minimal seed)
INSERT INTO
    `regions_states` (
        `id`,
        `region_state_name`,
        `order_no`
    )
VALUES (1, 'Yangon', 1);

INSERT INTO
    `distincts` (
        `id`,
        `distinct_name`,
        `order_no`,
        `regions_state_id`
    )
VALUES (1, 'Yangon District', 1, 1);

INSERT INTO
    `townships` (
        `id`,
        `township_name`,
        `distinct_id`
    )
VALUES (1, 'Kamayut', 1);

INSERT INTO
    `cities` (
        `id`,
        `city_name`,
        `township_id`
    )
VALUES (1, 'ရန်ကုန်', 1);

-- Admin User
INSERT INTO
    `users` (
        `id`,
        `first_name`,
        `last_name`,
        `username`,
        `email`,
        `password`,
        `department_id`,
        `city_id`,
        `township_id`,
        `is_active`,
        `created_at`,
        `updated_at`
    )
VALUES (
        1,
        'Admin',
        'MG',
        'admin',
        'admin@gmail.com',
        '$2y$12$1sEN63bm6Le51N/r4kK68.K1MbGyn114J32RQUzTcHxZLQtLecC9e',
        1,
        1,
        1,
        1,
        NOW(),
        NOW()
    );

-- Assign Admin Role
INSERT INTO
    `model_has_roles` (
        `role_id`,
        `model_type`,
        `model_id`
    )
VALUES (1, 'App\\Models\\User', 1);

ALTER TABLE roles
ADD COLUMN is_delete TINYINT(1) NOT NULL DEFAULT 0;

ALTER TABLE roles
ADD COLUMN delete_at datetime null;

ALTER TABLE roles
ADD CONSTRAINT c_name_guardname UNIQUE (name, guard_name);

drop table users;
CREATE TABLE users (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    department_id BIGINT UNSIGNED NULL,
    name VARCHAR(255) NOT NULL,
    email VARCHAR(255) NOT NULL UNIQUE,
    password VARCHAR(255) NOT NULL,
    profile_path VARCHAR(255) NULL,
    is_delete TINYINT(1) DEFAULT 0,
    is_remember_me TINYINT(1) DEFAULT 0,
    signin_attempts INT DEFAULT 0,
    is_locked TINYINT(1) DEFAULT 0,
    created_at TIMESTAMP NULL DEFAULT NULL,
    updated_at TIMESTAMP NULL DEFAULT NULL,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    CONSTRAINT fk_users_department
        FOREIGN KEY (department_id)
        REFERENCES departments(id)
        ON DELETE SET NULL
);

-- categories
CREATE TABLE categories (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    parent_id BIGINT UNSIGNED NULL,
    name VARCHAR(255) NOT NULL,
    slug VARCHAR(255) UNIQUE,
    sort_order INT UNIQUE,
    is_delete TINYINT(1) DEFAULT 0,
    created_at TIMESTAMP NULL DEFAULT NULL,
    updated_at TIMESTAMP NULL DEFAULT NULL,
    deleted_at TIMESTAMP NULL DEFAULT NULL,

    CONSTRAINT fk_categories_parent
        FOREIGN KEY (parent_id)
        REFERENCES categories(id)
        ON DELETE SET NULL
        ON UPDATE CASCADE
);

-- posts
CREATE TABLE posts (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    author_id BIGINT UNSIGNED NOT NULL,
    category_id BIGINT UNSIGNED NOT NULL,
    department_id BIGINT UNSIGNED NOT NULL,

    title JSON NOT NULL,
    slug VARCHAR(255) UNIQUE,
    tag TEXT NULL,
    content LONGTEXT NOT NULL,
    featured_image VARCHAR(255) NULL,

    status ENUM('draft', 'published', 'archived') DEFAULT 'draft',
    published_at TIMESTAMP NULL DEFAULT NULL,

    is_public TINYINT(1) DEFAULT 0,
    is_delete TINYINT(1) DEFAULT 0,

    created_at TIMESTAMP NULL DEFAULT NULL,
    updated_at TIMESTAMP NULL DEFAULT NULL,
    deleted_at TIMESTAMP NULL DEFAULT NULL,

    -- Foreign Keys
    CONSTRAINT fk_posts_author
        FOREIGN KEY (author_id)
        REFERENCES users(id)
        ON DELETE CASCADE
        ON UPDATE CASCADE,

    CONSTRAINT fk_posts_category
        FOREIGN KEY (category_id)
        REFERENCES categories(id)
        ON DELETE CASCADE
        ON UPDATE CASCADE,

    CONSTRAINT fk_posts_department
        FOREIGN KEY (department_id)
        REFERENCES departments(id)
        ON DELETE CASCADE
        ON UPDATE CASCADE
);

--tag
CREATE TABLE tags (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    tag VARCHAR(255) NOT NULL,
    post_id BIGINT UNSIGNED NOT NULL,
    category_id BIGINT UNSIGNED NOT NULL,
    is_delete TINYINT(1) DEFAULT 0,
    created_at TIMESTAMP NULL DEFAULT NULL,
    updated_at TIMESTAMP NULL DEFAULT NULL,
    deleted_at TIMESTAMP NULL DEFAULT NULL,

    CONSTRAINT fk_tags_post
        FOREIGN KEY (post_id) REFERENCES posts(id)
        ON DELETE CASCADE,
    CONSTRAINT fk_tags_category
        FOREIGN KEY (category_id) REFERENCES categories(id)
        ON DELETE CASCADE
);

-- user_roles
CREATE TABLE user_roles (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    user_id BIGINT UNSIGNED NOT NULL,
    role_id BIGINT UNSIGNED NOT NULL,
    assigned_by BIGINT UNSIGNED NULL,
    is_delete TINYINT(1) DEFAULT 0,
    created_at TIMESTAMP NULL DEFAULT NULL,
    updated_at TIMESTAMP NULL DEFAULT NULL,
    deleted_at TIMESTAMP NULL DEFAULT NULL,

    CONSTRAINT fk_user_roles_user
        FOREIGN KEY (user_id)
        REFERENCES users(id)
        ON DELETE CASCADE,

    CONSTRAINT fk_user_roles_role
        FOREIGN KEY (role_id)
        REFERENCES roles(id)
        ON DELETE CASCADE,

    CONSTRAINT fk_user_roles_assigned_by
        FOREIGN KEY (assigned_by)
        REFERENCES users(id)
        ON DELETE CASCADE
);

-- comments
CREATE TABLE comments (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    post_id BIGINT UNSIGNED NOT NULL,
    user_id BIGINT UNSIGNED NULL,
    guest_name VARCHAR(255) NULL,
    guest_email VARCHAR(255) NULL,
    content TEXT NOT NULL,
    status ENUM('commented', 'removed') DEFAULT 'commented',
    is_delete TINYINT(1) DEFAULT 0,
    created_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP 
        ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    CONSTRAINT fk_comments_post
        FOREIGN KEY (post_id)
        REFERENCES posts(id)
        ON DELETE CASCADE,
    CONSTRAINT fk_comments_user
        FOREIGN KEY (user_id)
        REFERENCES users(id)
        ON DELETE SET NULL
);

-- inquires table
CREATE TABLE inquiries (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    contact_name VARCHAR(255) NOT NULL,
    contact_email VARCHAR(255) NOT NULL,
    phone VARCHAR(50) NULL,
    subject VARCHAR(255) NOT NULL,
    message TEXT NOT NULL,
    department_id BIGINT UNSIGNED NULL,
    status ENUM('new', 'in_progress', 'resolved', 'spam') 
        DEFAULT 'new',
    internal_notes TEXT NULL,
    ip_address VARCHAR(45) NULL,
    is_delete TINYINT(1) DEFAULT 0,
    created_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP 
    ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    CONSTRAINT fk_inquiries_department
        FOREIGN KEY (department_id)
        REFERENCES departments(id)
        ON DELETE SET NULL
);

-- documents table
CREATE TABLE documents (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    department_id BIGINT UNSIGNED NOT NULL,
    category_id BIGINT UNSIGNED NOT NULL,
    title JSON NOT NULL,
    file_path VARCHAR(255) NOT NULL,
    file_size INT NOT NULL,
    posted_year INT NULL,
    is_delete TINYINT(1) DEFAULT 0,
    created_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP 
        ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    CONSTRAINT fk_documents_department
        FOREIGN KEY (department_id)
        REFERENCES departments(id)
        ON DELETE CASCADE,
    CONSTRAINT fk_documents_category
        FOREIGN KEY (category_id)
        REFERENCES categories(id)
        ON DELETE CASCADE
);

-- branches
CREATE TABLE `branches` (
    `id` BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `department_id` BIGINT UNSIGNED NOT NULL,
    `type` ENUM('branch', 'atm', 'head_office') NOT NULL,
    `name` JSON NOT NULL,
    `address` JSON NULL,
    `city_id` BIGINT UNSIGNED NULL,
    `township_id` BIGINT UNSIGNED NULL,
    `region_state_id` BIGINT UNSIGNED NULL,
    `distinct_id` BIGINT UNSIGNED NULL,
    `phone_numbers` TEXT NULL,
    `latitude` DECIMAL(10,8) NULL,
    `longitude` DECIMAL(11,8) NULL,
    `opening_hours` JSON NULL,
    `is_delete` TINYINT(1) DEFAULT 0,
    `created_at` TIMESTAMP NULL DEFAULT NULL,
    `updated_at` TIMESTAMP NULL DEFAULT NULL,
    `deleted_at` TIMESTAMP NULL DEFAULT NULL,
    CONSTRAINT `fk_branches_department`
        FOREIGN KEY (`department_id`) REFERENCES `departments`(`id`)
        ON DELETE CASCADE,
    CONSTRAINT `fk_branches_city`
        FOREIGN KEY (`city_id`) REFERENCES `cities`(`id`)
        ON DELETE SET NULL,
    CONSTRAINT `fk_branches_township`
        FOREIGN KEY (`township_id`) REFERENCES `townships`(`id`)
        ON DELETE SET NULL,
    CONSTRAINT `fk_branches_regions_states`
        FOREIGN KEY (`region_state_id`) REFERENCES `regions_states`(`id`)
        ON DELETE SET NULL,
    CONSTRAINT `fk_branches_distinct`
        FOREIGN KEY (`distinct_id`) REFERENCES `distincts`(`id`)
        ON DELETE SET NULL
);

-- pages table
CREATE TABLE pages (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    parent_id BIGINT UNSIGNED NULL,
    menu_id BIGINT UNSIGNED NULL,
    menu_item_id BIGINT UNSIGNED NULL,
    title JSON NOT NULL,
    slug VARCHAR(255) NOT NULL UNIQUE,
    content JSON NULL,
    status ENUM('draft', 'published') DEFAULT 'draft',
    is_delete TINYINT(1) DEFAULT 0,
    created_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL,

    CONSTRAINT fk_pages_parent
        FOREIGN KEY (parent_id)
        REFERENCES pages(id)
        ON DELETE SET NULL,

    CONSTRAINT fk_pages_menu
        FOREIGN KEY (menu_id)
        REFERENCES menus(id)
        ON DELETE SET NULL,

    CONSTRAINT fk_pages_menu_item
        FOREIGN KEY (menu_item_id)
        REFERENCES menu_items(id)
        ON DELETE CASCADE
);

-- banners
CREATE TABLE `banners` (
    `id` BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `title` VARCHAR(255) NULL,
    `image_desktop_url` VARCHAR(255) NULL,
    `image_mobile_url` VARCHAR(255) NULL,
    `page_id` VARCHAR(255) NULL,
    `sort_order` INT NOT NULL DEFAULT 0,
    `status` ENUM('draft', 'published') NOT NULL DEFAULT 'draft',
    `is_delete` TINYINT(1) NOT NULL DEFAULT 0,
    `created_at` TIMESTAMP NULL DEFAULT NULL,
    `updated_at` TIMESTAMP NULL DEFAULT NULL,
    `deleted_at` TIMESTAMP NULL DEFAULT NULL
);