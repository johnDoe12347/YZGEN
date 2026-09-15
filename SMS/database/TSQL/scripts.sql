ALTER TABLE users ADD COLUMN teacher_fees decimal(18, 2) DEFAULT(0);
ALTER TABLE student_parent_infos ADD COLUMN nrc_father varchar(255) NULL;
ALTER TABLE student_parent_infos ADD COLUMN nrc_mother varchar(255) NULL;
ALTER TABLE users ADD COLUMN city_id bigint unsigned NULL;
ALTER TABLE users ADD COLUMN township_id bigint unsigned NULL;
ALTER TABLE users ADD COLUMN teacher_level varchar(255) NULL;
ALTER TABLE assigned_teachers ADD COLUMN is_main_on_class_subject TINYINT(1) DEFAULT 0;
-- School Cities Table
CREATE TABLE `cities` (
    `id` bigint unsigned NOT NULL AUTO_INCREMENT,
    `city_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
    `created_at` timestamp NULL DEFAULT NULL,
    `updated_at` timestamp NULL DEFAULT NULL,
    PRIMARY KEY (`id`)
) ENGINE = InnoDB AUTO_INCREMENT = 3 DEFAULT CHARSET = utf8mb4 COLLATE = utf8mb4_unicode_ci;
-- School Townships Table
CREATE TABLE `townships` (
    `id` bigint unsigned NOT NULL AUTO_INCREMENT,
    `township_name` VARCHAR(255) NOT NULL,
    `city_id` bigint unsigned NOT NULL,
    `created_at` TIMESTAMP NULL DEFAULT NULL,
    `updated_at` TIMESTAMP NULL DEFAULT NULL,
    CONSTRAINT `fk_townships_city_id` FOREIGN KEY (`city_id`) REFERENCES `cities`(`id`) ON DELETE CASCADE ON UPDATE CASCADE,
    UNIQUE KEY `unique_township_name_city` (`township_name`, `city_id`),
    PRIMARY KEY (`id`)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;
-- School Fees Payment Table
CREATE TABLE IF NOT EXISTS school_fees_payments (
    id INT AUTO_INCREMENT PRIMARY KEY,
    student_id INT NOT NULL,
    amount DECIMAL(10, 2) NOT NULL,
    payment_date DATE NOT NULL,
    payment_method VARCHAR(50),
    reference_no VARCHAR(100),
    remarks TEXT,
    created_at TIMESTAMP NULL,
    updated_at TIMESTAMP NULL,
    FOREIGN KEY (student_id) REFERENCES users(id)
);
-- asset_header Table
CREATE TABLE `room_asset_header` (
    `id` bigint unsigned NOT NULL AUTO_INCREMENT,
    `asset_header_name` varchar(255) COLLATE utf8mb4_unicode_ci NULL,
    `class_id` bigint unsigned NULL,
    `section_id` bigint unsigned NULL,
    `voucher_image_path` varchar(255) NULL,
    `remarks` TEXT,
    `created_at` TIMESTAMP NULL,
    `updated_at` TIMESTAMP NULL,
    PRIMARY KEY (`id`),
    UNIQUE KEY `class_room_asset_header_classs_id_section_id_key` (`class_id`, `section_id`)
) ENGINE = InnoDB AUTO_INCREMENT = 6 DEFAULT CHARSET = utf8mb4 COLLATE = utf8mb4_unicode_ci;
-- asset_items Table
CREATE TABLE `room_asset_items` (
    `id` bigint unsigned NOT NULL AUTO_INCREMENT,
    `room_asset_header_id` bigint unsigned NOT NULL,
    `asset_id` int NOT NULL,
    `number_of_count` int NOT NULL,
    `asset_cost` decimal(18, 2) NOT NULL,
    `remarks` TEXT,
    `created_at` TIMESTAMP NULL,
    `updated_at` TIMESTAMP NULL,
    PRIMARY KEY (`id`),
    KEY `room_asset_items_fkey` (`room_asset_header_id`),
    CONSTRAINT `room_asset_header_class_section_fkey` FOREIGN KEY (`room_asset_header_id`) REFERENCES `room_asset_header` (`id`) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE = InnoDB AUTO_INCREMENT = 8 DEFAULT CHARSET = utf8mb4 COLLATE = utf8mb4_unicode_ci;
-- School assets Table
CREATE TABLE `school_assets` (
    `id` bigint unsigned NOT NULL AUTO_INCREMENT,
    `asset_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
    `asset_type` varchar(255) COLLATE utf8mb4_unicode_ci NULL,
    `created_at` timestamp NULL DEFAULT NULL,
    `updated_at` timestamp NULL DEFAULT NULL,
    PRIMARY KEY (`id`)
) ENGINE = InnoDB AUTO_INCREMENT = 3 DEFAULT CHARSET = utf8mb4 COLLATE = utf8mb4_unicode_ci;
ALTER TABLE room_asset_items ADD COLUMN purchased_date TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP;
DROP COLUMN IF EXISTS voucher_image_path;
ALTER TABLE room_asset_items CHANGE COLUMN remarks asset_status TEXT;
ALTER TABLE room_asset_items ADD COLUMN remarks TEXT;
-- school fees payment 
CREATE TABLE `school_fees_payments` (
    `id` bigint unsigned NOT NULL AUTO_INCREMENT,
    `student_id` bigint unsigned NOT NULL,
    `amount` decimal(10, 2) NOT NULL,
    `payment_date` date NOT NULL,
    `payment_method` varchar(50) DEFAULT NULL,
    `reference_no` varchar(100) DEFAULT NULL,
    `remarks` text,
    `created_at` timestamp NULL DEFAULT NULL,
    `updated_at` timestamp NULL DEFAULT NULL,
    `fees_status` text NOT NULL,
    `event_image_url` text,
    `section_id` bigint unsigned NOT NULL,
    `class_id` bigint unsigned NOT NULL,
    PRIMARY KEY (`id`),
    KEY `student_id` (`student_id`),
    KEY `section_id` (`section_id`),
    KEY `class_id` (`class_id`),
    CONSTRAINT `school_fees_payments_student_id` FOREIGN KEY (`student_id`) REFERENCES `users` (`id`),
    CONSTRAINT `school_fees_payments_section_id` FOREIGN KEY (`section_id`) REFERENCES `sections` (`id`),
    CONSTRAINT `school_fees_payments_class_id` FOREIGN KEY (`class_id`) REFERENCES `school_classes` (`id`)
) ENGINE = InnoDB AUTO_INCREMENT = 4 DEFAULT CHARSET = utf8mb4 COLLATE = utf8mb4_unicode_ci;
-- teacehr lecture fees payments
CREATE TABLE `teacher_lecture_fees_payments` (
    `id` bigint unsigned NOT NULL AUTO_INCREMENT,
    `teacher_id` bigint unsigned NOT NULL,
    `class_id` bigint unsigned NOT NULL,
    `amount` decimal(10, 2) NOT NULL,
    `payment_for` varchar(7) NOT NULL,
    `payment_date` date NOT NULL,
    `payment_method` varchar(50) DEFAULT NULL,
    `fees_status` text NOT NULL,
    `remarks` text,
    `created_at` timestamp NULL DEFAULT NULL,
    `updated_at` timestamp NULL DEFAULT NULL,
    PRIMARY KEY (`id`),
    KEY `teacher_id` (`teacher_id`),
    KEY `class_id` (`class_id`),
    CONSTRAINT `teacher_lecture_fees_payments_teacher_id` FOREIGN KEY (`teacher_id`) REFERENCES `users` (`id`),
    CONSTRAINT `teacher_lecture_fees_payments_class_id` FOREIGN KEY (`class_id`) REFERENCES `school_classes` (`id`)
) ENGINE = InnoDB AUTO_INCREMENT = 4 DEFAULT CHARSET = utf8mb4 COLLATE = utf8mb4_unicode_ci;
-- school class update columns
ALTER TABLE school_classes ADD COLUMN class_fees decimal(18, 2) DEFAULT(0);
ALTER TABLE school_classes ADD COLUMN class_fees_type text DEFAULT 'monthly';
ALTER TABLE school_classes ADD COLUMN class_fees_due_day VARCHAR(20) DEFAULT 'end_of_month';
-- room asset items update columns
ALTER TABLE room_asset_items CHANGE COLUMN remarks asset_status TEXT;
ALTER TABLE room_asset_items ADD COLUMN remarks TEXT;
ALTER TABLE room_asset_header DROP COLUMN IF EXISTS voucher_image_path;
ALTER TABLE room_asset_items ADD COLUMN purchased_date TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP;
-- user table update columns
ALTER TABLE users ADD COLUMN city_id bigint unsigned  NULL;
ALTER TABLE users ADD COLUMN township_id bigint unsigned  NULL;
ALTER TABLE users DROP COLUMN city;
ALTER TABLE users ADD COLUMN teacher_level varchar(255) NULL;
ALTER TABLE users ADD COLUMN trc text null;
ALTER TABLE users ADD COLUMN remarks text null;
-- 30-06-2025 changesets
ALTER TABLE users ADD COLUMN student_height text null;
ALTER TABLE users ADD COLUMN is_stay_hostel TINYINT(1) DEFAULT 0;
ALTER TABLE users ADD COLUMN is_take_ferry TINYINT(1) DEFAULT 0;
-- student parent info columns updated
ALTER TABLE student_parent_infos ADD COLUMN father_occupation text NULL;
ALTER TABLE student_parent_infos ADD COLUMN mother_occupation text NULL;
-- user table update columns
ALTER TABLE users ADD COLUMN distinct_geo text NULL DEFAULT NULL;
ALTER TABLE users ADD COLUMN division text NULL DEFAULT NULL;
-- user table update columns
ALTER TABLE users MODIFY religion VARCHAR(255) NULL DEFAULT NULL;
ALTER TABLE users MODIFY nationality VARCHAR(255) NULL DEFAULT NULL;
-- student parent info columns updated
ALTER TABLE student_parent_infos MODIFY parent_address VARCHAR(255) NULL DEFAULT NULL;
-- user table update columns
ALTER TABLE `sms-db`.`users` 
CHANGE COLUMN `email` `username` VARCHAR(255) CHARACTER SET 'utf8mb4' COLLATE 'utf8mb4_unicode_ci' NOT NULL ;
-- notice table update columns
ALTER TABLE notices ADD COLUMN from_date timestamp NULL DEFAULT NULL;
ALTER TABLE notices ADD COLUMN to_date timestamp NULL DEFAULT NULL;
ALTER TABLE notices ADD COLUMN notice_type text;
ALTER TABLE notices ADD COLUMN class_id bigint unsigned NULL
-- Attendance function (student)
ALTER TABLE attendances ADD COLUMN remarks text NULL;
ALTER TABLE attendances ADD COLUMN attendanced_date TIMESTAMP NOT NULL ;
ALTER TABLE `sms-db`.`attendances` DROP COLUMN `section_id`,DROP COLUMN `course_id`;
-- Attendance function (teachers/staff)
CREATE TABLE `attendances_staff` (
  `id` bigint unsigned NOT NULL AUTO_INCREMENT,
  `staff_id` int unsigned NOT NULL ,
  `position` TEXT NOT NULL,
  `status` varchar(255)  NOT NULL,
  `session_id` int unsigned NOT NULL,
   `remarks` TEXT,
  `attendanced_date` timestamp NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

ALTER TABLE `sms_db`.`marks` CHANGE COLUMN `exam_id` `exam_id` BIGINT UNSIGNED NOT NULL ;
ALTER TABLE marks ADD FOREIGN KEY (exam_id) REFERENCES exams(id);

ALTER TABLE sms_db.users
CHANGE COLUMN address2 education VARCHAR(255);

ALTER TABLE sms_db.users
ADD COLUMN nrc VARCHAR(255);

ALTER TABLE sms_db.users
CHANGE COLUMN zip school_registered_year VARCHAR(255);

ALTER TABLE `sms_db`.`users` 
CHANGE COLUMN `phone` `phone` VARCHAR(255) CHARACTER SET 'utf8mb4' COLLATE 'utf8mb4_unicode_ci' NULL ;

ALTER TABLE routines ADD COLUMN teacher_id INT;

CREATE TABLE personal_types (
    `id` BIGINT AUTO_INCREMENT PRIMARY KEY,
    `personal_type_name` VARCHAR(255) NOT NULL,
    `personal_type_category` VARCHAR(255) NOT NULL, 
    `created_at` timestamp NULL DEFAULT NULL,
    `updated_at` timestamp NULL DEFAULT NULL,
);

CREATE TABLE daily_cprs (
    `id` BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    `assessment_criteria_id` BIGINT UNSIGNED NOT NULL,
    `class_id` BIGINT UNSIGNED NOT NULL,
    `student_id` BIGINT UNSIGNED NOT NULL,
    `coursed_teacher_id` BIGINT UNSIGNED NOT NULL,
    `reviewed_teacher_id` BIGINT UNSIGNED DEFAULT (0) NULL,
    `status` VARCHAR(255) NOT NULL,
    `grade` CHAR(1) NOT NULL,
    `notes` TEXT NULL,
    `recorded_at` DATE NOT NULL,
    `created_at` TIMESTAMP DEFAULT NULL,
    `updated_at` TIMESTAMP DEFAULT NULL
    );

    CREATE TABLE assessment_criteria (
    id BIGINT AUTO_INCREMENT PRIMARY KEY,
    criteria_name VARCHAR(255) NOT NULL UNIQUE, -- Communication, Collaboration, etc.
    display_order INT NOT NULL,
    created_at TIMESTAMP DEFAULT NULL,
    updated_at  TIMESTAMP DEFAULT NULL
);

INSERT INTO assessment_criteria (criteria_name,display_order) VALUES
('Communication', 1),
('Collaboration', 2),
('Creativity and Innovation', 3),
('Critical Thinking', 4),
('Citizenship',5);

CREATE TABLE monthly_cprs (
    id BIGINT AUTO_INCREMENT PRIMARY KEY,
    student_id BIGINT UNSIGNED NOT NULL,
    class_id BIGINT UNSIGNED NOT NULL,
    assessment_month DATE NOT NULL,
    criteria_id BIGINT NOT NULL,
    grade CHAR(1) NOT NULL,
    average_grade  CHAR(1) NULL,
    notes TEXT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    -- Indexes
    INDEX idx_student_month (student_id, assessment_month),
    INDEX idx_class_month (class_id, assessment_month),
    INDEX idx_criteria (criteria_id),
    -- Foreign keys
    FOREIGN KEY (student_id) REFERENCES users(id),
    FOREIGN KEY (class_id) REFERENCES school_classes(id),
    FOREIGN KEY (criteria_id) REFERENCES assessment_criteria(id),
    -- Unique constraint
    UNIQUE KEY unique_student_month_criteria (student_id, assessment_month, criteria_id)
);


CREATE TABLE chapter_end_types (
    id BIGINT AUTO_INCREMENT PRIMARY KEY,
    chapter_end_name VARCHAR(100) NOT NULL UNIQUE COMMENT 'Assessment type name',
    display_order TINYINT NOT NULL COMMENT 'Display order in reports',
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    
    -- Indexes
    INDEX idx_display_order (display_order),
    INDEX idx_created_at (created_at)
) ENGINE=InnoDB COMMENT='Assessment types for student evaluations';

INSERT INTO chapter_end_types (chapter_end_name, display_order) VALUES
('Chapter End Test', 1),
('Midterm Test', 2),
('Chapter End Test 2', 3),
('Year End Test', 4),
('Average Grade', 5);

CREATE TABLE quarly_cprs (
    id BIGINT AUTO_INCREMENT PRIMARY KEY,
	class_id BIGINT UNSIGNED NOT NULL,
    student_id BIGINT UNSIGNED NOT NULL,
    chapter_end_type_id BIGINT NOT NULL,
    course_id BIGINT UNSIGNED NOT NULL,
    grade CHAR(1) NOT NULL,
    overall_grade_average  CHAR(1) NULL,
    notes TEXT NULL,
	teacher_id BIGINT UNSIGNED NOT NULL,
	class_teacher_signature TEXT NULL,
    session_id BIGINT UNSIGNED NOT NULL ,
    guardian_name TEXT NULL,
    total_attendance_percentage FLOAT DEFAULT (0.0),
	headmaster_signature TEXT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    -- Indexes
	INDEX idx_student_session (student_id, session_id),
    INDEX idx_class_session (class_id, session_id),
    INDEX idx_chapter_end_type (chapter_end_type_id),
    -- Foreign keys
	FOREIGN KEY (student_id) REFERENCES users(id),
    FOREIGN KEY (class_id) REFERENCES school_classes(id),
	FOREIGN KEY (course_id) REFERENCES courses(id),
    FOREIGN KEY (chapter_end_type_id) REFERENCES chapter_end_types(id),
    -- Unique constraint
    UNIQUE KEY unique_student_month_criteria (student_id, class_id, chapter_end_type_id,course_id)
);

ALTER TABLE exams ADD COLUMN chapter_end_type_id bigint null;

ALTER TABLE quarly_cprs ADD COLUMN marks int null;

CREATE TABLE menus (
    id BIGINT AUTO_INCREMENT PRIMARY KEY,
    menu_name VARCHAR(255) NOT NULL ,
    parent_id BIGINT NULL, -- self reference for submenus
    menu_order INT DEFAULT 0,
    is_active TINYINT DEFAULT 1,
    created_at TIMESTAMP DEFAULT NULL,
    updated_at  TIMESTAMP DEFAULT NULL
    -- FOREIGN KEY (parent_id) REFERENCES menu(id)--
);
INSERT INTO `sms-v1.2`.`menus` (`menu_name`, `menu_order`, `is_active`, `created_at`, `updated_at`) 
VALUES ('Students List', '3', '1', '2025-09-22 07:44:41', '2025-09-22 07:44:41');
INSERT INTO `sms-v1.2`.`menus` (`menu_name`, `parent_id`, `menu_order`, `is_active`, `created_at`, `updated_at`) 
VALUES ('Students List', '3', '3', '1', '2025-09-22 07:44:41', '2025-09-22 07:44:41');

CREATE TABLE menu_permissions (
    id BIGINT AUTO_INCREMENT PRIMARY KEY,
    menu_id BIGINT NOT NULL ,
    access_level VARCHAR(2) NOT NULL, -- R,W,RW,D
    role_name VARCHAR(255) NOT NULL ,
    created_at TIMESTAMP DEFAULT NULL,
    updated_at  TIMESTAMP DEFAULT NULL,
    FOREIGN KEY (menu_id) REFERENCES menus(id)
);

INSERT INTO menu_permissions SET
   menu_id=1,
   access_level='RW',
   role_name='Admin',
   created_at = NOW(),
   updated_at = NOW();
   
   INSERT INTO menu_permissions SET
   menu_id=5,
   access_level='RW',
   role_name='Admin',
   created_at = NOW(),
   updated_at = NOW();

alter table menus add column route_url varchar(150) null;
alter table menus add column icon_class_name varchar(150) null;
alter table menus add column route_parameters varchar(150) null;
alter table menus add column menu_for varchar(150) null;

update menu_permissions set role_name = 'Admin' where role_name = 'admin';
update menu_permissions set role_name = 'Student' where role_name = 'student';
update menu_permissions set role_name = 'Teacher' where role_name = 'teacher';
update menu_permissions set role_name = 'Staff' where role_name = 'staff';

update users set role = 'Admin' where role = 'admin';
update users set role = 'Student' where role = 'student';
update users set role = 'Teacher' where role = 'teacher';
update users set role = 'Staff' where role = 'staff';

alter table notices add column notice_title varchar(255) null;

-- Add new column (distinct_id) for townships table by relationship with distincts
Alter table townships add distinct_id bigint unsigned NOT NULL,
ADD CONSTRAINT  fk_township_distinct
FOREIGN KEY (distinct_id) REFERENCES distincts(id);


alter table townships drop foreign key fk_townships_city_id;
alter table townships drop column city_id;

-- Create regions_states table
CREATE TABLE regions_states (
    id bigint unsigned NOT NULL AUTO_INCREMENT,
    region_state_name varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
    order_no INT NOT NULL,
    created_at timestamp NULL DEFAULT NULL,
    updated_at timestamp NULL DEFAULT NULL,
    PRIMARY KEY (id)
) ENGINE = InnoDB AUTO_INCREMENT = 1 DEFAULT CHARSET = utf8mb4 COLLATE = utf8mb4_unicode_ci;

-- Create distincts Table
CREATE TABLE `distincts` (
    `id` bigint unsigned NOT NULL AUTO_INCREMENT,
    `distinct_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
    `order_no` INT NOT NULL,
    `regions_state_id` bigint unsigned NULL ,
    `created_at` timestamp NULL DEFAULT NULL,
    `updated_at` timestamp NULL DEFAULT NULL,
    PRIMARY KEY (`id`),
    CONSTRAINT `distincts_retions_states_id` FOREIGN KEY (`regions_state_id`) REFERENCES `regions_states` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=1 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Insert into menu for RegionStates
INSERT INTO menus SET
    menu_name = 'RegionStates',
    parent_id = 27,
    menu_order = 16,
    is_active = 1,
    created_at = NOW(),
    updated_at = NOW(),
    route_url = 'regionstates.index',
    icon_class_name = 'bi-building',
    route_parameters = NULL,
    menu_for = NULL;

--Insert into menu for Distincts
INSERT INTO menus SET
    menu_name = 'Distincts',
    parent_id = 27,
    menu_order = 16,
    is_active = 1,
    created_at = NOW(),
    updated_at = NOW(),
    route_url = 'distincts.index',
    icon_class_name = 'bi-building',
    route_parameters = NULL,
    menu_for = NULL;

--Insert into menu for StudentDataMigration
INSERT INTO menus SET
    menu_name = 'StudentDataMigration',
    parent_id = 3,
    menu_order = 3,
    is_active = 1,
    created_at = NOW(),
    updated_at = NOW(),
    route_url = 'student.studentDataMigration',
    icon_class_name = 'bi-building',
    route_parameters = NULL,
    menu_for = NULL;

ALTER TABLE cities add township_id bigint unsigned NOT NULL,
ADD CONSTRAINT  fk_city_township
FOREIGN KEY (township_id) REFERENCES townships(id);

--Insert into menu for Roles
INSERT INTO menus SET
    menu_name = 'Role',
    parent_id = 27,
    menu_order = 16,
    is_active = 1,
    created_at = NOW(),
    updated_at = NOW(),
    route_url = 'roles.index',
--Insert into menu for StudentDataMigration
INSERT INTO menus SET
    menu_name = 'StudentDataMigration',

@@ -429,10 +420,6 @@ INSERT INTO menus SET
    route_parameters = NULL,
    menu_for = NULL;

-- Add township_id in cities table
ALTER TABLE cities add township_id bigint unsigned NOT NULL,
ADD CONSTRAINT  fk_city_township
FOREIGN KEY (township_id) REFERENCES townships(id);

--Add is_system_admin column in roles table
Alter Table roles Add COLUMN is_system_admin int NOT NULL default(0)

-- For Menus Ordering
-- Insert into menu for Dashboard
INSERT INTO menus SET
    menu_name = 'Dashboard',
    parent_id = NULL,
    menu_order = 1,
    is_active = 1,
    created_at = NOW(),
    updated_at = NOW(),
    route_url = 'dashboard',
    icon_class_name = 'bi-grid',
    route_parameters = NULL,
    menu_for = NULL;

-- Insert into menu for Class Management
    INSERT INTO menus SET
    menu_name = 'ClassManagement',
    parent_id = NULL,
    menu_order = 2,
    is_active = 1,
    created_at = NOW(),
    updated_at = NOW(),
    route_url = NULL,
    icon_class_name = 'bi-person-lines-fill',
    route_parameters = NULL,
    menu_for = NULL;

-- Insert into menu for Student Management
    INSERT INTO menus SET
    menu_name = 'StudentManagement',
    parent_id = NULL,
    menu_order = 3,
    is_active = 1,
    created_at = NOW(),
    updated_at = NOW(),
    route_url = NULL,
    icon_class_name = 'bi-person-lines-fill',
    route_parameters = NULL,
    menu_for = NULL;

-- Insert into menu for Class/Grade List
    INSERT INTO menus SET
    menu_name = 'ClassGradeList',
    parent_id = 2,
    menu_order = 2,
    is_active = 1,
    created_at = NOW(),
    updated_at = NOW(),
    route_url = 'class.list',
    icon_class_name = 'bi-diagram-3',
    route_parameters = NULL,
    menu_for = NULL;

-- Insert into menu for Menu Permission
    INSERT INTO menus SET
    menu_name = 'MenuPermission',
    parent_id = NULL,
    menu_order = 12,
    is_active = 1,
    created_at = NOW(),
    updated_at = NOW(),
    route_url = 'menu-permissions.create',
    icon_class_name = 'bi-eye',
    route_parameters = NULL,
    menu_for = NULL;

-- Insert into menu for Teacher/Staff Management
    INSERT INTO menus SET
		menu_name = 'TeacherStaffManagement',
		parent_id = NULL,
		menu_order = 4,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = NULL,
		icon_class_name = 'bi-person-lines-fill',
		route_parameters = NULL,
		menu_for = NULL;

-- Insert into menu for CPR Management
	INSERT INTO menus SET
		menu_name = 'CPRManagement',
		parent_id = NULL,
		menu_order = 5,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = NULL,
		icon_class_name = 'bi-eye',
		route_parameters = NULL,
		menu_for = NULL;

-- Insert into menu for Exam Management
    INSERT INTO menus SET
		menu_name = 'ExamManagement',
		parent_id = NULL,
		menu_order = 6,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = NULL,
		icon_class_name = 'bi-file-text',
		route_parameters = NULL,
		menu_for = NULL;

-- Insert into menu for Fixed Asset Management
        INSERT INTO menus SET
		menu_name = 'FixAssetsManagement',
		parent_id = NULL,
		menu_order = 7,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = NULL,
		icon_class_name = 'bi-box-seam',
		route_parameters = NULL,
		menu_for = NULL;

-- Insert into menu for NoticeBoard
        INSERT INTO menus SET
		menu_name = 'NoticeBoard',
		parent_id = NULL,
		menu_order = 8,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = NULL,
		icon_class_name = 'bi-megaphone',
		route_parameters = NULL,
		menu_for = NULL;

-- Insert into menu for ClassTimetable
        INSERT INTO menus SET
		menu_name = 'ClassTimetable',
		parent_id = NULL,
		menu_order = 9,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = NULL,
		icon_class_name = 'bi-calendar4-range',
		route_parameters = NULL,
		menu_for = NULL;

-- Insert into menu for AcademicManagement
        INSERT INTO menus SET
		menu_name = 'AcademicManagement',
		parent_id = NULL,
		menu_order = 10,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = NULL,
		icon_class_name = 'bi-tools',
		route_parameters = NULL,
		menu_for = NULL;

-- Insert into menu for BalanceManagement
        INSERT INTO menus SET
		menu_name = 'BalanceManagement',
		parent_id = NULL,
		menu_order = 11,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = NULL,
		icon_class_name = 'bi-person-lines-fill',
		route_parameters = NULL,
		menu_for = NULL;

-- Insert into menu for Syllabus
        INSERT INTO menus SET
		menu_name = 'Syllabus',
		parent_id = 2,
		menu_order = 2,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'syllabus.create',
		icon_class_name = 'bi-journal-text',
		route_parameters = NULL,
		menu_for = NULL;


-- Insert into menu for StudentList
        INSERT INTO menus SET
            menu_name = 'StudentList',
            parent_id = 3,
            menu_order = 3,
            is_active = 1,
            created_at = NOW(),
            updated_at = NOW(),
            route_url = 'student.list',
            icon_class_name = 'bi-person-video2',
            route_parameters = NULL,
            menu_for = NULL;

-- Insert into menu for StudentAttendance
        INSERT INTO menus SET
		menu_name = 'StudentAttendance',
		parent_id = 3,
		menu_order = 3,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'studentAttendance.index',
		icon_class_name = 'bi-person-plus',
		route_parameters = NULL,
		menu_for = NULL;       

-- Insert into menu for StudentReportCard
        INSERT INTO menus SET
		menu_name = 'StudentReportCard',
		parent_id = 3,
		menu_order = 3,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'export-cpr.index',
		icon_class_name = 'bi-eye',
		route_parameters = '{"id":"@user_id"}',
		menu_for = 'For Student';   

-- Insert into menu for TeacherStaffList
        INSERT INTO menus SET
		menu_name = 'TeacherStaffList',
		parent_id = 6,
		menu_order = 4,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'teacher.list',
		icon_class_name = 'bi-person-video2',
		route_parameters = '{"id":"@user_id"}',
		menu_for = null;

-- Insert into menu for TeacherStaffAttendance
        INSERT INTO menus SET
		menu_name = 'TeacherStaffAttendance',
		parent_id = 6,
		menu_order = 4,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'staffAttendance.index',
		icon_class_name = 'bi-person-plus',
		route_parameters = null,
		menu_for = null;

-- Insert into menu for TeacherAssigned
        INSERT INTO menus SET
		menu_name = 'TeacherAssigned',
		parent_id = 6,
		menu_order = 4,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'assigned.teachers.index',
		icon_class_name = 'bi-person-plus',
		route_parameters = null,
		menu_for = null;

-- Insert into menu for TakeDaily5C
        INSERT INTO menus SET
		menu_name = 'TakeDaily5C',
		parent_id = 7,
		menu_order = 5,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'daily-cpr.index',
		icon_class_name = 'bi-eye',
		route_parameters = null,
		menu_for = null;

-- Insert into menu for ReviewDaily5C
        INSERT INTO menus SET
		menu_name = 'ReviewDaily5C',
		parent_id = 7,
		menu_order = 5,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'daily-cpr.review',
		icon_class_name = 'bi-eye',
		route_parameters = null,
		menu_for = null;

-- Insert into menu for Monthly5C
        INSERT INTO menus SET
		menu_name = 'Monthly5CReportAndAveraage',
		parent_id = 7,
		menu_order = 5,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'monthly-cpr.index',
		icon_class_name = 'bi-eye',
		route_parameters = null,
		menu_for = null;

-- Insert into menu for QuarterlyCpr
        INSERT INTO menus SET
		menu_name = 'QuarterlyCpr',
		parent_id = 7,
		menu_order = 5,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'quarly-cpr.index',
		icon_class_name = 'bi-eye',
		route_parameters = null,
		menu_for = null;

-- Insert into menu for ExamSchedule
        INSERT INTO menus SET
		menu_name = 'ExamSchedule',
		parent_id = 8,
		menu_order = 6,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'exam.list',
		icon_class_name = 'bi-file-text',
		route_parameters = null,
		menu_for = null;

-- Insert into menu for GradingSetup
        INSERT INTO menus SET
		menu_name = 'GradingSetup',
		parent_id = 8,
		menu_order = 6,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'exam.list',
		icon_class_name = 'bi-file-ruled',
		route_parameters = null,
		menu_for = null;

-- Insert into menu for TakeMarks
        INSERT INTO menus SET
		menu_name = 'TakeMarks',
		parent_id = 8,
		menu_order = 6,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'course.mark.create',
		icon_class_name = 'bi-file-plus',
		route_parameters = null,
		menu_for = null;

-- Insert into menu for ReportGrading
        INSERT INTO menus SET
		menu_name = 'ReportGrading',
		parent_id = 8,
		menu_order = 6,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'marks.view',
		icon_class_name = 'bi-eye',
		route_parameters = '{"id":"@user_id"}',
		menu_for = 'For Student';

-- Insert into menu for AssetsList
        INSERT INTO menus SET
		menu_name = 'AssetsList',
		parent_id = 9,
		menu_order = 7,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'roomassets.list',
		icon_class_name = 'bi-boxes',
		route_parameters =null,
		menu_for = null;

-- Insert into menu for AssetsSetup
        INSERT INTO menus SET
		menu_name = 'AssetsSetup',
		parent_id = 9,
		menu_order = 7,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'rschoolassets.index',
		icon_class_name = 'bi-box-seam',
		route_parameters =null,
		menu_for = null;

-- Insert into menu for CreateNotice
        INSERT INTO menus SET
		menu_name = 'CreateNotice',
		parent_id = 10,
		menu_order = 8,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'notice.index',
		icon_class_name = 'bi-megaphone',
		route_parameters =null,
		menu_for = null;

-- Insert into menu for TimetableList
        INSERT INTO menus SET
		menu_name = 'TimetableList',
		parent_id = 11,
		menu_order = 9,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'routine.list',
		icon_class_name = 'bi-calendar4-range',
		route_parameters =null,
		menu_for = 'For Admin';

-- Insert into menu for SchoolSetup
        INSERT INTO menus SET
		menu_name = 'SchoolSetup',
		parent_id = 12,
		menu_order = 10,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'academic.setting',
		icon_class_name = 'bi-tools',
		route_parameters =null,
		menu_for = null;

-- Insert into menu for RoleManagement
        INSERT INTO menus SET
		menu_name = 'RoleManagement',
		parent_id = 12,
		menu_order = 10,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'roles.index',
		icon_class_name = 'bi-building',
		route_parameters =null,
		menu_for = null;

-- Insert into menu for GradePromotion
        INSERT INTO menus SET
		menu_name = 'GradePromotion',
		parent_id = 12,
		menu_order = 10,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'promotions.list',
		icon_class_name = 'bi-sort-numeric-up-alt',
		route_parameters =null,
		menu_for = null;

-- Insert into menu for SchoolFeePayment
	INSERT INTO menus SET
		menu_name = 'SchoolFeePayment',
		parent_id = 13,
		menu_order = 11,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'schoolfeespayment.index',
		icon_class_name = 'bi-currency-exchange',
		route_parameters ='{"all":"all"}',
		menu_for = null;

-- Insert into menu for TeacherPayroll
        INSERT INTO menus SET
		menu_name = 'TeacherPayroll',
		parent_id = 13,
		menu_order = 11,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'teacherfeespayment.list',
		icon_class_name = 'bi-currency-exchange',
		route_parameters ='{"all":"all"}',
		menu_for = null;

-- Insert into menu for MenuManagement
        INSERT INTO menus SET
		menu_name = 'MenuManagement',
		parent_id = null,
		menu_order = 12,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = null,
		icon_class_name = 'bi-eye',
		route_parameters =null,
		menu_for = null;

-- Insert into menu for MenuPermission
        INSERT INTO menus SET
		menu_name = 'MenuPermission',
		parent_id = '39',
		menu_order = 12,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'menu-permissions.create',
		icon_class_name = 'bi-eye',
		route_parameters =null,
		menu_for = null;

-- Insert into menu for AddressSetup
        INSERT INTO menus SET
		menu_name = 'AddressSetup',
		parent_id = '12',
		menu_order = 10,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'townships.index',
		icon_class_name = 'bi-geo-alt-fill',
		route_parameters =null,
		menu_for = null;

-- Insert into menu for ExamReport
        INSERT INTO menus SET
		menu_name = 'ExamReport',
		parent_id = null,
		menu_order = '13',
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = null,
		icon_class_name = 'bi-file-text',
		route_parameters =null,
		menu_for = null;

-- Insert into menu for CPRReport
        INSERT INTO menus SET
		menu_name = 'CPRReport',
		parent_id = null,
		menu_order = '14',
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = null,
		icon_class_name = 'bi-eye',
		route_parameters =null,
		menu_for = null;

-- Insert into menu for AttendanceReport
        INSERT INTO menus SET
		menu_name = 'AttendanceReport',
		parent_id = null,
		menu_order = '15',
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = null,
		icon_class_name = 'bi-person-plus',
		route_parameters =null,
		menu_for = null;


-- scripts after import menus table 
delete from menu_permissions where id<>0;
alter table menu_permissions auto_increment=1;


INSERT INTO menu_permissions SET
   menu_id=39,
   access_level='RW',
   role_name='Admin',
   created_at = NOW(),
   updated_at = NOW();
   
INSERT INTO menu_permissions SET
   menu_id=5,
   access_level='RW',
   role_name='Admin',
   created_at = NOW(),
   updated_at = NOW();
-- update menu dashboard route
   UPDATE `newsmstestingdb`.`menus` SET `route_url` = 'admin-dashboard' WHERE (`id` = '1');


-- ======================

-- Add ferry_take_fees and hostel_stay_fees in school_classes table
alter table school_classes add ferry_take_fees decimal(18,2) NOT NULL default(0.0);
alter table school_classes add hostel_stay_fees decimal(18,2) NOT NULL default(0.0);


-- For Class Display Order Stat run from 
ALTER TABLE school_classes
ADD display_order INT NULL;

DELIMITER $$

CREATE TRIGGER school_classes_auto_display_order
BEFORE INSERT ON school_classes
FOR EACH ROW
BEGIN
    IF NEW.display_order IS NULL THEN
        SET NEW.display_order = (
            SELECT IFNULL(MAX(display_order), 0) + 1
            FROM school_classes
            WHERE session_id = NEW.session_id
        );
    END IF;
END$$

DELIMITER ;

 -- For Class Display Oder end 

-- Add joined_date column in users table
 Alter table users add column joined_date date NULL;
 
--- Create holidays Table
CREATE TABLE holidays (
    id BIGINT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    holiday_date DATE NOT NULL,
    note TEXT NULL,
    is_show_on_notice TINYINT(1) DEFAULT 0,
    session_id BIGINT NULL,
    created_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
);

-- Insert into menu for Holidays
INSERT INTO menus SET
		menu_name = 'Holiday',
		parent_id = NULL,
		menu_order = 11,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'holidays.index',
		icon_class_name = 'bi-megaphone',
		route_parameters = NULL,
		menu_for = NULL;

-- Add is_inactive, reason, is_inactive_date columns in users table
ALTER TABLE users
ADD COLUMN is_inactive TINYINT(1) NOT NULL DEFAULT 0,
ADD COLUMN reason VARCHAR(255) NULL,
ADD COLUMN is_inactive_date DATE NULL;
		
-- set section-id to nullable
ALTER TABLE `newsmstestingdb`.`promotions` 
CHANGE COLUMN `section_id` `section_id` INT UNSIGNED NULL ;

UPDATE menus SET `route_url` = 'routine.view' WHERE (`id` = '33');

-- Add section_id in attendances table
alter table attendances
add column section_id INT NULL ;

-- Add grading_rules table

CREATE TABLE grading_rules (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    class_id BIGINT UNSIGNED NOT NULL,
    course_id BIGINT UNSIGNED NOT NULL,
    session_id BIGINT UNSIGNED NOT NULL,
    grade VARCHAR(5) NOT NULL,
    min_mark INT NOT NULL,
    max_mark INT NOT NULL,
    created_at TIMESTAMP NULL DEFAULT NULL,
    updated_at TIMESTAMP NULL DEFAULT NULL,
    UNIQUE KEY unique_class_course_session_grade (class_id, course_id, session_id, grade)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Add Current yr Column 2026/03/11
ALTER TABLE school_sessions
ADD COLUMN is_current_year tinyint NULL;

-- Add unique constraint for session_name in school_sessions table
ALTER TABLE school_sessions
ADD CONSTRAINT unique_session_name UNIQUE (session_name);

-- Add emial in users table
ALTER TABLE new_sms_db.users
ADD email VARCHAR(255) NULL;

-- Add UserManagement menu
INSERT INTO menus SET
		menu_name = 'UserManagement',
		parent_id = NULL,
		menu_order = 16,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = NULL,
		icon_class_name = 'bi-person-lines-fill',
		route_parameters = NULL,
		menu_for = NULL;

		INSERT INTO menus SET
		menu_name = 'UserList',
		parent_id = 48,
		menu_order = 16,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'users.list',
		icon_class_name = 'bi-person-lines-fill',
		route_parameters = NULL,
		menu_for = NULL;

-- Add Message box
CREATE TABLE message_box (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    sender_id BIGINT NOT NULL,
    sender_type ENUM('Parent','Student') NOT NULL,
    receiver_id BIGINT NULL,
    receiver_type ENUM('SpecificTeacher','SchoolFeesPayment','General','LeaveRequest') NULL,
    session_id BIGINT UNSIGNED NOT NULL,
    class_id BIGINT UNSIGNED NOT NULL,
    subject VARCHAR(255) NULL,
    message TEXT NOT NULL,
    comments TEXT NULL,
    status ENUM('Open','Closed','Seen') DEFAULT 'Open',
    school_fees_payment_img_url VARCHAR(255) NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NULL,
    is_delete TINYINT(1) NOT NULL DEFAULT 0,
    requested_date  TIMESTAMP NULL,
    requested_status ENUM('HalfDay','FullDay') DEFAULT 'FullDay',
    -- Foreign keys
    FOREIGN KEY (session_id) REFERENCES school_sessions(id),
    FOREIGN KEY (class_id) REFERENCES school_classes(id)
);

-- Insert into menu for MessageBox
INSERT INTO menus SET
		menu_name = 'MessageBox',
		parent_id = 48,
		menu_order = 16,
		is_active = 1,
		created_at = NOW(),
		updated_at = NOW(),
		route_url = 'messagebox.index',
		icon_class_name = 'bi-person-lines-fill',
		route_parameters = NULL,
		menu_for = NULL;

alter table school_fees_payments add ferry_take_fees decimal(18,2) NOT NULL default(0.0);
alter table school_fees_payments add hostel_stay_fees decimal(18,2) NOT NULL default(0.0);

-- student_certificates table for grade promotion
CREATE TABLE student_certificates (
id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
student_id BIGINT UNSIGNED NOT NULL,
promotion_id BIGINT UNSIGNED NOT NULL,
completed_level VARCHAR(50) NOT NULL , -- completed_level VARCHAR(8) NOT NULL 
certificate_no VARCHAR(255) NOT NULL,
session_id BIGINT UNSIGNED NOT NULL, -- 1,2 
issued_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
issued_by BIGINT UNSIGNED NULL,
file_path VARCHAR(255) NULL,
regions_state_id BIGINT UNSIGNED NOT NULL,
distinct_id BIGINT UNSIGNED NOT NULL,
township_id BIGINT UNSIGNED NOT NULL,  
generated_status  VARCHAR(10) NOT NULL, -- eg 'generated', 'revoked' DEFAULT 'generated'
created_at TIMESTAMP NULL DEFAULT NULL,
updated_at TIMESTAMP NULL DEFAULT NULL,
-- Foreign keys
FOREIGN KEY (student_id) REFERENCES users(id),
FOREIGN KEY (session_id) REFERENCES school_sessions(id),
FOREIGN KEY (regions_state_id) REFERENCES regions_states(id),
FOREIGN KEY (distinct_id) REFERENCES distincts(id),
FOREIGN KEY (township_id) REFERENCES townships(id),
-- Constraints
UNIQUE KEY unique_certificate_no (certificate_no),
UNIQUE KEY unique_student_session (student_id, session_id),
INDEX idx_student (student_id),
INDEX idx_session (session_id),
INDEX idx_level (completed_level)
);

-- run in terminal for img driver 
--  composer require intervention/image

ALTER TABLE teacher_lecture_fees_payments
ADD COLUMN received_img_url TEXT NULL;

ALTER TABLE attendances_staff
ADD COLUMN check_in_latitude DECIMAL(10,8) NULL,
ADD COLUMN check_in_longitude DECIMAL(11,8) NULL,
ADD COLUMN check_out_latitude DECIMAL(10,8) NULL,
ADD COLUMN check_out_longitude DECIMAL(11,8) NULL,
ADD COLUMN check_in_time TIME NULL,
ADD COLUMN check_out_time TIME NULL;
ADD COLUMN out_status ENUM('Present','Late','EarlyOut') DEFAULT 'Present';

CREATE TABLE school_locations(
    id BIGINT PRIMARY KEY AUTO_INCREMENT,
   school_name VARCHAR(100) NOT NULL, -- e.g., 'TOP ONE Campus', 'North Stadium'
    school_open_time  TIME NOT NULL ,-- eg 09:00,
    school_close_time  TIME NOT NULL, -- eg 15:30,
    latitude DECIMAL(10, 8) NOT NULL,
    longitude DECIMAL(11, 8) NOT NULL,
    allowed_radius INT DEFAULT 100,
    -- Automated timestamps
--Leave request table
-- CREATE TABLE leave_requests (
--     id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
--     student_id BIGINT UNSIGNED NOT NULL,
--     teacher_id BIGINT UNSIGNED NOT NULL,
--     class_id BIGINT UNSIGNED NOT NULL,
--     section_id BIGINT UNSIGNED NULL,
--     session_id BIGINT UNSIGNED NOT NULL,
--     leave_type ENUM('Sick','Casual','Emergency','Other') DEFAULT 'Casual',
--     leave_day_behavior ENUM('FullDayLeave','HalfDayLeave') DEFAULT 'FullDayLeave',
--     from_date DATE NOT NULL,
--     to_date DATE NOT NULL,
--     reason TEXT NOT NULL,
--     status ENUM('Pending','Approved','Rejected' ) DEFAULT 'Pending',
--     teacher_remark TEXT NULL,
--     created_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP,
--     updated_at TIMESTAMP NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
-- );

INSERT INTO `menus` (`menu_name`, `menu_order`, `is_active`, `icon_class_name`,`route_url`) VALUES ('CheckInCheckOut', '17', '1', 'bi bi-person-check-fill','staffattendance.checkinoutlist');

INSERT INTO `menus` (`menu_name`, `menu_order`, `is_active`, `icon_class_name`) VALUES ('CheckInOutAttandance', '17', '1', 'bi bi-person-check-fill');
UPDATE `menus` SET `parent_id` = '51' WHERE (`id` = '50');
INSERT INTO `menus` (`menu_name`, `parent_id`, `menu_order`, `is_active`, `route_url`, `icon_class_name`) VALUES ('CheckInOutList', '51', '17', '1', 'staffattendance.checkinoutlists', 'bi bi-person-check-fill');

-- Insert into menu for Leave Request
INSERT INTO menus SET
    menu_name = 'LeaveRequest',
    parent_id = 3,
    menu_order = 3,
    is_active = 1,
    created_at = NOW(),
    updated_at = NOW(),
    route_url = 'leaverequests.index',
    icon_class_name = 'bi-calendar-check',
    route_parameters = NULL,
    menu_for = NULL;
-- Add school_locations column
Alter table school_locations add column  late_after TIME null, add column early_out_before TIME null;

-- Insert SchoolLocationSetup in Menu table
INSERT INTO `sms_db`.`menus` (`menu_name`, `parent_id`, `menu_order`, `is_active`, `created_at`, `route_url`, `icon_class_name`)
VALUES ('SchoolLocationSetup', '12', '10', '1', '2026-05-11 17:50:55', 'schoolLocations.index', 'bi bi-mortarboard-fill');

-- Insert into menu for AssetsReport
INSERT INTO menus SET
    menu_name = 'AssetsReport',
    parent_id = 9,
    menu_order = 3,
    is_active = 1,
    created_at = NOW(),
    updated_at = NOW(),
    route_url = 'assetsreport.index',
    icon_class_name = 'bi-calendar-check',
    route_parameters = NULL,
    menu_for = NULL

-- Add attached_file_url column in room_asset_items table
alter table room_asset_items add attached_file_url text Null;

-- Add expense_types table
CREATE TABLE expense_types (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    expense_type_name VARCHAR(255) NOT NULL UNIQUE,
    expense_type_description TEXT NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    created_by VARCHAR(255) NOT NULL,
    updated_at TIMESTAMP NULL DEFAULT NULL,
    updated_by VARCHAR(255) NULL
);

-- Add expense_headers table
CREATE TABLE expense_headers (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    expense_header_name VARCHAR(255) NOT NULL UNIQUE,
    expense_header_description TEXT NULL,
    expensed_at DATETIME NOT NULL,
    notes TEXT NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    created_by BIGINT UNSIGNED NOT NULL,
    updated_at TIMESTAMP NULL DEFAULT NULL,
    updated_by BIGINT UNSIGNED NULL,

    CONSTRAINT fk_expense_headers_created_by
        FOREIGN KEY (created_by)
        REFERENCES users(id)
        ON DELETE RESTRICT
        ON UPDATE CASCADE,

    CONSTRAINT fk_expense_headers_updated_by
        FOREIGN KEY (updated_by)
        REFERENCES users(id)
        ON DELETE SET NULL
        ON UPDATE CASCADE
);

-- Add expense_details table
INSERT INTO menus SET
    menu_name = 'Expense',
    parent_id = 13,
    menu_order = 3,
    is_active = 1,
    created_at = NOW(),
    updated_at = NOW(),
    route_url = 'expenses.index',
    icon_class_name = 'bi-calendar-check',
    route_parameters = NULL,
    menu_for = NULL

--Add expense_types table
    INSERT INTO menus SET
    menu_name = 'ExpenseType',
    parent_id = 13,
    menu_order = 4,
    is_active = 1,
    created_at = NOW(),
    updated_at = NOW(),
    route_url = 'expensetypes.index',
    icon_class_name = 'bi-calendar-check',
    route_parameters = NULL,
    menu_for = NULL

---Add expense_report table
    INSERT INTO menus SET
    menu_name = 'ExpenseReport',
    parent_id = 13,
    menu_order = 4,
    is_active = 1,
    created_at = NOW(),
    updated_at = NOW(),
    route_url = 'expensesreport.index',
    icon_class_name = 'bi-calendar-check',
    route_parameters = NULL,
    menu_for = NULL

-- Add expense_items table
    CREATE TABLE expense_items (
    id BIGINT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    expense_header_id BIGINT UNSIGNED NOT NULL,
    expense_type_id BIGINT UNSIGNED NOT NULL,
    expense_cost_amount DECIMAL(18,2) NOT NULL,
    `count` INT NULL,
    attached_file_url VARCHAR(255) NULL,
    notes TEXT NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    created_by BIGINT UNSIGNED NOT NULL,
    updated_at TIMESTAMP NULL DEFAULT NULL,
    updated_by BIGINT UNSIGNED NULL,

    CONSTRAINT fk_expense_items_header
        FOREIGN KEY (expense_header_id)
        REFERENCES expense_headers(id)
        ON DELETE CASCADE
        ON UPDATE CASCADE,

    CONSTRAINT fk_expense_items_type
        FOREIGN KEY (expense_type_id)
        REFERENCES expense_types(id)
        ON DELETE RESTRICT
        ON UPDATE CASCADE,

    CONSTRAINT fk_expense_items_created_by
        FOREIGN KEY (created_by)
        REFERENCES users(id)
        ON DELETE RESTRICT
        ON UPDATE CASCADE,

    CONSTRAINT fk_expense_items_updated_by
        FOREIGN KEY (updated_by)
        REFERENCES users(id)
        ON DELETE SET NULL
        ON UPDATE CASCADE
);
