CREATE TABLE departments (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    name_en TEXT NOT NULL,
    name_my TEXT NULL,
    code CHAR(150) NOT NULL UNIQUE,
    extension_phone TEXT NULL,
    email CHAR(150) NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    is_delete TINYINT(1) NOT NULL DEFAULT 0,
    UNIQUE KEY unique_name_en (name_en(255)),
    UNIQUE KEY unique_name_my (name_my(255))
)ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO departments
(
    name_en,
    name_my,
    code,
    extension_phone,
    email,
    is_delete,
    created_at,
    updated_at
)
VALUES
(
    'Human Resources',
    'လူ့စွမ်းအားအရင်းအမြစ်',
    'HR-001',
    '09-123456789',
    'hr@company.com',
    0,
    NOW(),
    NOW()
),
(
    'Information Technology',
    'သတင်းအချက်အလက်နည်းပညာ',
    'IT-002',
    '09-987654321',
    'it@company.com',
    0,
    NOW(),
    NOW()
);

CREATE TABLE cache (
    `key` VARCHAR(255) PRIMARY KEY,
    value MEDIUMTEXT NOT NULL,
    expiration INT NOT NULL
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;

CREATE TABLE cache_locks (
    `key` VARCHAR(255) PRIMARY KEY,
    owner VARCHAR(255) NOT NULL,
    expiration INT NOT NULL
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;

CREATE TABLE password_reset_tokens (
    email VARCHAR(255) PRIMARY KEY,
    token VARCHAR(255) NOT NULL,
    created_at TIMESTAMP NULL
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;

CREATE TABLE personal_access_tokens (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    tokenable_type VARCHAR(255) NOT NULL,
    tokenable_id BIGINT UNSIGNED NOT NULL,
    name TEXT NOT NULL,
    token VARCHAR(64) NOT NULL,
    abilities TEXT,
    last_used_at TIMESTAMP NULL,
    expires_at TIMESTAMP NULL,
    created_at TIMESTAMP NULL,
    updated_at TIMESTAMP NULL,
    UNIQUE KEY (token)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;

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
    CONSTRAINT fk_users_department FOREIGN KEY (department_id) REFERENCES departments(id) ON DELETE SET NULL
);

CREATE TABLE categories (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    parent_id BIGINT UNSIGNED NULL,
    name_en TEXT NOT NULL,
    name_my TEXT NULL,
    name_ch TEXT NULL,
    slug VARCHAR(255) NOT NULL UNIQUE,
    sort_order INT NOT NULL,
    is_delete TINYINT(1) NOT NULL DEFAULT 0,
    created_at TIMESTAMP NULL DEFAULT NULL,
    updated_at TIMESTAMP NULL DEFAULT NULL,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    CONSTRAINT fk_categories_parent FOREIGN KEY (parent_id) REFERENCES categories(id) ON DELETE SET NULL
)ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE menus (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    name_en TEXT NOT NULL,
    name_my TEXT NULL,
    name_ch TEXT NULL,
    slug VARCHAR(255) NOT NULL UNIQUE,
    menu_route VARCHAR(255) NOT NULL,
    icon_class_name VARCHAR(255) NULL,
    route_parameter VARCHAR(255) NULL,
    status ENUM('draft', 'published') NOT NULL DEFAULT 'draft',
    is_delete TINYINT(1) NOT NULL DEFAULT 0,
    created_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE permissions (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    slug VARCHAR(255) NOT NULL UNIQUE,
    is_delete TINYINT(1) NOT NULL DEFAULT 0,
    created_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL
);

INSERT INTO permissions (name, slug)
VALUES
('View Posts', 'view_posts'),
('Create Posts', 'create_posts');

CREATE TABLE menu_items (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    menu_id BIGINT UNSIGNED NOT NULL,
    parent_id BIGINT UNSIGNED NULL,
    permission_id BIGINT UNSIGNED NULL,
    title_en TEXT NOT NULL,
    title_my TEXT NULL,
    title_ch TEXT NULL,
    menu_item_group_en TEXT NOT NULL,
    menu_item_group_my TEXT NULL,
    menu_item_group_ch TEXT NULL,
    route_url VARCHAR(255) NOT NULL,
    status ENUM('draft', 'published') NOT NULL DEFAULT 'draft',
    icon_class_name VARCHAR(255) NULL,
    route_parameter VARCHAR(255) NULL,
    sort_order INT NOT NULL DEFAULT 0,
    is_delete TINYINT(1) NOT NULL DEFAULT 0,
    created_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    CONSTRAINT fk_menu_items_menu FOREIGN KEY (menu_id) REFERENCES menus(id) ON DELETE CASCADE,
    CONSTRAINT fk_menu_items_parent FOREIGN KEY (parent_id) REFERENCES menu_items(id) ON DELETE SET NULL,
    CONSTRAINT fk_menu_items_permission FOREIGN KEY (permission_id) REFERENCES permissions(id) ON DELETE SET NULL
)ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE pages (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    parent_id BIGINT UNSIGNED NULL,
    menu_id BIGINT UNSIGNED NULL,
    menu_item_id BIGINT UNSIGNED NULL,
    title_en TEXT NOT NULL,
    title_my TEXT NULL,
    title_ch TEXT NULL,
    slug VARCHAR(255) NOT NULL UNIQUE,
    content_en LONGTEXT NULL,
    content_my LONGTEXT NULL,
    content_ch LONGTEXT NULL,
    route_url VARCHAR(255) NULL,
    status ENUM('draft', 'published') NOT NULL DEFAULT 'draft',
    is_delete TINYINT(1) NOT NULL DEFAULT 0,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    CONSTRAINT fk_pages_parent FOREIGN KEY (parent_id)  REFERENCES pages(id) ON DELETE SET NULL,
    CONSTRAINT fk_pages_menu FOREIGN KEY (menu_id)  REFERENCES menus(id)  ON DELETE SET NULL,
    CONSTRAINT fk_pages_menu_item FOREIGN KEY (menu_item_id) REFERENCES menu_items(id) ON DELETE CASCADE
)ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE regions_states (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,

    name_en VARCHAR(255) NOT NULL,
    name_my VARCHAR(255) NULL,
    order_no INT NOT NULL,

    is_delete TINYINT(1) NOT NULL DEFAULT 0,
    deleted_at TIMESTAMP NULL DEFAULT NULL,

    created_at TIMESTAMP NULL,
    updated_at TIMESTAMP NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO regions_states (name_en, name_my, order_no, created_at)
VALUES ('Yangon Region', 'ရန်ကုန်တိုင်း', 1, NOW());

CREATE TABLE distincts (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,

    name_en VARCHAR(255) NOT NULL,
    name_my VARCHAR(255) NULL,
    order_no INT NOT NULL,

    regions_state_id BIGINT UNSIGNED,

    is_delete TINYINT(1) NOT NULL DEFAULT 0,
    deleted_at TIMESTAMP NULL DEFAULT NULL,

    created_at TIMESTAMP NULL,
    updated_at TIMESTAMP NULL,

    FOREIGN KEY (regions_state_id) REFERENCES regions_states(id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO distincts (name_en, name_my, order_no, regions_state_id,created_at)
VALUES ('Hlaing', 'လှိုင်', 1, 1, NOW());

CREATE TABLE townships (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    name_en VARCHAR(255) NOT NULL,
    name_my VARCHAR(255) NULL,
    distinct_id BIGINT UNSIGNED NOT NULL,
    is_delete TINYINT(1) NOT NULL DEFAULT 0,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    created_at TIMESTAMP NULL DEFAULT NULL,
    updated_at TIMESTAMP NULL DEFAULT NULL,
    FOREIGN KEY (distinct_id) REFERENCES distincts(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO townships (name_en, name_my, distinct_id,created_at)
VALUES ('Kamayut', 'ကမာရွတ်', 1, NOW());

CREATE TABLE cities (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    name_en VARCHAR(255) NOT NULL,
    name_my VARCHAR(255) NULL,
    code CHAR(150) NOT NULL,
    township_id BIGINT UNSIGNED NOT NULL,
    is_delete TINYINT(1) NOT NULL DEFAULT 0,
    created_at TIMESTAMP NULL DEFAULT NULL,
    updated_at TIMESTAMP NULL DEFAULT NULL,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    FOREIGN KEY (township_id) REFERENCES townships(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO cities (name_en, name_my, code, township_id,created_at)
VALUES ('Yangon City', 'ရန်ကုန်မြို့', 'RGN-001', 1, NOW());

CREATE TABLE banners (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    title_en TEXT NOT NULL,
    title_my TEXT NULL,
    title_ch TEXT NULL,
    image_desktop_url VARCHAR(255) NULL,
    image_mobile_url VARCHAR(255) NULL,
    page_id VARCHAR(255) NOT NULL,
    sort_order INT NOT NULL DEFAULT 0,
    content_en LONGTEXT NOT NULL,
    content_my LONGTEXT NULL,
    content_ch LONGTEXT NULL,
    status ENUM('draft', 'published') NOT NULL DEFAULT 'draft',
    created_at TIMESTAMP NULL DEFAULT NULL,
    updated_at TIMESTAMP NULL DEFAULT NULL,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    is_delete TINYINT(1) NOT NULL DEFAULT 0
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE branches (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    department_id BIGINT UNSIGNED NULL,
    type ENUM('branch', 'atm', 'head_office') NOT NULL,
    name_en TEXT NOT NULL,
    name_my TEXT NULL,
    name_ch TEXT NULL,
    address_en TEXT NOT NULL,
    address_my TEXT NULL,
    address_ch TEXT NULL,
    city_id BIGINT UNSIGNED NOT NULL,
    township_id BIGINT UNSIGNED NOT NULL,
    region_state_id BIGINT UNSIGNED NOT NULL,
    distinct_id BIGINT UNSIGNED NOT NULL,
    phone_numbers VARCHAR(255) NULL,
    latitude DECIMAL(10,8) NULL,
    longitude DECIMAL(11,8) NULL,
    opening_hours JSON NULL,
    status ENUM('draft', 'published') NOT NULL DEFAULT 'draft',
    is_delete TINYINT(1) NOT NULL DEFAULT 0,
    created_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    UNIQUE KEY uq_name_en (name_en(255)),
    UNIQUE KEY uq_name_my (name_my(255)),
    UNIQUE KEY uq_name_ch (name_ch(255)),
    INDEX idx_department_id (department_id),
    INDEX idx_city_id (city_id),
    INDEX idx_township_id (township_id),
    INDEX idx_region_state_id (region_state_id),
    INDEX idx_distinct_id (distinct_id)
)ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE roles (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(255) NOT NULL UNIQUE,
    guard_name VARCHAR(255) NULL,
    created_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    is_delete TINYINT(1) NOT NULL DEFAULT 0
);

CREATE TABLE user_roles (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    user_id BIGINT UNSIGNED NOT NULL,
    role_id BIGINT UNSIGNED NOT NULL,
    assigned_by BIGINT UNSIGNED NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    is_delete TINYINT(1) NOT NULL DEFAULT 0,
    CONSTRAINT fk_user_roles_user FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    CONSTRAINT fk_user_roles_role FOREIGN KEY (role_id) REFERENCES roles(id) ON DELETE CASCADE,
    CONSTRAINT fk_user_roles_assigned_by FOREIGN KEY (assigned_by) REFERENCES users(id) ON DELETE SET NULL
);

CREATE TABLE permission_roles (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    permission_id BIGINT UNSIGNED NOT NULL,
    role_id BIGINT UNSIGNED NOT NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    is_delete TINYINT(1) NOT NULL DEFAULT 0,
    CONSTRAINT fk_permission_roles_permission FOREIGN KEY (permission_id) REFERENCES permissions(id) ON DELETE CASCADE,
    CONSTRAINT fk_permission_roles_role FOREIGN KEY (role_id) REFERENCES roles(id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE documents (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    department_id BIGINT UNSIGNED NOT NULL,
    category_id BIGINT UNSIGNED NOT NULL,
    title_en TEXT NOT NULL,
    title_my TEXT NULL,
    title_ch TEXT NULL,
    content_en LONGTEXT NULL,
    content_my LONGTEXT NULL,
    content_ch LONGTEXT NULL,
    file_path VARCHAR(255) NULL,
    file_size INT NULL,
    posted_year INT NULL,
    status ENUM('draft', 'published') NOT NULL DEFAULT 'draft',
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    is_delete TINYINT(1) NOT NULL DEFAULT 0,
    CONSTRAINT fk_documents_department FOREIGN KEY (department_id) REFERENCES departments(id) ON DELETE CASCADE,
    CONSTRAINT fk_documents_category FOREIGN KEY (category_id) REFERENCES categories(id) ON DELETE CASCADE
)ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE posts (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    author_id BIGINT UNSIGNED NOT NULL,
    category_id BIGINT UNSIGNED NOT NULL,
    department_id BIGINT UNSIGNED NOT NULL,
    title_en LONGTEXT NOT NULL,
    title_my LONGTEXT NULL,
    title_ch LONGTEXT NULL,
    slug VARCHAR(255) NOT NULL UNIQUE,
    tag TEXT NULL,
    content_en LONGTEXT NULL,
    content_my LONGTEXT NULL,
    content_ch LONGTEXT NULL,
    featured_image VARCHAR(255) NULL,
    status ENUM('draft', 'published', 'archived') DEFAULT 'draft',
    published_at TIMESTAMP NULL DEFAULT NULL,
    is_public TINYINT(1) DEFAULT 0,
    is_delete TINYINT(1) DEFAULT 0,
    created_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    UNIQUE KEY unique_title_en (title_en(255)),
    INDEX idx_author_id (author_id),
    INDEX idx_category_id (category_id),
    INDEX idx_department_id (department_id),
    CONSTRAINT fk_posts_author  FOREIGN KEY (author_id) REFERENCES users(id)  ON DELETE CASCADE,
    CONSTRAINT fk_posts_category FOREIGN KEY (category_id) REFERENCES categories(id)  ON DELETE CASCADE,
    CONSTRAINT fk_posts_department  FOREIGN KEY (department_id) REFERENCES departments(id)  ON DELETE CASCADE
)ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE tags (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    tag VARCHAR(255) NOT NULL,
    post_id BIGINT UNSIGNED NOT NULL,
    category_id BIGINT UNSIGNED NOT NULL,
    created_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    is_delete TINYINT(1) DEFAULT 0,
    INDEX idx_post_id (post_id),
    INDEX idx_category_id (category_id),
    CONSTRAINT fk_tags_post FOREIGN KEY (post_id) REFERENCES posts(id)  ON DELETE CASCADE,
    CONSTRAINT fk_tags_category FOREIGN KEY (category_id) REFERENCES categories(id)  ON DELETE CASCADE
)ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE comments (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    post_id BIGINT UNSIGNED NOT NULL,
    user_id BIGINT UNSIGNED NULL,
    guest_name VARCHAR(255) NULL,
    guest_email VARCHAR(255) NULL,
    content TEXT NULL,
    status ENUM('pending', 'approved', 'spam') DEFAULT 'pending',
    created_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    is_delete TINYINT(1) DEFAULT 0,
    INDEX idx_post_id (post_id),
    INDEX idx_user_id (user_id),
    CONSTRAINT fk_comments_post FOREIGN KEY (post_id) REFERENCES posts(id) ON DELETE CASCADE,
    CONSTRAINT fk_comments_user  FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE inquiries (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    contact_name VARCHAR(255) NOT NULL,
    contact_email VARCHAR(255) NOT NULL,
    phone VARCHAR(50) NULL,
    subject VARCHAR(255) NULL,
    message TEXT NULL,
    department_id BIGINT UNSIGNED NULL,
    status ENUM('new', 'in_progress', 'resolved', 'spam') DEFAULT 'new',
    internal_notes TEXT NULL,
    ip_address VARCHAR(45) NULL,
    created_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    is_delete TINYINT(1) DEFAULT 0,
    INDEX idx_department_id (department_id),
    INDEX idx_status (status),
    CONSTRAINT fk_inquiries_department FOREIGN KEY (department_id) REFERENCES departments(id) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;


-- add sort_order in menu
ALTER TABLE menus ADD COLUMN sort_order INT NOT NULL UNIQUE DEFAULT 0;

-- add image url for multi language in banners table
ALTER TABLE banners
CHANGE image_desktop_url image_desktop_url_en VARCHAR(255) NULL,
CHANGE image_mobile_url image_mobile_url_en VARCHAR(255) NULL,
ADD image_desktop_url_my VARCHAR(255) NULL,
ADD image_mobile_url_my VARCHAR(255) NULL,
ADD image_desktop_url_ch VARCHAR(255) NULL,
ADD image_mobile_url_ch VARCHAR(255) NULL,
ADD image_desktop_size INT NULL,
ADD image_mobile_size INT NULL;

-- add featured image for mobile and desktop in posts table and also video url
ALTER TABLE posts
CHANGE featured_image featured_mobile_image VARCHAR(255) NULL,
ADD featured_desktop_image VARCHAR(255) NULL AFTER featured_mobile_image,
ADD video_url VARCHAR(255) NULL AFTER featured_desktop_image;

CREATE TABLE job_careers (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    category_id BIGINT UNSIGNED NULL,
    menu_id BIGINT UNSIGNED NULL,
    menu_item_id BIGINT UNSIGNED NULL,
    job_title_en VARCHAR(255) NOT NULL,
    job_title_my VARCHAR(255) NOT NULL,
    job_description_en TEXT NOT NULL,
    job_description_my TEXT  NULL,
    job_requirement_en TEXT NOT NULL,
    job_requirement_my TEXT NULL,
    job_type ENUM('FullTime', 'PartTime') NOT NULL,
    department_id BIGINT UNSIGNED NULL,
    branch_id BIGINT UNSIGNED NULL,
    status ENUM('open', 'new', 'announcement', 'closed') NOT NULL DEFAULT 'open',
    salary_status TEXT NULL,
    valid_from TIMESTAMP NOT NULL,
    valid_to TIMESTAMP NOT NULL,
    created_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL NULL ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    is_delete TINYINT(1) NOT NULL DEFAULT 0,
    -- Foreign Keys (optional but recommended)
    CONSTRAINT fk_job_category FOREIGN KEY (category_id) REFERENCES categories(id),
    CONSTRAINT fk_job_menu FOREIGN KEY (menu_id) REFERENCES menus(id),
    CONSTRAINT fk_job_menu_item FOREIGN KEY (menu_item_id) REFERENCES menu_items(id),
    CONSTRAINT fk_job_department FOREIGN KEY (department_id) REFERENCES departments(id),
    CONSTRAINT fk_job_branch FOREIGN KEY (branch_id) REFERENCES branches(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE job_applicants (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    applicant_name VARCHAR(255) NOT NULL,
    applicant_email VARCHAR(255) NOT NULL,
    contact_phone VARCHAR(50) NOT NULL,
    subject LONGTEXT NOT NULL,
    cover_letter LONGTEXT NOT NULL,
    job_career_id BIGINT UNSIGNED NOT NULL,
    status ENUM('received','review-progress','interview','negotiation-failed','offered') NOT NULL DEFAULT 'received',
    internal_notes LONGTEXT NULL,
    attached_files_url VARCHAR(255) NOT NULL,
    created_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    is_delete TINYINT(1) NOT NULL DEFAULT 0,
    CONSTRAINT fk_job_applicants_career FOREIGN KEY (job_career_id) REFERENCES job_careers(id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- change salary_status column to salary_status_en and add salary_status_my in job_careers table
ALTER TABLE job_careers
CHANGE salary_status salary_status_en TEXT NULL,
ADD salary_status_my TEXT NULL AFTER salary_status_en;

ALTER TABLE posts
ADD COLUMN user_id BIGINT UNSIGNED NOT NULL DEFAULT 0,
ADD COLUMN menu_id BIGINT UNSIGNED NULL,
ADD COLUMN menu_item_id BIGINT UNSIGNED NULL,
ADD COLUMN created_by BIGINT UNSIGNED NOT NULL DEFAULT 0,
ADD COLUMN updated_by BIGINT UNSIGNED NULL,
ADD COLUMN deleted_by BIGINT UNSIGNED NULL;

ALTER TABLE departments
ADD COLUMN created_by BIGINT UNSIGNED NOT NULL DEFAULT 0,
ADD COLUMN updated_by BIGINT UNSIGNED NULL,
ADD COLUMN deleted_by BIGINT UNSIGNED NULL;

ALTER TABLE banners
ADD COLUMN created_by BIGINT UNSIGNED NOT NULL DEFAULT 0,
ADD COLUMN updated_by BIGINT UNSIGNED NULL,
ADD COLUMN deleted_by BIGINT UNSIGNED NULL;

ALTER TABLE branches
ADD COLUMN created_by BIGINT UNSIGNED NOT NULL DEFAULT 0,
ADD COLUMN updated_by BIGINT UNSIGNED NULL,
ADD COLUMN deleted_by BIGINT UNSIGNED NULL;

ALTER TABLE categories
ADD COLUMN created_by BIGINT UNSIGNED NOT NULL DEFAULT 0,
ADD COLUMN updated_by BIGINT UNSIGNED NULL,
ADD COLUMN deleted_by BIGINT UNSIGNED NULL;

ALTER TABLE cities
ADD COLUMN created_by BIGINT UNSIGNED NOT NULL DEFAULT 0,
ADD COLUMN updated_by BIGINT UNSIGNED NULL,
ADD COLUMN deleted_by BIGINT UNSIGNED NULL;

ALTER TABLE comments
ADD COLUMN created_by BIGINT UNSIGNED NOT NULL DEFAULT 0,
ADD COLUMN updated_by BIGINT UNSIGNED NULL,
ADD COLUMN deleted_by BIGINT UNSIGNED NULL;

ALTER TABLE distincts
ADD COLUMN created_by BIGINT UNSIGNED NOT NULL DEFAULT 0,
ADD COLUMN updated_by BIGINT UNSIGNED NULL,
ADD COLUMN deleted_by BIGINT UNSIGNED NULL;

ALTER TABLE documents
ADD COLUMN created_by BIGINT UNSIGNED NOT NULL DEFAULT 0,
ADD COLUMN updated_by BIGINT UNSIGNED NULL,
ADD COLUMN deleted_by BIGINT UNSIGNED NULL;

ALTER TABLE inquiries
ADD COLUMN created_by BIGINT UNSIGNED NOT NULL DEFAULT 0,
ADD COLUMN updated_by BIGINT UNSIGNED NULL,
ADD COLUMN deleted_by BIGINT UNSIGNED NULL;

ALTER TABLE job_applicants
ADD COLUMN created_by BIGINT UNSIGNED NOT NULL DEFAULT 0,
ADD COLUMN updated_by BIGINT UNSIGNED NULL,
ADD COLUMN deleted_by BIGINT UNSIGNED NULL;

ALTER TABLE job_careers
ADD COLUMN created_by BIGINT UNSIGNED NOT NULL DEFAULT 0,
ADD COLUMN updated_by BIGINT UNSIGNED NULL,
ADD COLUMN deleted_by BIGINT UNSIGNED NULL;

ALTER TABLE menu_items
ADD COLUMN created_by BIGINT UNSIGNED NOT NULL DEFAULT 0,
ADD COLUMN updated_by BIGINT UNSIGNED NULL,
ADD COLUMN deleted_by BIGINT UNSIGNED NULL;

ALTER TABLE menus
ADD COLUMN created_by BIGINT UNSIGNED NOT NULL DEFAULT 0,
ADD COLUMN updated_by BIGINT UNSIGNED NULL,
ADD COLUMN deleted_by BIGINT UNSIGNED NULL;

ALTER TABLE pages
ADD COLUMN created_by BIGINT UNSIGNED NOT NULL DEFAULT 0,
ADD COLUMN updated_by BIGINT UNSIGNED NULL,
ADD COLUMN deleted_by BIGINT UNSIGNED NULL;

ALTER TABLE permissions
ADD COLUMN created_by BIGINT UNSIGNED NOT NULL DEFAULT 0,
ADD COLUMN updated_by BIGINT UNSIGNED NULL,
ADD COLUMN deleted_by BIGINT UNSIGNED NULL;

ALTER TABLE permission_roles
ADD COLUMN created_by BIGINT UNSIGNED NOT NULL DEFAULT 0,
ADD COLUMN updated_by BIGINT UNSIGNED NULL,
ADD COLUMN deleted_by BIGINT UNSIGNED NULL;

ALTER TABLE regions_states
ADD COLUMN created_by BIGINT UNSIGNED NOT NULL DEFAULT 0,
ADD COLUMN updated_by BIGINT UNSIGNED NULL,
ADD COLUMN deleted_by BIGINT UNSIGNED NULL;

ALTER TABLE roles
ADD COLUMN created_by BIGINT UNSIGNED NOT NULL DEFAULT 0,
ADD COLUMN updated_by BIGINT UNSIGNED NULL,
ADD COLUMN deleted_by BIGINT UNSIGNED NULL;

ALTER TABLE tags
ADD COLUMN created_by BIGINT UNSIGNED NOT NULL DEFAULT 0,
ADD COLUMN updated_by BIGINT UNSIGNED NULL,
ADD COLUMN deleted_by BIGINT UNSIGNED NULL;

ALTER TABLE townships
ADD COLUMN created_by BIGINT UNSIGNED NOT NULL DEFAULT 0,
ADD COLUMN updated_by BIGINT UNSIGNED NULL,
ADD COLUMN deleted_by BIGINT UNSIGNED NULL;

ALTER TABLE users
ADD COLUMN created_by BIGINT UNSIGNED NOT NULL DEFAULT 0,
ADD COLUMN updated_by BIGINT UNSIGNED NULL,
ADD COLUMN deleted_by BIGINT UNSIGNED NULL;

ALTER TABLE user_roles
ADD COLUMN created_by BIGINT UNSIGNED NOT NULL DEFAULT 0,
ADD COLUMN updated_by BIGINT UNSIGNED NULL,
ADD COLUMN deleted_by BIGINT UNSIGNED NULL;

-- modify menu_item sort_order column
ALTER TABLE menu_items 
MODIFY sort_order DECIMAL(18,2) NULL;

-- modify job_applicant 
ALTER TABLE job_applicants
CHANGE attached_files_url attached_file_cv_url VARCHAR(255) NOT NULL,
ADD COLUMN attached_file_project_url VARCHAR(255) NOT NULL AFTER attached_file_cv_url ,
ADD COLUMN attached_file_other_url VARCHAR(255) NOT NULL AFTER attached_file_project_url;

-- add form_schemas (8/06/2026)
CREATE TABLE form_schemas (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    product_type VARCHAR(255) NOT NULL UNIQUE,
    version VARCHAR(50) NOT NULL,
    is_required_login TINYINT(1) NOT NULL DEFAULT 0,
    form_title JSON NOT NULL,
    form_description JSON NULL,
    category_id BIGINT UNSIGNED NOT NULL,
    success_msg JSON NOT NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    is_delete TINYINT(1) NOT NULL DEFAULT 0,
    created_by VARCHAR(255) NULL,
    updated_by VARCHAR(255) NULL,
    deleted_by VARCHAR(255) NULL,
    CONSTRAINT fk_form_schemas_category  FOREIGN KEY (category_id) REFERENCES categories(id) ON UPDATE CASCADE ON DELETE RESTRICT
)ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE form_fields (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    form_schema_id BIGINT UNSIGNED NOT NULL,
    field_key VARCHAR(100) NOT NULL,
    field_type ENUM(
        'text','number','email','tel','password',
        'textarea','date','datetime','time',
        'select','radio','checkbox','checkbox_group',
        'file','image',
        'range','hidden','heading','paragraph'
    ) NOT NULL DEFAULT 'text',
    field_section VARCHAR(100) NULL,
    sort_order SMALLINT UNSIGNED NOT NULL DEFAULT 0,
    is_required TINYINT(1) NOT NULL DEFAULT 0,
    is_visible TINYINT(1) NOT NULL DEFAULT 1,
    is_searchable TINYINT(1) NOT NULL DEFAULT 0,
    field_label JSON NOT NULL,
    field_placeholder JSON NULL,
    field_hint JSON NULL,
    validation_rules JSON NULL,
    field_options JSON NULL,
    conditional_logic JSON NULL,
    default_value VARCHAR(500) NULL,
    max_file_size_kb INT UNSIGNED NULL,
    allowed_extensions VARCHAR(100) NULL,
    created_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    is_delete TINYINT(1) NOT NULL DEFAULT 0,
    created_by VARCHAR(255) NULL,
    updated_by VARCHAR(255) NULL,
    deleted_by VARCHAR(255) NULL,
    -- Define the composite unique key here
    CONSTRAINT uq_formschema_id_fieldkey UNIQUE (form_schema_id, field_key),
    CONSTRAINT fk_form_fields_schema FOREIGN KEY (form_schema_id)  REFERENCES form_schemas(id) ON DELETE CASCADE ON UPDATE CASCADE
)ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE form_submissions (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    form_schema_id BIGINT UNSIGNED NOT NULL,
    user_id BIGINT UNSIGNED NULL,
    reference_no VARCHAR(30) UNIQUE NULL,
    full_name VARCHAR(100) NOT NULL,
    phone VARCHAR(20) NOT NULL,
    email VARCHAR(100) NULL,
    nrc_number VARCHAR(50) NULL,
    date_of_birth DATE NULL,
    gender ENUM('male','female','other') NULL,
    dynamic_data JSON NULL,
    status ENUM(
        'pending',
        'under_review',
        'requires_more_info',
        'approved',
        'rejected',
        'cancelled'
    ) NOT NULL DEFAULT 'pending',
    ip_address VARCHAR(100) NOT NULL,
    submitted_at TIMESTAMP NULL,
    reviewed_by BIGINT UNSIGNED NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL,
    is_delete TINYINT(1) NOT NULL DEFAULT 0,
    created_by VARCHAR(255) NULL,
    updated_by VARCHAR(255) NULL,
    deleted_by VARCHAR(255) NULL,
    FOREIGN KEY (form_schema_id) REFERENCES form_schemas(id),
    FOREIGN KEY (user_id) REFERENCES users(id),
    FOREIGN KEY (reviewed_by) REFERENCES users(id)
)ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 9/06/2026 
CREATE TABLE form_submission_attachments (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    form_submission_id BIGINT UNSIGNED NOT NULL,
    field_key TEXT NOT NULL,
    file_path TEXT NULL,
    original_name VARCHAR(100) NOT NULL,
    mime_type VARCHAR(100) NOT NULL,
    file_size INT UNSIGNED NOT NULL,

    is_verified TINYINT(1) NOT NULL DEFAULT 0,

    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL,

    is_delete TINYINT(1) NOT NULL DEFAULT 0,

    created_by VARCHAR(255) NULL,
    updated_by VARCHAR(255) NULL,
    deleted_by VARCHAR(255) NULL,

    CONSTRAINT fk_form_submission_attachments_submission FOREIGN KEY (form_submission_id) REFERENCES form_submissions(id)  ON DELETE CASCADE ON UPDATE CASCADE

)ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE form_submission_status_logs (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    form_submission_id BIGINT UNSIGNED NOT NULL,
    from_status VARCHAR(100) NULL,
    to_status VARCHAR(100) NOT NULL,
    internal_note LONGTEXT NOT NULL,
    changed_by BIGINT UNSIGNED NULL,
    changed_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    created_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    is_delete TINYINT(1) NOT NULL DEFAULT 0,
    created_by VARCHAR(255) NOT NULL,
    updated_by VARCHAR(255) NULL,
    deleted_by VARCHAR(255) NULL,
    CONSTRAINT fk_form_submission_status_logs_submission FOREIGN KEY (form_submission_id) REFERENCES form_submissions(id) ON DELETE CASCADE,
    CONSTRAINT fk_form_submission_status_logs_user  FOREIGN KEY (changed_by) REFERENCES users(id) ON DELETE SET NULL
)ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

ALTER TABLE distincts 
MODIFY order_no DECIMAL(18,2) NULL;

-- 14/06/2026
CREATE TABLE menus_roles (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    menu_item_id BIGINT UNSIGNED NOT NULL,
    role_id BIGINT UNSIGNED NOT NULL,
    created_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    is_delete TINYINT(1) NOT NULL DEFAULT 0,
    created_by VARCHAR(255) NULL,
    updated_by VARCHAR(255) NULL,
    deleted_by VARCHAR(255) NULL,
    CONSTRAINT fk_menus_roles_menu_item FOREIGN KEY (menu_item_id) REFERENCES menu_items(id) ON DELETE CASCADE,

    CONSTRAINT fk_menus_roles_role FOREIGN KEY (role_id)  REFERENCES roles(id)  ON DELETE CASCADE
);

ALTER TABLE job_careers
CHANGE COLUMN `job_title_my` `job_title_my` VARCHAR(255) NULL ;

-- 16/06/2026

ALTER TABLE posts
ADD youtube_video_url VARCHAR(255) NULL AFTER video_url;


ALTER TABLE branches
CHANGE COLUMN `type` `type` TEXT NOT NULL ;

ALTER TABLE comments 
CHANGE COLUMN `status` `status` TEXT NULL ;

ALTER TABLE posts
ADD is_enable_comment TINYINT(1) NOT NULL DEFAULT 0,
ADD is_show_on_home TINYINT(1) NOT NULL DEFAULT 0,
CHANGE COLUMN `status` `status` TEXT NULL ;

ALTER TABLE inquiries 
CHANGE COLUMN `status` `status` VARCHAR(50) NULL;


ALTER TABLE job_careers
ADD COLUMN job_position TEXT  NULL;

ALTER TABLE job_applicants 
CHANGE COLUMN `status` `status` TEXT NULL ;

ALTER TABLE menus 
CHANGE COLUMN `status` `status` TEXT NULL;

ALTER TABLE menu_items 
CHANGE COLUMN `status` `status` TEXT NULL,
ADD COLUMN is_show_on_home TINYINT(1) NOT NULL DEFAULT 0;

ALTER TABLE branches 
CHANGE COLUMN `status` `status` TEXT NULL;

ALTER TABLE pages 
CHANGE COLUMN `status` `status` TEXT NULL,
ADD COLUMN is_show_on_home TINYINT(1) NOT NULL DEFAULT 0;

ALTER TABLE documents 
CHANGE COLUMN `status` `status` TEXT NULL;

ALTER TABLE banners 
CHANGE COLUMN `status` `status` TEXT NULL,
ADD COLUMN is_show_on_home TINYINT(1) NOT NULL DEFAULT 0;

ALTER TABLE form_schemas
ADD COLUMN page_id BIGINT UNSIGNED NULL ,
ADD CONSTRAINT fk_form_schemas_page FOREIGN KEY (page_id) REFERENCES posts(id) ON UPDATE CASCADE   ON DELETE SET NULL;

ALTER TABLE form_fields 
CHANGE COLUMN `field_type` `field_type` TEXT NULL;

ALTER TABLE form_submissions 
CHANGE COLUMN `status` `status` TEXT NULL;

ALTER TABLE banners 
MODIFY sort_order DECIMAL(5,2) NULL;

-- 18/06/2026

ALTER TABLE menus
ADD COLUMN is_left_menu TINYINT(1) NOT NULL DEFAULT 0;

ALTER TABLE menus_roles 
DROP FOREIGN KEY `fk_menus_roles_menu_item`;
ALTER TABLE menus_roles
DROP COLUMN menu_item_id,
DROP INDEX fk_menus_roles_menu_item;

ALTER TABLE menus_roles
ADD COLUMN menu_id BIGINT UNSIGNED NOT NULL,
ADD CONSTRAINT fk_menus_roles_menu_id  FOREIGN KEY (menu_id)  REFERENCES menus(id)  ON DELETE CASCADE;

ALTER TABLE permissions
ADD COLUMN menu_id BIGINT UNSIGNED NOT NULL,
ADD CONSTRAINT fk_permissions_menu_id  FOREIGN KEY (menu_id)  REFERENCES menus(id)  ON DELETE CASCADE;

ALTER TABLE permission_roles
ADD COLUMN menu_id BIGINT UNSIGNED NOT NULL,
ADD CONSTRAINT fk_permission_roles_menu_id  FOREIGN KEY (menu_id)  REFERENCES menus(id)  ON DELETE CASCADE;

ALTER TABLE menu_items
DROP FOREIGN KEY `fk_menu_items_permission`;

ALTER TABLE menu_items 
DROP COLUMN permission_id,
DROP INDEX fk_menu_items_permission;

-- 19/06/2026
ALTER TABLE banners
ADD COLUMN link_uri VARCHAR(255) NULL;

ALTER TABLE menus
DROP COLUMN route_parameter;

ALTER TABLE menu_items
DROP COLUMN route_parameter;

-- 20/06/2026
ALTER TABLE categories
CHANGE COLUMN `slug` `slug` VARCHAR(100) NOT NULL;

ALTER TABLE posts
CHANGE COLUMN `slug` `slug` VARCHAR(100) NOT NULL;

ALTER TABLE menus
CHANGE COLUMN `slug` `slug` VARCHAR(100) NOT NULL ;

ALTER TABLE permissions
CHANGE COLUMN `slug` `slug` VARCHAR(100) NOT NULL;

ALTER TABLE pages
CHANGE COLUMN `slug` `slug` VARCHAR(100) NOT NULL;

ALTER TABLE job_careers
ADD COLUMN required_skills_en LONGTEXT NOT NULL,
ADD COLUMN required_skills_my LONGTEXT NULL;

CREATE TABLE `benefits` (
    `id` BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `title` JSON NOT NULL,
    `description` JSON NOT NULL,
    `icon_path_url` VARCHAR(2048) DEFAULT NULL,
    `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `updated_at` TIMESTAMP NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
    `deleted_at` TIMESTAMP NULL DEFAULT NULL,
    `is_delete` TINYINT(1) NOT NULL DEFAULT 0,
    `created_by` BIGINT UNSIGNED NOT NULL DEFAULT 0,
    `updated_by` BIGINT UNSIGNED NULL DEFAULT NULL,
    `deleted_by` BIGINT UNSIGNED NULL DEFAULT NULL,
    CONSTRAINT `fk_benefits_updated_by` FOREIGN KEY (`updated_by`) REFERENCES `users`(`id`) ON DELETE SET NULL,
    CONSTRAINT `fk_benefits_deleted_by` FOREIGN KEY (`deleted_by`) REFERENCES `users`(`id`) ON DELETE SET NULL
)ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `benefit_job_careers` (
    `id` BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `job_career_id` BIGINT UNSIGNED NOT NULL,
    `benefit_id` BIGINT UNSIGNED NOT NULL,
    CONSTRAINT `fk_pivot_job_career_id` FOREIGN KEY (`job_career_id`) REFERENCES `job_careers`(`id`) ON DELETE CASCADE,
    CONSTRAINT `fk_pivot_benefit_id` FOREIGN KEY (`benefit_id`) REFERENCES `benefits`(`id`) ON DELETE CASCADE
);

-- 22/06/2026

ALTER TABLE menus
ADD COLUMN template_no INT NOT NULL DEFAULT 0;

ALTER TABLE menu_items
ADD COLUMN template_no INT NOT NULL DEFAULT 0;

ALTER TABLE pages
ADD COLUMN featured_mobile_image_left VARCHAR(255) NULL,
ADD COLUMN featured_mobile_image_right VARCHAR(255) NULL,
ADD COLUMN featured_desktop_image_left VARCHAR(255) NULL,
ADD COLUMN featured_desktop_image_right VARCHAR(255) NULL,
ADD COLUMN video_url VARCHAR(255) NULL,
ADD COLUMN youtube_video_url VARCHAR(255) NULL,
ADD COLUMN category_id BIGINT UNSIGNED NULL,
ADD COLUMN short_description_en TEXT NOT NULL,
ADD COLUMN short_description_my TEXT NULL,
ADD COLUMN short_description_ch TEXT NULL,
ADD CONSTRAINT fk_pages_category_id FOREIGN KEY (category_id) REFERENCES categories(id) ON DELETE SET NULL;

ALTER TABLE banners
ADD COLUMN short_description_en TEXT NOT NULL,
ADD COLUMN short_description_my TEXT NULL,
ADD COLUMN short_description_ch TEXT NULL;

ALTER TABLE documents
ADD COLUMN menu_id BIGINT UNSIGNED NULL,
ADD COLUMN menu_item_id BIGINT UNSIGNED NULL,
ADD CONSTRAINT fk_menu_id  FOREIGN KEY (menu_id) REFERENCES menus(id) ON DELETE SET NULL,
ADD CONSTRAINT fk_menu_item_id  FOREIGN KEY (menu_item_id) REFERENCES menu_items(id) ON DELETE CASCADE;

-- 23/06/2026

CREATE TABLE faqs (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    question JSON NOT NULL,
    answer JSON NOT NULL,
    reference_url TEXT NULL,
    category_id BIGINT UNSIGNED NULL,
    menu_id BIGINT UNSIGNED NULL,
    menu_item_id BIGINT UNSIGNED NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    is_delete TINYINT(1) NOT NULL DEFAULT 0,
    created_by VARCHAR(255) NOT NULL DEFAULT 0,
    updated_by VARCHAR(255) NULL,
    deleted_by VARCHAR(255) NULL,
    CONSTRAINT fk_faqs_category  FOREIGN KEY (category_id) REFERENCES categories(id)  ON DELETE SET NULL,
    CONSTRAINT fk_faqs_menu  FOREIGN KEY (menu_id)  REFERENCES menus(id) ON DELETE SET NULL,
    CONSTRAINT fk_faqs_menu_item FOREIGN KEY (menu_item_id) REFERENCES menu_items(id) ON DELETE SET NULL
)ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE loan_calculator_rules (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    rule_type VARCHAR(255) NOT NULL,
    rules JSON NOT NULL,
    category_id BIGINT UNSIGNED NULL,
    menu_id BIGINT UNSIGNED NULL,
    menu_item_id BIGINT UNSIGNED NULL,
    is_show_on_home TINYINT(1) NOT NULL DEFAULT 0,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    is_delete TINYINT(1) NOT NULL DEFAULT 0,
    created_by BIGINT UNSIGNED NOT NULL DEFAULT 0,
    updated_by BIGINT UNSIGNED NULL,
    deleted_by BIGINT UNSIGNED NULL,
    CONSTRAINT fk_loan_calculator_rules_category  FOREIGN KEY (category_id)  REFERENCES categories(id) ON DELETE SET NULL,
    CONSTRAINT fk_loan_calculator_rules_menu  FOREIGN KEY (menu_id)  REFERENCES menus(id)  ON DELETE SET NULL,
    CONSTRAINT fk_loan_calculator_rules_menu_item  FOREIGN KEY (menu_item_id)  REFERENCES menu_items(id)  ON DELETE SET NULL
)ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE bods (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    member_name JSON NOT NULL,
    position JSON NOT NULL,
    profile_url TEXT NULL,
    profile_details JSON NULL,
    member_messages JSON NULL,
    joined_at TIMESTAMP NULL DEFAULT NULL,
    category_id BIGINT UNSIGNED NULL,
    menu_id BIGINT UNSIGNED NULL,
    menu_item_id BIGINT UNSIGNED NULL,
    is_delete TINYINT(1) NOT NULL DEFAULT 0,
    created_by VARCHAR(255) NOT NULL,
    updated_by VARCHAR(255) NULL,
    deleted_by VARCHAR(255) NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT NULL ON UPDATE CURRENT_TIMESTAMP,
    deleted_at TIMESTAMP NULL DEFAULT NULL,
    CONSTRAINT fk_bods_category  FOREIGN KEY (category_id)  REFERENCES categories(id) ON DELETE SET NULL,
    CONSTRAINT fk_bods_menu  FOREIGN KEY (menu_id)  REFERENCES menus(id) ON DELETE SET NULL,
    CONSTRAINT fk_bods_menu_item FOREIGN KEY (menu_item_id)  REFERENCES menu_items(id) ON DELETE SET NULL
)ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 24/06/2026
ALTER TABLE documents
CHANGE COLUMN `posted_year` `posted_year` VARCHAR(50) NULL DEFAULT NULL ;

ALTER TABLE permission_roles
DROP FOREIGN KEY `fk_permission_roles_permission`,
DROP COLUMN `permission_id`,
DROP INDEX `fk_permission_roles_permission` ;

ALTER TABLE permission_roles
ADD COLUMN enable_create TINYINT(1) NOT NULL DEFAULT 0,
ADD COLUMN enable_update TINYINT(1) NOT NULL DEFAULT 0,
ADD COLUMN enable_delete TINYINT(1) NOT NULL DEFAULT 0,
ADD COLUMN enable_read TINYINT(1) NOT NULL DEFAULT 0;

-- 28/06/2026
ALTER TABLE pages
ADD COLUMN template_no INT NOT NULL DEFAULT 0;
ALTER TABLE banners
ADD COLUMN template_no INT NOT NULL DEFAULT 0;
ALTER TABLE posts
ADD COLUMN template_no INT NOT NULL DEFAULT 0;

-- 30/06/2026
ALTER TABLE categories 
ADD COLUMN short_description JSON,
ADD COLUMN show_more_label VARCHAR(255) NULL;

ALTER TABLE posts 
ADD COLUMN sort_order INT NOT NULL DEFAULT 0;

ALTER TABLE pages 
ADD COLUMN sort_order INT NOT NULL DEFAULT 0;

-- 3/07/2026
ALTER TABLE documents
ADD COLUMN featured_desktop_image VARCHAR(255) NULL,
ADD COLUMN featured_mobile_image VARCHAR(255) NULL ;

-- 6/07/2026
ALTER TABLE posts 
ADD COLUMN short_description JSON;

ALTER TABLE job_careers 
CHANGE COLUMN `job_type` `job_type` TEXT NOT NULL ,
CHANGE COLUMN `status` `status` TEXT NOT NULL ;

ALTER TABLE menus ADD COLUMN menu_group VARCHAR(255);

ALTER TABLE pages 
MODIFY sort_order DECIMAL(18,2) NULL;

ALTER TABLE posts 
MODIFY sort_order DECIMAL(18,2) NULL;

ALTER TABLE job_applicants
CHANGE COLUMN `attached_file_project_url` `attached_file_project_url` VARCHAR(255) NULL ,
CHANGE COLUMN `attached_file_other_url` `attached_file_other_url` VARCHAR(255) NULL ;


ALTER TABLE pages
ADD COLUMN is_replace_preview TINYINT(1) NOT NULL DEFAULT 0;

ALTER TABLE banners
ADD COLUMN is_replace_preview TINYINT(1) NOT NULL DEFAULT 0;

ALTER TABLE posts
ADD COLUMN is_replace_preview TINYINT(1) NOT NULL DEFAULT 0;

ALTER TABLE form_fields 
MODIFY sort_order DECIMAL(18,2) NULL;

ALTER TABLE users
ADD COLUMN is_system_user TINYINT(1) NOT NULL DEFAULT 0;

ALTER TABLE menus
ADD COLUMN is_show_on_footer TINYINT(1) NOT NULL DEFAULT 0,
ADD COLUMN other_name JSON,
ADD COLUMN footer_sort_order  INT NOT NULL DEFAULT 0;

ALTER TABLE menu_items
ADD COLUMN is_show_on_footer TINYINT(1) NOT NULL DEFAULT 0,
ADD COLUMN other_name JSON,
ADD COLUMN footer_sort_order DECIMAL(18,2) NOT NULL DEFAULT 0.0;

ALTER TABLE menus
DROP COLUMN `other_name`;

ALTER TABLE menu_items
DROP COLUMN `other_name`;

--- 22/07/2026
ALTER TABLE roles
ADD COLUMN is_system_role TINYINT(1) NOT NULL DEFAULT 0;

--- 24/07/2026
ALTER TABLE departments ADD COLUMN is_public_contact TINYINT(1) NOT NULL DEFAULT 0;

ALTER TABLE branches
ADD COLUMN shared_map_url LONGTEXT NULL,
ADD COLUMN embed_map_src LONGTEXT NULL;
-- 13-08-2026
ALTER TABLE pages ADD COLUMN bg_color TEXT NULL