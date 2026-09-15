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
    `regions_state_id` bigint unsigned NOT NULL,
    `created_at` timestamp NULL DEFAULT NULL,
    `updated_at` timestamp NULL DEFAULT NULL,
    CONSTRAINT `fk_region_state_id` FOREIGN KEY (`regions_state_id`) REFERENCES `regions_states`(`id`) ON DELETE CASCADE ON UPDATE CASCADE,
    UNIQUE KEY `unique_city_name` (`city_name`, `city_id`),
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

-- School Regions_States Table
CREATE TABLE `regions_states` (
    `id` bigint unsigned NOT NULL AUTO_INCREMENT,
    `region_state_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
    `order_no` INT NOT NULL,
    `created_at` timestamp NULL DEFAULT NULL,
    `updated_at` timestamp NULL DEFAULT NULL,
    PRIMARY KEY (`id`)
) ENGINE = InnoDB AUTO_INCREMENT = 3 DEFAULT CHARSET = utf8mb4 COLLATE = utf8mb4_unicode_ci;


CREATE TABLE school_infos(
    id BIGINT AUTO_INCREMENT PRIMARY KEY,
    school_name VARCHAR(255) NOT NULL,
    school_level VARCHAR(255) NOT NULL,
    contact_phone_no VARCHAR(255) NOT NULL,
    contact_email VARCHAR(255) NOT NULL,
    is_approved VARCHAR(255) default(0),
    regions_state_id bigint unsigned NOT NULL,
    city_id bigint unsigned NOT NULL,
    township_id bigint unsigned NOT NULL,
    address_detail TEXT NOT NULL,
    created_at timestamp NULL DEFAULT NULL,
    updated_at timestamp NULL DEFAULT NULL,
    CONSTRAINT `school_infos_retions_states_id` FOREIGN KEY (`regions_state_id`) REFERENCES `regions_states` (`id`),
    CONSTRAINT `school_infos_cities_id` FOREIGN KEY (`city_id`) REFERENCES `cities` (`id`),
    CONSTRAINT `school_infos_townships_id` FOREIGN KEY (`township_id`) REFERENCES `townships` (`id`)
);

ALTER TABLE users ADD school_info_id BIGINT NULL;

CREATE TABLE `distincts` (
    `id` bigint unsigned NOT NULL AUTO_INCREMENT,
    `distinct_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
    `order_no` INT NOT NULL,
    `regions_state_id` bigint unsigned NULL ,
    `created_at` timestamp NULL DEFAULT NULL,
    `updated_at` timestamp NULL DEFAULT NULL,
    PRIMARY KEY (`id`),
    CONSTRAINT `distincts_retions_states_id` FOREIGN KEY (`regions_state_id`) REFERENCES `regions_states` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

ALTER TABLE school_infos ADD school_organization nvarchar(255) NOT NULL;
ALTER TABLE townships ADD distinct_id BIGINT UNSIGNED  NULL;
ALTER TABLE cities ADD township_id BIGINT UNSIGNED  NULL;
alter table cities drop column regions_state_id;
ALTER TABLE school_infos ADD distinct_id BIGINT UNSIGNED  NULL;

--to update menus school info--
--	44	SchoolInfo		29	1	2025-09-21 18:44:41	2025-09-21 18:44:41	school-infos.create	bi-calendar4-range

ALTER TABLE `smis`.`school_infos`
CHANGE COLUMN `school_level` `school_level` VARCHAR(255) NULL ,
CHANGE COLUMN `contact_phone_no` `contact_phone_no` VARCHAR(255) NULL ,
CHANGE COLUMN `contact_email` `contact_email` VARCHAR(255) NULL ;
-- adding the parent_address2 to use mother's address detain in student entry process 
ALTER TABLE student_parent_infos ADD parent_address2 varchar(255)  NULL;
-- student table schema for smis
CREATE TABLE `students` (
                            `id` bigint unsigned NOT NULL AUTO_INCREMENT,
                            `student_name` varchar(255)   NOT NULL,
                            `photo` varchar(255)   NULL,
                            `nrc` varchar(255)   NULL,
                            `level` varchar(2)   NOT NULL,
                            `dob` varchar(255)   NOT NULL,
                            `gender` varchar(255)   NOT NULL,
                            `regions_state_id` bigint unsigned NOT NULL ,
                            `distinct_id` bigint unsigned NOT NULL ,
                            `township_id` bigint unsigned NOT NULL ,
                            `school_info_id` bigint NOT NULL ,
                            `created_at` timestamp NULL DEFAULT NULL,
                            `updated_at` timestamp NULL DEFAULT NULL,
                            PRIMARY KEY (`id`),
                            CONSTRAINT `student_retions_states_id` FOREIGN KEY (`regions_state_id`) REFERENCES `regions_states` (`id`),
                            CONSTRAINT `student_distincts_id` FOREIGN KEY (`distinct_id`) REFERENCES `distincts` (`id`),
                            CONSTRAINT `student_townships_id` FOREIGN KEY (`township_id`) REFERENCES `townships` (`id`),
                            CONSTRAINT `student_school_infos_id` FOREIGN KEY (`school_info_id`) REFERENCES `school_infos` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

ALTER TABLE `students` CHANGE `level` `level` VARCHAR(10) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL;
ALTER TABLE `school_infos` CHANGE `city_id` `city_id` BIGINT(20) UNSIGNED NULL;


--Insert into menu for StudentDataMigration
INSERT INTO menus SET
    menu_name = 'StudentDataMigration',
    parent_id = null,
    menu_order = 4,
    is_active = 1,
    created_at = NOW(),
    updated_at = NOW(),
    route_url = 'student.studentDataMigration',
    icon_class_name = 'bi-building',
    route_parameters = NULL,
    menu_for = NULL;

---Insert into menu for RegionStates and Distincts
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

-- Insert last attended school details
Alter table students add column last_attended_school_name varchar(255) NOT NULL ;
Alter table students add column last_attended_school_township varchar(255) NOT NULL; 
Alter table students add column last_attended_school_grade varchar(255) NOT NULL ;
Alter table students add column last_attended_school_year varchar(255) NOT NULL ;
Alter table students  add column remark varchar(255) NULL;
-- Add student number----
Alter table students  add column student_number int not null;
ALTER TABLE `smis`.`student_parent_infos` 
CHANGE COLUMN `mother_name` `mother_name` VARCHAR(255)  NULL ;

-- School session --
Alter table students add column session_id bigint unsigned NOT NULL DEFAULT 0;
update students set session_id = 1;
Alter table school_sessions add column is_current_year tinyint(1) NOT NULL DEFAULT 0;
update school_sessions set is_current_year = 1 where id = 1;

-- Add report menu and submenus (10-03-2026)
UPDATE `menus` SET `menu_name` = 'Township', `menu_order` = '4' WHERE (`id` = '6');
UPDATE `menus` SET `menu_order` = '1' WHERE (`id` = '7');
INSERT INTO `menus` (`menu_name`, `parent_id`, `menu_order`, `is_active`, `created_at`, `updated_at`, `route_url`, `icon_class_name`) VALUES ('RegionState', '5', '2', '1', '2026-02-27 17:43:09', '2026-02-27 17:43:09', 'regionstates.index', 'bi-building');
INSERT INTO `menus` (`menu_name`, `parent_id`, `menu_order`, `is_active`, `created_at`, `updated_at`, `route_url`, `icon_class_name`) VALUES ('Distinct', '5', '3', '1', '2026-02-27 17:43:09', '2026-02-27 17:43:09', 'distincts.index', 'bi-building');
UPDATE `menus` SET `menu_order` = '5' WHERE (`id` = '8');

UPDATE `menus` SET `menu_order` = '7' WHERE (`id` = '13');
INSERT INTO `menus` (`menu_name`, `menu_order`, `created_at`, `updated_at`,`icon_class_name`) VALUES ('Report', '6', '2026-02-27 17:43:09', '2026-02-27 17:43:09','bi-person-lines-fill');
INSERT INTO `menus` (`menu_name`, `parent_id`, `menu_order`, `created_at`, `updated_at`, `route_url`, `icon_class_name`) VALUES ('StudentReport', '16', '1', '2026-02-27 17:43:09', '2026-02-27 17:43:09', 'student-report.list', 'bi-person-lines-fill');
INSERT INTO `menus` (`menu_name`, `parent_id`, `menu_order`, `created_at`, `updated_at`, `route_url`, `icon_class_name`) VALUES ('CampReport', '16', '2', '2026-02-27 17:43:09', '2026-02-27 17:43:09', 'camp-report.list', 'bi-person-lines-fill');

-- add inactive column in students table (10-03-2026)
ALTER TABLE students
ADD is_inactive TINYINT(1) DEFAULT 0,
ADD inactive_date datetime NULL,
ADD reason VARCHAR(255) NULL;

-- Add null allow
ALTER TABLE students
MODIFY nrc VARCHAR(255) NULL,
MODIFY last_attended_school_name VARCHAR(255) NULL,
MODIFY last_attended_school_township VARCHAR(255) NULL,
MODIFY last_attended_school_grade VARCHAR(50) NULL,
MODIFY last_attended_school_year VARCHAR(20) NULL,
MODIFY remark TEXT NULL;

INSERT INTO `nfpe`.`menus` (`menu_name`, `parent_id`, `menu_order`, `is_active`, `created_at`, `updated_at`, `route_url`, `icon_class_name`) VALUES ('InactiveStudents', '52', '3', '1', '2026-02-28 00:13:09', '2026-03-10 15:28:19', 'inactivestudentreport.list', 'bi-person-lines-fill');

-- Add student_documents table
CREATE TABLE `student_documents` (
  `id` bigint unsigned NOT NULL AUTO_INCREMENT,
  `student_id` bigint unsigned NOT NULL,
  `document_name` varchar(200) NOT NULL,
  `mime_type` varchar(200) NOT NULL,
  `file_path` varchar(200) NOT NULL,
  `file_size` varchar(200) NOT NULL,
  `uploaded_by` bigint unsigned NOT NULL,
  `session_id` bigint unsigned NOT NULL,
  `inactive` tinyint(1) NOT NULL default (0),
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=2636 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
-- handle for duplicate case camp data 
ALTER TABLE school_infos ADD UNIQUE (school_organization,school_name,regions_state_id,distinct_id, township_id);

ALTER TABLE school_infos
ADD is_inactive TINYINT(1) DEFAULT 0,
ADD inactive_date datetime NULL,
ADD reason VARCHAR(255) NULL;

INSERT INTO `nfpe`.`menus` (`menu_name`, `parent_id`, `menu_order`, `is_active`, `created_at`, `updated_at`, `route_url`, `icon_class_name`) VALUES ('InactiveSchools', '52', '4', '1', '2026-02-28 00:13:09', '2026-02-28 00:13:09', 'inactive-schools.list', 'bi-person-lines-fill');

-- menu icon
UPDATE `nfpe`.`menus` SET `icon_class_name` = 'Permission.svg' WHERE (`id` = '6');
UPDATE `nfpe`.`menus` SET `icon_class_name` = 'Dashboard.svg' WHERE (`id` = '1');
UPDATE `nfpe`.`menus` SET `icon_class_name` = 'Permission.svg' WHERE (`id` = '4');
UPDATE `nfpe`.`menus` SET `icon_class_name` = 'Master-Setup.svg' WHERE (`id` = '5');
UPDATE `nfpe`.`menus` SET `icon_class_name` = 'Student.svg' WHERE (`id` = '9');
UPDATE `nfpe`.`menus` SET `icon_class_name` = 'Student.svg' WHERE (`id` = '10');
UPDATE `nfpe`.`menus` SET `icon_class_name` = 'Camp.svg' WHERE (`id` = '12');
UPDATE `nfpe`.`menus` SET `icon_class_name` = 'Report.svg' WHERE (`id` = '52');

--  php artisan db:seed --class=PermissionSeeder

UPDATE roles SET `guard_name` = 'web' WHERE (`id` = '1');
UPDATE roles SET `guard_name` = 'web' WHERE (`id` = '2');
UPDATE roles SET `guard_name` = 'web' WHERE (`id` = '3');
UPDATE roles SET `guard_name` = 'web' WHERE (`id` = '4');

-- grand total menu
INSERT INTO menus (`menu_name`, `parent_id`, `parent_menu_order`, `menu_order`, `is_active`, `created_at`, `updated_at`, `route_url`, `icon_class_name`) VALUES ('GrandTotal', '15', '0', '5', '1', '2026-03-30 00:13:09', '2026-03-30 00:13:09', 'grandtotal', 'bi-person-lines-fill');

