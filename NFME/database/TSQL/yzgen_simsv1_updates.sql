-- phpMyAdmin SQL Dump
-- version 5.2.2
-- https://www.phpmyadmin.net/
--
-- Host: localhost:3306
-- Generation Time: Jan 20, 2026 at 03:26 PM
-- Server version: 8.0.41-cll-lve
-- PHP Version: 8.4.16

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `yzgen_simsv1`
--

-- --------------------------------------------------------

--
-- Table structure for table `academic_settings`
--

CREATE TABLE `academic_settings` (
  `id` bigint UNSIGNED NOT NULL,
  `attendance_type` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'section',
  `marks_submission_status` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT 'off',
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `academic_settings`
--

INSERT INTO `academic_settings` (`id`, `attendance_type`, `marks_submission_status`, `created_at`, `updated_at`) VALUES
(1, 'course', 'on', NULL, NULL);

-- --------------------------------------------------------

--
-- Table structure for table `assessment_criteria`
--

CREATE TABLE `assessment_criteria` (
  `id` bigint NOT NULL,
  `criteria_name` varchar(255) COLLATE utf8mb4_croatian_ci NOT NULL,
  `display_order` int NOT NULL,
  `created_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_croatian_ci;

--
-- Dumping data for table `assessment_criteria`
--

INSERT INTO `assessment_criteria` (`id`, `criteria_name`, `display_order`, `created_at`, `updated_at`) VALUES
(1, 'ဆက်သွယ်ပြောဆိုခြင်း<br/>Communication', 1, '2025-09-11 07:12:07', NULL),
(2, 'ပူးပေါင်းဆောင်ရွက်ခြင်း<br/>Collaboration', 2, '2025-09-11 07:12:23', NULL),
(3, 'ဆန်းသစ်တီထွင်ဖန်တီးခြင်း<br/>Creativity and Innovation', 3, '2025-09-11 07:12:36', NULL),
(4, 'လေးနက်စွာဆန်းစစ်ဝေဖန်ခြင်း<br/>Critical Thinking', 4, '2025-09-11 07:12:47', NULL),
(5, 'နိုင်ငံသားကောင်းစိတ်ဓါတ်ရှိခြင်း<br/>Citizenship', 5, '2025-09-11 07:12:58', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `assigned_teachers`
--

CREATE TABLE `assigned_teachers` (
  `id` bigint UNSIGNED NOT NULL,
  `teacher_id` int UNSIGNED NOT NULL,
  `semester_id` int UNSIGNED NOT NULL,
  `class_id` int UNSIGNED NOT NULL,
  `section_id` int UNSIGNED NOT NULL,
  `course_id` int UNSIGNED NOT NULL,
  `session_id` int UNSIGNED NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL,
  `is_main_on_class_subject` tinyint(1) DEFAULT '0'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `assignments`
--

CREATE TABLE `assignments` (
  `id` bigint UNSIGNED NOT NULL,
  `teacher_id` int UNSIGNED NOT NULL,
  `semester_id` int UNSIGNED NOT NULL,
  `class_id` int UNSIGNED NOT NULL,
  `section_id` int UNSIGNED NOT NULL,
  `course_id` int UNSIGNED NOT NULL,
  `session_id` int UNSIGNED NOT NULL,
  `assignment_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `assignment_file_path` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `attendances`
--

CREATE TABLE `attendances` (
  `id` bigint UNSIGNED NOT NULL,
  `class_id` int UNSIGNED NOT NULL DEFAULT '0',
  `student_id` int UNSIGNED NOT NULL,
  `status` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `session_id` int UNSIGNED NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL,
  `remarks` text COLLATE utf8mb4_unicode_ci,
  `attendanced_date` timestamp NOT NULL DEFAULT '0000-00-00 00:00:00'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `attendances_staff`
--

CREATE TABLE `attendances_staff` (
  `id` bigint UNSIGNED NOT NULL,
  `staff_id` int UNSIGNED NOT NULL,
  `position` text COLLATE utf8mb4_unicode_ci NOT NULL,
  `status` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `session_id` int UNSIGNED NOT NULL,
  `remarks` text COLLATE utf8mb4_unicode_ci,
  `attendanced_date` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `cache`
--

CREATE TABLE `cache` (
  `key` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `value` mediumtext COLLATE utf8mb4_unicode_ci NOT NULL,
  `expiration` int NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `cache`
--

INSERT INTO `cache` (`key`, `value`, `expiration`) VALUES
('sikhi_cache_spatie.permission.cache', 'a:3:{s:5:\"alias\";a:3:{s:1:\"a\";s:2:\"id\";s:1:\"b\";s:4:\"name\";s:1:\"c\";s:10:\"guard_name\";}s:11:\"permissions\";a:62:{i:0;a:3:{s:1:\"a\";i:1;s:1:\"b\";s:12:\"create users\";s:1:\"c\";s:3:\"web\";}i:1;a:3:{s:1:\"a\";i:2;s:1:\"b\";s:10:\"view users\";s:1:\"c\";s:3:\"web\";}i:2;a:3:{s:1:\"a\";i:3;s:1:\"b\";s:10:\"edit users\";s:1:\"c\";s:3:\"web\";}i:3;a:3:{s:1:\"a\";i:4;s:1:\"b\";s:12:\"delete users\";s:1:\"c\";s:3:\"web\";}i:4;a:3:{s:1:\"a\";i:5;s:1:\"b\";s:16:\"promote students\";s:1:\"c\";s:3:\"web\";}i:5;a:3:{s:1:\"a\";i:6;s:1:\"b\";s:14:\"create notices\";s:1:\"c\";s:3:\"web\";}i:6;a:3:{s:1:\"a\";i:7;s:1:\"b\";s:12:\"view notices\";s:1:\"c\";s:3:\"web\";}i:7;a:3:{s:1:\"a\";i:8;s:1:\"b\";s:12:\"edit notices\";s:1:\"c\";s:3:\"web\";}i:8;a:3:{s:1:\"a\";i:9;s:1:\"b\";s:14:\"delete notices\";s:1:\"c\";s:3:\"web\";}i:9;a:3:{s:1:\"a\";i:10;s:1:\"b\";s:13:\"create events\";s:1:\"c\";s:3:\"web\";}i:10;a:3:{s:1:\"a\";i:11;s:1:\"b\";s:11:\"view events\";s:1:\"c\";s:3:\"web\";}i:11;a:3:{s:1:\"a\";i:12;s:1:\"b\";s:11:\"edit events\";s:1:\"c\";s:3:\"web\";}i:12;a:3:{s:1:\"a\";i:13;s:1:\"b\";s:13:\"delete events\";s:1:\"c\";s:3:\"web\";}i:13;a:3:{s:1:\"a\";i:14;s:1:\"b\";s:14:\"create syllabi\";s:1:\"c\";s:3:\"web\";}i:14;a:3:{s:1:\"a\";i:15;s:1:\"b\";s:12:\"view syllabi\";s:1:\"c\";s:3:\"web\";}i:15;a:3:{s:1:\"a\";i:16;s:1:\"b\";s:12:\"edit syllabi\";s:1:\"c\";s:3:\"web\";}i:16;a:3:{s:1:\"a\";i:17;s:1:\"b\";s:14:\"delete syllabi\";s:1:\"c\";s:3:\"web\";}i:17;a:3:{s:1:\"a\";i:18;s:1:\"b\";s:15:\"create routines\";s:1:\"c\";s:3:\"web\";}i:18;a:3:{s:1:\"a\";i:19;s:1:\"b\";s:13:\"view routines\";s:1:\"c\";s:3:\"web\";}i:19;a:3:{s:1:\"a\";i:20;s:1:\"b\";s:13:\"edit routines\";s:1:\"c\";s:3:\"web\";}i:20;a:3:{s:1:\"a\";i:21;s:1:\"b\";s:15:\"delete routines\";s:1:\"c\";s:3:\"web\";}i:21;a:3:{s:1:\"a\";i:22;s:1:\"b\";s:12:\"create exams\";s:1:\"c\";s:3:\"web\";}i:22;a:3:{s:1:\"a\";i:23;s:1:\"b\";s:10:\"view exams\";s:1:\"c\";s:3:\"web\";}i:23;a:3:{s:1:\"a\";i:24;s:1:\"b\";s:12:\"delete exams\";s:1:\"c\";s:3:\"web\";}i:24;a:3:{s:1:\"a\";i:25;s:1:\"b\";s:17:\"create exams rule\";s:1:\"c\";s:3:\"web\";}i:25;a:3:{s:1:\"a\";i:26;s:1:\"b\";s:15:\"view exams rule\";s:1:\"c\";s:3:\"web\";}i:26;a:3:{s:1:\"a\";i:27;s:1:\"b\";s:15:\"edit exams rule\";s:1:\"c\";s:3:\"web\";}i:27;a:3:{s:1:\"a\";i:28;s:1:\"b\";s:17:\"delete exams rule\";s:1:\"c\";s:3:\"web\";}i:28;a:3:{s:1:\"a\";i:29;s:1:\"b\";s:18:\"view exams history\";s:1:\"c\";s:3:\"web\";}i:29;a:3:{s:1:\"a\";i:30;s:1:\"b\";s:22:\"create grading systems\";s:1:\"c\";s:3:\"web\";}i:30;a:3:{s:1:\"a\";i:31;s:1:\"b\";s:20:\"view grading systems\";s:1:\"c\";s:3:\"web\";}i:31;a:3:{s:1:\"a\";i:32;s:1:\"b\";s:20:\"edit grading systems\";s:1:\"c\";s:3:\"web\";}i:32;a:3:{s:1:\"a\";i:33;s:1:\"b\";s:22:\"delete grading systems\";s:1:\"c\";s:3:\"web\";}i:33;a:3:{s:1:\"a\";i:34;s:1:\"b\";s:27:\"create grading systems rule\";s:1:\"c\";s:3:\"web\";}i:34;a:3:{s:1:\"a\";i:35;s:1:\"b\";s:25:\"view grading systems rule\";s:1:\"c\";s:3:\"web\";}i:35;a:3:{s:1:\"a\";i:36;s:1:\"b\";s:25:\"edit grading systems rule\";s:1:\"c\";s:3:\"web\";}i:36;a:3:{s:1:\"a\";i:37;s:1:\"b\";s:27:\"delete grading systems rule\";s:1:\"c\";s:3:\"web\";}i:37;a:3:{s:1:\"a\";i:38;s:1:\"b\";s:16:\"take attendances\";s:1:\"c\";s:3:\"web\";}i:38;a:3:{s:1:\"a\";i:39;s:1:\"b\";s:16:\"view attendances\";s:1:\"c\";s:3:\"web\";}i:39;a:3:{s:1:\"a\";i:40;s:1:\"b\";s:23:\"update attendances type\";s:1:\"c\";s:3:\"web\";}i:40;a:3:{s:1:\"a\";i:41;s:1:\"b\";s:18:\"submit assignments\";s:1:\"c\";s:3:\"web\";}i:41;a:3:{s:1:\"a\";i:42;s:1:\"b\";s:18:\"create assignments\";s:1:\"c\";s:3:\"web\";}i:42;a:3:{s:1:\"a\";i:43;s:1:\"b\";s:16:\"view assignments\";s:1:\"c\";s:3:\"web\";}i:43;a:3:{s:1:\"a\";i:44;s:1:\"b\";s:10:\"save marks\";s:1:\"c\";s:3:\"web\";}i:44;a:3:{s:1:\"a\";i:45;s:1:\"b\";s:10:\"view marks\";s:1:\"c\";s:3:\"web\";}i:45;a:3:{s:1:\"a\";i:46;s:1:\"b\";s:22:\"create school sessions\";s:1:\"c\";s:3:\"web\";}i:46;a:3:{s:1:\"a\";i:47;s:1:\"b\";s:16:\"create semesters\";s:1:\"c\";s:3:\"web\";}i:47;a:3:{s:1:\"a\";i:48;s:1:\"b\";s:14:\"view semesters\";s:1:\"c\";s:3:\"web\";}i:48;a:3:{s:1:\"a\";i:49;s:1:\"b\";s:14:\"edit semesters\";s:1:\"c\";s:3:\"web\";}i:49;a:3:{s:1:\"a\";i:50;s:1:\"b\";s:15:\"assign teachers\";s:1:\"c\";s:3:\"web\";}i:50;a:3:{s:1:\"a\";i:51;s:1:\"b\";s:14:\"create courses\";s:1:\"c\";s:3:\"web\";}i:51;a:3:{s:1:\"a\";i:52;s:1:\"b\";s:12:\"view courses\";s:1:\"c\";s:3:\"web\";}i:52;a:3:{s:1:\"a\";i:53;s:1:\"b\";s:12:\"edit courses\";s:1:\"c\";s:3:\"web\";}i:53;a:3:{s:1:\"a\";i:54;s:1:\"b\";s:22:\"view academic settings\";s:1:\"c\";s:3:\"web\";}i:54;a:3:{s:1:\"a\";i:55;s:1:\"b\";s:30:\"update marks submission window\";s:1:\"c\";s:3:\"web\";}i:55;a:3:{s:1:\"a\";i:56;s:1:\"b\";s:24:\"update browse by session\";s:1:\"c\";s:3:\"web\";}i:56;a:3:{s:1:\"a\";i:57;s:1:\"b\";s:14:\"create classes\";s:1:\"c\";s:3:\"web\";}i:57;a:3:{s:1:\"a\";i:58;s:1:\"b\";s:12:\"view classes\";s:1:\"c\";s:3:\"web\";}i:58;a:3:{s:1:\"a\";i:59;s:1:\"b\";s:12:\"edit classes\";s:1:\"c\";s:3:\"web\";}i:59;a:3:{s:1:\"a\";i:60;s:1:\"b\";s:15:\"create sections\";s:1:\"c\";s:3:\"web\";}i:60;a:3:{s:1:\"a\";i:61;s:1:\"b\";s:13:\"view sections\";s:1:\"c\";s:3:\"web\";}i:61;a:3:{s:1:\"a\";i:62;s:1:\"b\";s:13:\"edit sections\";s:1:\"c\";s:3:\"web\";}}s:5:\"roles\";a:0:{}}', 1763568334),
('sims_cache_spatie.permission.cache', 'a:3:{s:5:\"alias\";a:3:{s:1:\"a\";s:2:\"id\";s:1:\"b\";s:4:\"name\";s:1:\"c\";s:10:\"guard_name\";}s:11:\"permissions\";a:62:{i:0;a:3:{s:1:\"a\";i:1;s:1:\"b\";s:12:\"create users\";s:1:\"c\";s:3:\"web\";}i:1;a:3:{s:1:\"a\";i:2;s:1:\"b\";s:10:\"view users\";s:1:\"c\";s:3:\"web\";}i:2;a:3:{s:1:\"a\";i:3;s:1:\"b\";s:10:\"edit users\";s:1:\"c\";s:3:\"web\";}i:3;a:3:{s:1:\"a\";i:4;s:1:\"b\";s:12:\"delete users\";s:1:\"c\";s:3:\"web\";}i:4;a:3:{s:1:\"a\";i:5;s:1:\"b\";s:16:\"promote students\";s:1:\"c\";s:3:\"web\";}i:5;a:3:{s:1:\"a\";i:6;s:1:\"b\";s:14:\"create notices\";s:1:\"c\";s:3:\"web\";}i:6;a:3:{s:1:\"a\";i:7;s:1:\"b\";s:12:\"view notices\";s:1:\"c\";s:3:\"web\";}i:7;a:3:{s:1:\"a\";i:8;s:1:\"b\";s:12:\"edit notices\";s:1:\"c\";s:3:\"web\";}i:8;a:3:{s:1:\"a\";i:9;s:1:\"b\";s:14:\"delete notices\";s:1:\"c\";s:3:\"web\";}i:9;a:3:{s:1:\"a\";i:10;s:1:\"b\";s:13:\"create events\";s:1:\"c\";s:3:\"web\";}i:10;a:3:{s:1:\"a\";i:11;s:1:\"b\";s:11:\"view events\";s:1:\"c\";s:3:\"web\";}i:11;a:3:{s:1:\"a\";i:12;s:1:\"b\";s:11:\"edit events\";s:1:\"c\";s:3:\"web\";}i:12;a:3:{s:1:\"a\";i:13;s:1:\"b\";s:13:\"delete events\";s:1:\"c\";s:3:\"web\";}i:13;a:3:{s:1:\"a\";i:14;s:1:\"b\";s:14:\"create syllabi\";s:1:\"c\";s:3:\"web\";}i:14;a:3:{s:1:\"a\";i:15;s:1:\"b\";s:12:\"view syllabi\";s:1:\"c\";s:3:\"web\";}i:15;a:3:{s:1:\"a\";i:16;s:1:\"b\";s:12:\"edit syllabi\";s:1:\"c\";s:3:\"web\";}i:16;a:3:{s:1:\"a\";i:17;s:1:\"b\";s:14:\"delete syllabi\";s:1:\"c\";s:3:\"web\";}i:17;a:3:{s:1:\"a\";i:18;s:1:\"b\";s:15:\"create routines\";s:1:\"c\";s:3:\"web\";}i:18;a:3:{s:1:\"a\";i:19;s:1:\"b\";s:13:\"view routines\";s:1:\"c\";s:3:\"web\";}i:19;a:3:{s:1:\"a\";i:20;s:1:\"b\";s:13:\"edit routines\";s:1:\"c\";s:3:\"web\";}i:20;a:3:{s:1:\"a\";i:21;s:1:\"b\";s:15:\"delete routines\";s:1:\"c\";s:3:\"web\";}i:21;a:3:{s:1:\"a\";i:22;s:1:\"b\";s:12:\"create exams\";s:1:\"c\";s:3:\"web\";}i:22;a:3:{s:1:\"a\";i:23;s:1:\"b\";s:10:\"view exams\";s:1:\"c\";s:3:\"web\";}i:23;a:3:{s:1:\"a\";i:24;s:1:\"b\";s:12:\"delete exams\";s:1:\"c\";s:3:\"web\";}i:24;a:3:{s:1:\"a\";i:25;s:1:\"b\";s:17:\"create exams rule\";s:1:\"c\";s:3:\"web\";}i:25;a:3:{s:1:\"a\";i:26;s:1:\"b\";s:15:\"view exams rule\";s:1:\"c\";s:3:\"web\";}i:26;a:3:{s:1:\"a\";i:27;s:1:\"b\";s:15:\"edit exams rule\";s:1:\"c\";s:3:\"web\";}i:27;a:3:{s:1:\"a\";i:28;s:1:\"b\";s:17:\"delete exams rule\";s:1:\"c\";s:3:\"web\";}i:28;a:3:{s:1:\"a\";i:29;s:1:\"b\";s:18:\"view exams history\";s:1:\"c\";s:3:\"web\";}i:29;a:3:{s:1:\"a\";i:30;s:1:\"b\";s:22:\"create grading systems\";s:1:\"c\";s:3:\"web\";}i:30;a:3:{s:1:\"a\";i:31;s:1:\"b\";s:20:\"view grading systems\";s:1:\"c\";s:3:\"web\";}i:31;a:3:{s:1:\"a\";i:32;s:1:\"b\";s:20:\"edit grading systems\";s:1:\"c\";s:3:\"web\";}i:32;a:3:{s:1:\"a\";i:33;s:1:\"b\";s:22:\"delete grading systems\";s:1:\"c\";s:3:\"web\";}i:33;a:3:{s:1:\"a\";i:34;s:1:\"b\";s:27:\"create grading systems rule\";s:1:\"c\";s:3:\"web\";}i:34;a:3:{s:1:\"a\";i:35;s:1:\"b\";s:25:\"view grading systems rule\";s:1:\"c\";s:3:\"web\";}i:35;a:3:{s:1:\"a\";i:36;s:1:\"b\";s:25:\"edit grading systems rule\";s:1:\"c\";s:3:\"web\";}i:36;a:3:{s:1:\"a\";i:37;s:1:\"b\";s:27:\"delete grading systems rule\";s:1:\"c\";s:3:\"web\";}i:37;a:3:{s:1:\"a\";i:38;s:1:\"b\";s:16:\"take attendances\";s:1:\"c\";s:3:\"web\";}i:38;a:3:{s:1:\"a\";i:39;s:1:\"b\";s:16:\"view attendances\";s:1:\"c\";s:3:\"web\";}i:39;a:3:{s:1:\"a\";i:40;s:1:\"b\";s:23:\"update attendances type\";s:1:\"c\";s:3:\"web\";}i:40;a:3:{s:1:\"a\";i:41;s:1:\"b\";s:18:\"submit assignments\";s:1:\"c\";s:3:\"web\";}i:41;a:3:{s:1:\"a\";i:42;s:1:\"b\";s:18:\"create assignments\";s:1:\"c\";s:3:\"web\";}i:42;a:3:{s:1:\"a\";i:43;s:1:\"b\";s:16:\"view assignments\";s:1:\"c\";s:3:\"web\";}i:43;a:3:{s:1:\"a\";i:44;s:1:\"b\";s:10:\"save marks\";s:1:\"c\";s:3:\"web\";}i:44;a:3:{s:1:\"a\";i:45;s:1:\"b\";s:10:\"view marks\";s:1:\"c\";s:3:\"web\";}i:45;a:3:{s:1:\"a\";i:46;s:1:\"b\";s:22:\"create school sessions\";s:1:\"c\";s:3:\"web\";}i:46;a:3:{s:1:\"a\";i:47;s:1:\"b\";s:16:\"create semesters\";s:1:\"c\";s:3:\"web\";}i:47;a:3:{s:1:\"a\";i:48;s:1:\"b\";s:14:\"view semesters\";s:1:\"c\";s:3:\"web\";}i:48;a:3:{s:1:\"a\";i:49;s:1:\"b\";s:14:\"edit semesters\";s:1:\"c\";s:3:\"web\";}i:49;a:3:{s:1:\"a\";i:50;s:1:\"b\";s:15:\"assign teachers\";s:1:\"c\";s:3:\"web\";}i:50;a:3:{s:1:\"a\";i:51;s:1:\"b\";s:14:\"create courses\";s:1:\"c\";s:3:\"web\";}i:51;a:3:{s:1:\"a\";i:52;s:1:\"b\";s:12:\"view courses\";s:1:\"c\";s:3:\"web\";}i:52;a:3:{s:1:\"a\";i:53;s:1:\"b\";s:12:\"edit courses\";s:1:\"c\";s:3:\"web\";}i:53;a:3:{s:1:\"a\";i:54;s:1:\"b\";s:22:\"view academic settings\";s:1:\"c\";s:3:\"web\";}i:54;a:3:{s:1:\"a\";i:55;s:1:\"b\";s:30:\"update marks submission window\";s:1:\"c\";s:3:\"web\";}i:55;a:3:{s:1:\"a\";i:56;s:1:\"b\";s:24:\"update browse by session\";s:1:\"c\";s:3:\"web\";}i:56;a:3:{s:1:\"a\";i:57;s:1:\"b\";s:14:\"create classes\";s:1:\"c\";s:3:\"web\";}i:57;a:3:{s:1:\"a\";i:58;s:1:\"b\";s:12:\"view classes\";s:1:\"c\";s:3:\"web\";}i:58;a:3:{s:1:\"a\";i:59;s:1:\"b\";s:12:\"edit classes\";s:1:\"c\";s:3:\"web\";}i:59;a:3:{s:1:\"a\";i:60;s:1:\"b\";s:15:\"create sections\";s:1:\"c\";s:3:\"web\";}i:60;a:3:{s:1:\"a\";i:61;s:1:\"b\";s:13:\"view sections\";s:1:\"c\";s:3:\"web\";}i:61;a:3:{s:1:\"a\";i:62;s:1:\"b\";s:13:\"edit sections\";s:1:\"c\";s:3:\"web\";}}s:5:\"roles\";a:0:{}}', 1768869062),
('yzgen_sms_cache_spatie.permission.cache', 'a:3:{s:5:\"alias\";a:3:{s:1:\"a\";s:2:\"id\";s:1:\"b\";s:4:\"name\";s:1:\"c\";s:10:\"guard_name\";}s:11:\"permissions\";a:62:{i:0;a:3:{s:1:\"a\";i:1;s:1:\"b\";s:12:\"create users\";s:1:\"c\";s:3:\"web\";}i:1;a:3:{s:1:\"a\";i:2;s:1:\"b\";s:10:\"view users\";s:1:\"c\";s:3:\"web\";}i:2;a:3:{s:1:\"a\";i:3;s:1:\"b\";s:10:\"edit users\";s:1:\"c\";s:3:\"web\";}i:3;a:3:{s:1:\"a\";i:4;s:1:\"b\";s:12:\"delete users\";s:1:\"c\";s:3:\"web\";}i:4;a:3:{s:1:\"a\";i:5;s:1:\"b\";s:16:\"promote students\";s:1:\"c\";s:3:\"web\";}i:5;a:3:{s:1:\"a\";i:6;s:1:\"b\";s:14:\"create notices\";s:1:\"c\";s:3:\"web\";}i:6;a:3:{s:1:\"a\";i:7;s:1:\"b\";s:12:\"view notices\";s:1:\"c\";s:3:\"web\";}i:7;a:3:{s:1:\"a\";i:8;s:1:\"b\";s:12:\"edit notices\";s:1:\"c\";s:3:\"web\";}i:8;a:3:{s:1:\"a\";i:9;s:1:\"b\";s:14:\"delete notices\";s:1:\"c\";s:3:\"web\";}i:9;a:3:{s:1:\"a\";i:10;s:1:\"b\";s:13:\"create events\";s:1:\"c\";s:3:\"web\";}i:10;a:3:{s:1:\"a\";i:11;s:1:\"b\";s:11:\"view events\";s:1:\"c\";s:3:\"web\";}i:11;a:3:{s:1:\"a\";i:12;s:1:\"b\";s:11:\"edit events\";s:1:\"c\";s:3:\"web\";}i:12;a:3:{s:1:\"a\";i:13;s:1:\"b\";s:13:\"delete events\";s:1:\"c\";s:3:\"web\";}i:13;a:3:{s:1:\"a\";i:14;s:1:\"b\";s:14:\"create syllabi\";s:1:\"c\";s:3:\"web\";}i:14;a:3:{s:1:\"a\";i:15;s:1:\"b\";s:12:\"view syllabi\";s:1:\"c\";s:3:\"web\";}i:15;a:3:{s:1:\"a\";i:16;s:1:\"b\";s:12:\"edit syllabi\";s:1:\"c\";s:3:\"web\";}i:16;a:3:{s:1:\"a\";i:17;s:1:\"b\";s:14:\"delete syllabi\";s:1:\"c\";s:3:\"web\";}i:17;a:3:{s:1:\"a\";i:18;s:1:\"b\";s:15:\"create routines\";s:1:\"c\";s:3:\"web\";}i:18;a:3:{s:1:\"a\";i:19;s:1:\"b\";s:13:\"view routines\";s:1:\"c\";s:3:\"web\";}i:19;a:3:{s:1:\"a\";i:20;s:1:\"b\";s:13:\"edit routines\";s:1:\"c\";s:3:\"web\";}i:20;a:3:{s:1:\"a\";i:21;s:1:\"b\";s:15:\"delete routines\";s:1:\"c\";s:3:\"web\";}i:21;a:3:{s:1:\"a\";i:22;s:1:\"b\";s:12:\"create exams\";s:1:\"c\";s:3:\"web\";}i:22;a:3:{s:1:\"a\";i:23;s:1:\"b\";s:10:\"view exams\";s:1:\"c\";s:3:\"web\";}i:23;a:3:{s:1:\"a\";i:24;s:1:\"b\";s:12:\"delete exams\";s:1:\"c\";s:3:\"web\";}i:24;a:3:{s:1:\"a\";i:25;s:1:\"b\";s:17:\"create exams rule\";s:1:\"c\";s:3:\"web\";}i:25;a:3:{s:1:\"a\";i:26;s:1:\"b\";s:15:\"view exams rule\";s:1:\"c\";s:3:\"web\";}i:26;a:3:{s:1:\"a\";i:27;s:1:\"b\";s:15:\"edit exams rule\";s:1:\"c\";s:3:\"web\";}i:27;a:3:{s:1:\"a\";i:28;s:1:\"b\";s:17:\"delete exams rule\";s:1:\"c\";s:3:\"web\";}i:28;a:3:{s:1:\"a\";i:29;s:1:\"b\";s:18:\"view exams history\";s:1:\"c\";s:3:\"web\";}i:29;a:3:{s:1:\"a\";i:30;s:1:\"b\";s:22:\"create grading systems\";s:1:\"c\";s:3:\"web\";}i:30;a:3:{s:1:\"a\";i:31;s:1:\"b\";s:20:\"view grading systems\";s:1:\"c\";s:3:\"web\";}i:31;a:3:{s:1:\"a\";i:32;s:1:\"b\";s:20:\"edit grading systems\";s:1:\"c\";s:3:\"web\";}i:32;a:3:{s:1:\"a\";i:33;s:1:\"b\";s:22:\"delete grading systems\";s:1:\"c\";s:3:\"web\";}i:33;a:3:{s:1:\"a\";i:34;s:1:\"b\";s:27:\"create grading systems rule\";s:1:\"c\";s:3:\"web\";}i:34;a:3:{s:1:\"a\";i:35;s:1:\"b\";s:25:\"view grading systems rule\";s:1:\"c\";s:3:\"web\";}i:35;a:3:{s:1:\"a\";i:36;s:1:\"b\";s:25:\"edit grading systems rule\";s:1:\"c\";s:3:\"web\";}i:36;a:3:{s:1:\"a\";i:37;s:1:\"b\";s:27:\"delete grading systems rule\";s:1:\"c\";s:3:\"web\";}i:37;a:3:{s:1:\"a\";i:38;s:1:\"b\";s:16:\"take attendances\";s:1:\"c\";s:3:\"web\";}i:38;a:3:{s:1:\"a\";i:39;s:1:\"b\";s:16:\"view attendances\";s:1:\"c\";s:3:\"web\";}i:39;a:3:{s:1:\"a\";i:40;s:1:\"b\";s:23:\"update attendances type\";s:1:\"c\";s:3:\"web\";}i:40;a:3:{s:1:\"a\";i:41;s:1:\"b\";s:18:\"submit assignments\";s:1:\"c\";s:3:\"web\";}i:41;a:3:{s:1:\"a\";i:42;s:1:\"b\";s:18:\"create assignments\";s:1:\"c\";s:3:\"web\";}i:42;a:3:{s:1:\"a\";i:43;s:1:\"b\";s:16:\"view assignments\";s:1:\"c\";s:3:\"web\";}i:43;a:3:{s:1:\"a\";i:44;s:1:\"b\";s:10:\"save marks\";s:1:\"c\";s:3:\"web\";}i:44;a:3:{s:1:\"a\";i:45;s:1:\"b\";s:10:\"view marks\";s:1:\"c\";s:3:\"web\";}i:45;a:3:{s:1:\"a\";i:46;s:1:\"b\";s:22:\"create school sessions\";s:1:\"c\";s:3:\"web\";}i:46;a:3:{s:1:\"a\";i:47;s:1:\"b\";s:16:\"create semesters\";s:1:\"c\";s:3:\"web\";}i:47;a:3:{s:1:\"a\";i:48;s:1:\"b\";s:14:\"view semesters\";s:1:\"c\";s:3:\"web\";}i:48;a:3:{s:1:\"a\";i:49;s:1:\"b\";s:14:\"edit semesters\";s:1:\"c\";s:3:\"web\";}i:49;a:3:{s:1:\"a\";i:50;s:1:\"b\";s:15:\"assign teachers\";s:1:\"c\";s:3:\"web\";}i:50;a:3:{s:1:\"a\";i:51;s:1:\"b\";s:14:\"create courses\";s:1:\"c\";s:3:\"web\";}i:51;a:3:{s:1:\"a\";i:52;s:1:\"b\";s:12:\"view courses\";s:1:\"c\";s:3:\"web\";}i:52;a:3:{s:1:\"a\";i:53;s:1:\"b\";s:12:\"edit courses\";s:1:\"c\";s:3:\"web\";}i:53;a:3:{s:1:\"a\";i:54;s:1:\"b\";s:22:\"view academic settings\";s:1:\"c\";s:3:\"web\";}i:54;a:3:{s:1:\"a\";i:55;s:1:\"b\";s:30:\"update marks submission window\";s:1:\"c\";s:3:\"web\";}i:55;a:3:{s:1:\"a\";i:56;s:1:\"b\";s:24:\"update browse by session\";s:1:\"c\";s:3:\"web\";}i:56;a:3:{s:1:\"a\";i:57;s:1:\"b\";s:14:\"create classes\";s:1:\"c\";s:3:\"web\";}i:57;a:3:{s:1:\"a\";i:58;s:1:\"b\";s:12:\"view classes\";s:1:\"c\";s:3:\"web\";}i:58;a:3:{s:1:\"a\";i:59;s:1:\"b\";s:12:\"edit classes\";s:1:\"c\";s:3:\"web\";}i:59;a:3:{s:1:\"a\";i:60;s:1:\"b\";s:15:\"create sections\";s:1:\"c\";s:3:\"web\";}i:60;a:3:{s:1:\"a\";i:61;s:1:\"b\";s:13:\"view sections\";s:1:\"c\";s:3:\"web\";}i:61;a:3:{s:1:\"a\";i:62;s:1:\"b\";s:13:\"edit sections\";s:1:\"c\";s:3:\"web\";}}s:5:\"roles\";a:0:{}}', 1763650726);

-- --------------------------------------------------------

--
-- Table structure for table `cache_locks`
--

CREATE TABLE `cache_locks` (
  `key` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `owner` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `expiration` int NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `chapter_end_types`
--

CREATE TABLE `chapter_end_types` (
  `id` bigint NOT NULL,
  `chapter_end_name` varchar(100) COLLATE utf8mb4_croatian_ci NOT NULL COMMENT 'Assessment type name',
  `display_order` tinyint NOT NULL COMMENT 'Display order in reports',
  `created_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_croatian_ci COMMENT='Assessment types for student evaluations';

--
-- Dumping data for table `chapter_end_types`
--

INSERT INTO `chapter_end_types` (`id`, `chapter_end_name`, `display_order`, `created_at`, `updated_at`) VALUES
(1, 'Chapter End Test', 1, '2025-08-29 23:56:19', '2025-08-29 23:56:19'),
(2, 'Midterm Test', 2, '2025-08-29 23:56:19', '2025-08-29 23:56:19'),
(3, 'Chapter End Test 2', 3, '2025-08-29 23:56:19', '2025-08-29 23:56:19'),
(4, 'Year End Test', 4, '2025-08-29 23:56:19', '2025-08-29 23:56:19');

-- --------------------------------------------------------

--
-- Table structure for table `cities`
--

CREATE TABLE `cities` (
  `id` bigint UNSIGNED NOT NULL,
  `city_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL,
  `township_id` bigint UNSIGNED DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `courses`
--

CREATE TABLE `courses` (
  `id` bigint UNSIGNED NOT NULL,
  `course_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `course_type` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `class_id` int UNSIGNED NOT NULL,
  `semester_id` int UNSIGNED NOT NULL,
  `session_id` int UNSIGNED NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `courses`
--

INSERT INTO `courses` (`id`, `course_name`, `course_type`, `class_id`, `semester_id`, `session_id`, `created_at`, `updated_at`) VALUES
(5, 'မြန်မာစာ', 'Core', 6, 1, 1, '2025-06-30 23:13:35', '2025-06-30 23:13:35'),
(6, 'English', 'Core', 6, 1, 1, '2025-06-30 23:13:45', '2025-06-30 23:13:45'),
(7, 'သင်္ချာ', 'Core', 6, 1, 1, '2025-06-30 23:13:51', '2025-07-05 18:37:53'),
(9, 'သမိုင်း', 'Core', 6, 1, 1, '2025-06-30 23:14:07', '2025-07-05 18:38:45'),
(10, 'သဘာ၀ပထဝီဝင်', 'Core', 6, 1, 1, '2025-06-30 23:14:13', '2025-07-05 18:39:07'),
(11, 'သိပ္ပံ', 'Core', 6, 1, 1, '2025-06-30 23:14:37', '2025-06-30 23:14:37'),
(15, 'မြန်မာစာ', 'Core', 7, 1, 1, '2025-07-05 18:49:46', '2025-07-05 18:49:46'),
(16, 'English', 'Core', 7, 1, 1, '2025-07-05 18:49:57', '2025-07-05 18:49:57'),
(17, 'သင်္ချာ', 'Core', 7, 1, 1, '2025-07-05 18:50:10', '2025-07-05 18:50:10'),
(18, 'သမိုင်း', 'Core', 7, 1, 1, '2025-07-05 18:50:41', '2025-07-05 18:50:41'),
(19, 'သဘာ၀ပထဝီဝင်', 'Core', 7, 1, 1, '2025-07-05 18:50:56', '2025-07-05 18:50:56'),
(20, 'သိပ္ပံ', 'Core', 7, 1, 1, '2025-07-05 18:51:37', '2025-07-05 18:51:37'),
(21, 'မြန်မာစာ', 'Core', 8, 1, 1, '2025-07-05 18:58:27', '2025-07-05 18:58:27'),
(23, 'English', 'Core', 8, 1, 1, '2025-07-05 18:59:15', '2025-07-05 18:59:15'),
(24, 'သင်္ချာ', 'Core', 8, 1, 1, '2025-07-05 18:59:39', '2025-07-05 18:59:39'),
(25, 'သမိုင်း', 'Core', 8, 1, 1, '2025-07-05 18:59:48', '2025-07-05 18:59:48'),
(26, 'သဘာ၀ပထဝီဝင်', 'Core', 8, 1, 1, '2025-07-05 19:00:03', '2025-07-05 19:00:03'),
(27, 'သိပ္ပံ', 'Core', 8, 1, 1, '2025-07-05 19:00:19', '2025-07-05 19:00:19'),
(28, 'မြန်မာစာ', 'Core', 9, 1, 1, '2025-07-05 19:01:12', '2025-07-05 19:01:12'),
(29, 'English', 'Core', 9, 1, 1, '2025-07-05 19:01:22', '2025-07-05 19:01:22'),
(30, 'သင်္ချာ', 'Core', 9, 1, 1, '2025-07-05 19:01:32', '2025-07-05 19:01:32'),
(31, 'သမိုင်း', 'Core', 9, 1, 1, '2025-07-05 19:01:44', '2025-07-05 19:01:44'),
(32, 'သဘာ၀ပထဝီဝင်', 'Core', 9, 1, 1, '2025-07-05 19:02:00', '2025-07-05 19:02:00'),
(33, 'သိပ္ပံ', 'Core', 9, 1, 1, '2025-07-05 19:02:06', '2025-07-05 19:02:06'),
(34, 'မြန်မာစာ', 'Core', 10, 1, 1, '2025-07-05 19:03:20', '2025-07-05 19:03:20'),
(35, 'English', 'Core', 10, 1, 1, '2025-07-05 19:03:33', '2025-07-05 19:03:33'),
(36, 'သင်္ချာ', 'Core', 10, 1, 1, '2025-07-05 19:03:43', '2025-07-05 19:03:43'),
(37, 'Physics', 'Core', 10, 1, 1, '2025-07-05 19:04:22', '2025-07-05 19:04:22'),
(38, 'Chemistry', 'Core', 10, 1, 1, '2025-07-05 19:04:33', '2025-07-05 19:04:33'),
(39, 'Economics', 'Core', 10, 1, 1, '2025-07-05 19:04:49', '2025-07-05 19:04:49'),
(40, 'Biology', 'Core', 10, 1, 1, '2025-07-05 19:05:11', '2025-07-05 19:05:11'),
(41, 'မြန်မာစာ', 'Core', 11, 1, 1, '2025-07-05 19:06:10', '2025-07-05 19:06:10'),
(42, 'English', 'Core', 11, 1, 1, '2025-07-05 19:06:24', '2025-07-05 19:06:24'),
(43, 'သင်္ချာ', 'Core', 11, 1, 1, '2025-07-05 19:06:36', '2025-07-05 19:06:36'),
(44, 'Physics', 'Core', 11, 1, 1, '2025-07-05 19:06:51', '2025-07-05 19:06:51'),
(45, 'Chemistry', 'Core', 11, 1, 1, '2025-07-05 19:07:01', '2025-07-05 19:11:18'),
(46, 'Biology', 'Core', 11, 1, 1, '2025-07-05 19:07:11', '2025-07-05 19:07:11'),
(47, 'Economic', 'Core', 11, 1, 1, '2025-07-05 19:07:58', '2025-07-05 19:10:09'),
(48, 'မြန်မာစာ', 'Core', 12, 1, 1, '2025-07-05 19:08:57', '2025-07-05 19:08:57'),
(49, 'English', 'Core', 12, 1, 1, '2025-07-05 19:09:07', '2025-07-05 19:09:07'),
(50, 'သင်္ချာ', 'Core', 12, 1, 1, '2025-07-05 19:09:18', '2025-07-05 19:09:18'),
(51, 'Physics', 'Core', 12, 1, 1, '2025-07-05 19:09:40', '2025-07-05 19:09:40'),
(52, 'Chemistry', 'Core', 12, 1, 1, '2025-07-05 19:10:31', '2025-07-05 19:10:31'),
(53, 'Economics', 'Core', 12, 1, 1, '2025-07-05 19:10:49', '2025-07-05 19:10:49'),
(54, 'Biology', 'Core', 12, 1, 1, '2025-07-05 19:10:57', '2025-07-05 19:10:57'),
(55, 'ကာယ', 'Optional', 6, 1, 1, '2025-08-17 19:49:34', '2025-08-17 19:49:34'),
(56, 'ပန်းချီ', 'Optional', 6, 1, 1, '2025-08-17 20:08:25', '2025-08-17 20:08:25'),
(57, 'ပန်းချီ', 'Optional', 7, 1, 1, '2025-08-17 20:08:35', '2025-08-17 20:08:35'),
(58, 'ပန်းချီ', 'Optional', 8, 1, 1, '2025-08-17 20:08:42', '2025-08-17 20:08:42'),
(59, 'Grammer', 'Evening', 10, 1, 1, '2025-08-17 20:34:28', '2025-08-17 20:34:28'),
(60, 'Grammer', 'Evening', 11, 1, 1, '2025-08-17 20:34:37', '2025-08-17 20:34:37'),
(61, 'Grammer', 'Evening', 12, 1, 1, '2025-08-17 20:34:46', '2025-08-17 20:34:46');

-- --------------------------------------------------------

--
-- Table structure for table `daily_cprs`
--

CREATE TABLE `daily_cprs` (
  `id` bigint UNSIGNED NOT NULL,
  `assessment_criteria_id` bigint UNSIGNED NOT NULL,
  `class_id` bigint UNSIGNED NOT NULL,
  `student_id` bigint UNSIGNED NOT NULL,
  `coursed_teacher_id` bigint UNSIGNED NOT NULL,
  `reviewed_teacher_id` bigint UNSIGNED DEFAULT '0',
  `status` varchar(255) COLLATE utf8mb4_croatian_ci NOT NULL,
  `grade` char(1) COLLATE utf8mb4_croatian_ci NOT NULL,
  `notes` text COLLATE utf8mb4_croatian_ci,
  `recorded_at` date NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_croatian_ci;

-- --------------------------------------------------------

--
-- Table structure for table `distincts`
--

CREATE TABLE `distincts` (
  `id` bigint UNSIGNED NOT NULL,
  `distinct_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `order_no` int NOT NULL,
  `regions_state_id` bigint UNSIGNED DEFAULT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `distincts`
--

INSERT INTO `distincts` (`id`, `distinct_name`, `order_no`, `regions_state_id`, `created_at`, `updated_at`) VALUES
(43, 'မြဝတီ', 29, 11, '2026-01-12 05:44:26', '2026-01-14 06:16:13'),
(44, 'ကော့ကရိတ်', 2, 11, '2026-01-12 05:45:11', '2026-01-14 06:16:34'),
(45, 'ဟားခါး', 3, 9, '2026-01-12 05:45:56', '2026-01-14 06:16:24'),
(46, 'ပလက်ဝ', 4, 9, '2026-01-12 05:46:23', '2026-01-14 06:16:44'),
(47, 'မော်လမြိုင်', 5, 12, '2026-01-12 05:47:57', '2026-01-12 05:47:57'),
(48, 'သထုံ', 6, 12, '2026-01-12 05:48:19', '2026-01-12 05:48:19'),
(49, 'ပအိုဝ်ကိုယ်ပိုင် အုပ်ချုပ်ခွင့်ရဒေသ', 7, 6, '2026-01-12 05:49:03', '2026-01-19 23:33:20'),
(50, 'မူဆယ်', 8, 18, '2026-01-12 05:49:26', '2026-01-12 05:49:26'),
(51, 'ကလေး', 9, 16, '2026-01-12 05:49:55', '2026-01-12 05:49:55'),
(52, 'ကသာ', 10, 16, '2026-01-12 05:50:23', '2026-01-12 05:50:23'),
(53, 'စစ်ကိုင်း', 11, 16, '2026-01-12 05:50:47', '2026-01-12 05:50:47'),
(54, 'ရွှေဘို', 12, 16, '2026-01-12 05:51:11', '2026-01-12 05:51:11'),
(55, 'မုံရွာ', 13, 16, '2026-01-12 05:51:29', '2026-01-12 05:51:29'),
(56, 'တမူး', 14, 16, '2026-01-12 05:51:50', '2026-01-12 05:51:50'),
(57, 'မြိတ်', 15, 19, '2026-01-12 05:53:06', '2026-01-12 05:53:06'),
(58, 'ထားဝယ်', 16, 19, '2026-01-12 05:53:32', '2026-01-12 05:53:32'),
(59, 'ပဲခူး', 17, 4, '2026-01-12 05:53:51', '2026-01-12 05:53:51'),
(60, 'မကွေး', 18, 14, '2026-01-12 05:54:10', '2026-01-12 05:54:10'),
(61, 'မဟာအောင်မြေ', 19, 5, '2026-01-12 05:54:38', '2026-01-12 05:54:38'),
(62, 'အောင်မြေသာဇံ', 20, 5, '2026-01-12 05:55:02', '2026-01-12 05:55:02'),
(63, 'ပြင်ဦးလွင်', 21, 5, '2026-01-12 05:55:19', '2026-01-12 05:55:19'),
(64, 'အင်းစိန်', 22, 3, '2026-01-12 05:55:43', '2026-01-12 05:55:43'),
(65, 'သန်လျင်', 23, 3, '2026-01-12 05:56:00', '2026-01-12 05:56:00'),
(66, 'တွံတေး', 24, 3, '2026-01-12 05:56:21', '2026-01-12 05:56:21'),
(67, 'ဗိုလ်တထောင်', 25, 3, '2026-01-12 05:56:51', '2026-01-12 05:56:51'),
(68, 'ဒဂုံမြို့သစ်', 26, 3, '2026-01-12 05:57:15', '2026-01-12 05:58:46'),
(69, 'ဟင်္သာတ', 27, 7, '2026-01-12 05:58:11', '2026-01-12 06:14:12'),
(70, 'ဖလမ်း', 28, 9, '2026-01-12 06:11:54', '2026-01-14 06:17:13'),
(71, 'တီးတိန်', 30, 9, '2026-01-19 10:01:24', '2026-01-19 10:01:24'),
(72, 'မန္တလေး', 31, 5, '2026-01-19 23:36:04', '2026-01-19 23:36:04');

-- --------------------------------------------------------

--
-- Table structure for table `events`
--

CREATE TABLE `events` (
  `id` bigint UNSIGNED NOT NULL,
  `title` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `start` datetime NOT NULL,
  `end` datetime NOT NULL,
  `session_id` int UNSIGNED NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `exams`
--

CREATE TABLE `exams` (
  `id` bigint UNSIGNED NOT NULL,
  `exam_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `start_date` datetime NOT NULL,
  `end_date` datetime NOT NULL,
  `class_id` int UNSIGNED NOT NULL,
  `course_id` int UNSIGNED NOT NULL,
  `semester_id` int UNSIGNED NOT NULL,
  `session_id` int UNSIGNED NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL,
  `chapter_end_type_id` bigint DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `exams`
--

INSERT INTO `exams` (`id`, `exam_name`, `start_date`, `end_date`, `class_id`, `course_id`, `semester_id`, `session_id`, `created_at`, `updated_at`, `chapter_end_type_id`) VALUES
(1, 'လပတ်စာမေးပွဲ', '2025-06-16 09:00:00', '2025-06-16 12:00:00', 1, 1, 1, 1, '2025-06-12 04:04:30', '2025-06-12 04:04:30', 1),
(4, 'လပါတ်စာမေးပွဲ', '2025-07-01 09:21:00', '2025-07-01 10:21:00', 9, 28, 1, 1, '2025-07-21 13:52:02', '2025-07-21 13:52:02', 1),
(5, 'လပါတ်စာမေးပွဲ', '2025-07-01 13:22:00', '2025-07-01 14:22:00', 9, 29, 1, 1, '2025-07-21 13:52:46', '2025-07-21 13:52:46', 1),
(6, 'လပါတ်စာမေးပွဲ', '2025-07-02 09:23:00', '2025-07-02 10:23:00', 10, 34, 1, 1, '2025-07-21 13:53:23', '2025-07-21 13:53:23', 1),
(7, 'လပါတ်စာမေးပွဲ', '2025-07-02 13:23:00', '2025-07-02 14:23:00', 10, 35, 1, 1, '2025-07-21 13:53:59', '2025-07-21 13:53:59', 1),
(8, 'လပါတ်စာမေးပွဲ', '2025-07-03 09:24:00', '2025-07-03 10:24:00', 10, 36, 1, 1, '2025-07-21 13:54:45', '2025-07-21 13:54:45', 1);

-- --------------------------------------------------------

--
-- Table structure for table `exam_rules`
--

CREATE TABLE `exam_rules` (
  `id` bigint UNSIGNED NOT NULL,
  `total_marks` double NOT NULL,
  `pass_marks` double NOT NULL,
  `marks_distribution_note` text COLLATE utf8mb4_unicode_ci NOT NULL,
  `exam_id` int UNSIGNED NOT NULL,
  `session_id` int UNSIGNED NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `exam_rules`
--

INSERT INTO `exam_rules` (`id`, `total_marks`, `pass_marks`, `marks_distribution_note`, `exam_id`, `session_id`, `created_at`, `updated_at`) VALUES
(1, 100, 75, '80', 1, 1, '2025-06-12 04:07:55', '2025-06-12 04:07:55'),
(2, 100, 40, '75', 2, 1, '2025-07-21 00:59:11', '2025-07-21 00:59:11'),
(3, 100, 40, '75', 3, 1, '2025-07-21 00:59:33', '2025-07-21 00:59:33'),
(4, 100, 40, '75', 4, 1, '2025-07-21 14:01:09', '2025-07-21 14:01:09'),
(5, 100, 40, '75', 5, 1, '2025-07-21 14:01:39', '2025-07-21 14:01:39'),
(6, 100, 40, '75', 6, 1, '2025-07-21 14:02:11', '2025-07-21 14:02:11'),
(7, 100, 40, '75', 7, 1, '2025-07-21 14:07:07', '2025-07-21 14:07:07'),
(8, 100, 40, '80', 8, 1, '2025-07-21 14:07:23', '2025-07-21 14:07:23');

-- --------------------------------------------------------

--
-- Table structure for table `failed_jobs`
--

CREATE TABLE `failed_jobs` (
  `id` bigint UNSIGNED NOT NULL,
  `uuid` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `connection` text COLLATE utf8mb4_unicode_ci NOT NULL,
  `queue` text COLLATE utf8mb4_unicode_ci NOT NULL,
  `payload` longtext COLLATE utf8mb4_unicode_ci NOT NULL,
  `exception` longtext COLLATE utf8mb4_unicode_ci NOT NULL,
  `failed_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `final_marks`
--

CREATE TABLE `final_marks` (
  `id` bigint UNSIGNED NOT NULL,
  `calculated_marks` double NOT NULL DEFAULT '0',
  `final_marks` double NOT NULL DEFAULT '0',
  `note` text COLLATE utf8mb4_unicode_ci,
  `student_id` int UNSIGNED NOT NULL,
  `class_id` int UNSIGNED NOT NULL,
  `section_id` int UNSIGNED NOT NULL,
  `course_id` int UNSIGNED NOT NULL,
  `semester_id` int UNSIGNED NOT NULL,
  `session_id` int UNSIGNED NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `grade_rules`
--

CREATE TABLE `grade_rules` (
  `id` bigint UNSIGNED NOT NULL,
  `point` double NOT NULL,
  `grade` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `start_at` double NOT NULL,
  `end_at` double NOT NULL,
  `grading_system_id` int UNSIGNED NOT NULL,
  `session_id` int UNSIGNED NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `grading_systems`
--

CREATE TABLE `grading_systems` (
  `id` bigint UNSIGNED NOT NULL,
  `system_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `class_id` int UNSIGNED NOT NULL,
  `semester_id` int UNSIGNED NOT NULL,
  `session_id` int UNSIGNED NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `grading_systems`
--

INSERT INTO `grading_systems` (`id`, `system_name`, `class_id`, `semester_id`, `session_id`, `created_at`, `updated_at`) VALUES
(1, 'Grade-System-75Passed-80-D', 1, 1, 1, '2025-06-12 04:08:35', '2025-06-12 04:08:35'),
(2, 'Grade-System-75Passed-80-D', 2, 1, 1, '2025-06-20 18:26:53', '2025-06-20 18:26:53'),
(3, 'Grading Name 1', 6, 1, 1, '2025-07-14 16:22:27', '2025-07-14 16:22:27');

-- --------------------------------------------------------

--
-- Table structure for table `jobs`
--

CREATE TABLE `jobs` (
  `id` bigint UNSIGNED NOT NULL,
  `queue` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `payload` longtext COLLATE utf8mb4_unicode_ci NOT NULL,
  `attempts` tinyint UNSIGNED NOT NULL,
  `reserved_at` int UNSIGNED DEFAULT NULL,
  `available_at` int UNSIGNED NOT NULL,
  `created_at` int UNSIGNED NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `job_batches`
--

CREATE TABLE `job_batches` (
  `id` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `total_jobs` int NOT NULL,
  `pending_jobs` int NOT NULL,
  `failed_jobs` int NOT NULL,
  `failed_job_ids` longtext COLLATE utf8mb4_unicode_ci NOT NULL,
  `options` mediumtext COLLATE utf8mb4_unicode_ci,
  `cancelled_at` int DEFAULT NULL,
  `created_at` int NOT NULL,
  `finished_at` int DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `marks`
--

CREATE TABLE `marks` (
  `id` bigint UNSIGNED NOT NULL,
  `marks` double NOT NULL DEFAULT '0',
  `student_id` int UNSIGNED NOT NULL,
  `class_id` int UNSIGNED NOT NULL,
  `section_id` int UNSIGNED NOT NULL,
  `course_id` int UNSIGNED NOT NULL,
  `exam_id` int UNSIGNED NOT NULL,
  `session_id` int UNSIGNED NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `marks`
--

INSERT INTO `marks` (`id`, `marks`, `student_id`, `class_id`, `section_id`, `course_id`, `exam_id`, `session_id`, `created_at`, `updated_at`) VALUES
(1, 65, 28, 6, 1, 5, 2, 1, '2025-07-21 01:01:51', '2025-08-13 15:37:30'),
(2, 76, 29, 6, 1, 5, 2, 1, '2025-07-21 01:01:51', '2025-08-13 15:39:16'),
(3, 80, 33, 6, 1, 5, 2, 1, '2025-07-21 01:01:51', '2025-08-13 15:39:16'),
(4, 56, 36, 10, 1, 34, 6, 1, '2025-07-21 14:09:43', '2025-07-21 14:09:43'),
(5, 64, 36, 10, 1, 35, 7, 1, '2025-07-21 14:09:43', '2025-07-21 14:09:43'),
(6, 87, 36, 10, 1, 36, 8, 1, '2025-07-21 14:09:43', '2025-07-21 14:09:43'),
(7, 62, 37, 10, 1, 34, 6, 1, '2025-07-21 14:09:43', '2025-07-21 14:09:43'),
(8, 68, 37, 10, 1, 35, 7, 1, '2025-07-21 14:09:43', '2025-07-21 14:09:43'),
(9, 84, 37, 10, 1, 36, 8, 1, '2025-07-21 14:09:43', '2025-07-21 14:09:43'),
(10, 60, 38, 10, 1, 34, 6, 1, '2025-07-21 14:09:43', '2025-07-21 14:09:43'),
(11, 75, 38, 10, 1, 35, 7, 1, '2025-07-21 14:09:43', '2025-07-21 14:09:43'),
(12, 85, 38, 10, 1, 36, 8, 1, '2025-07-21 14:09:43', '2025-07-21 14:09:43'),
(13, 45, 39, 10, 1, 34, 6, 1, '2025-07-21 14:09:43', '2025-07-21 14:09:43'),
(14, 76, 39, 10, 1, 35, 7, 1, '2025-07-21 14:09:43', '2025-07-21 14:09:43'),
(15, 89, 39, 10, 1, 36, 8, 1, '2025-07-21 14:09:43', '2025-07-21 14:09:43'),
(16, 58, 40, 10, 1, 34, 6, 1, '2025-07-21 14:09:43', '2025-07-21 14:09:43'),
(17, 70, 40, 10, 1, 35, 7, 1, '2025-07-21 14:09:43', '2025-07-21 14:09:43'),
(18, 80, 40, 10, 1, 36, 8, 1, '2025-07-21 14:09:43', '2025-07-21 14:09:43'),
(19, 35, 55, 10, 1, 34, 6, 1, '2025-07-21 14:09:43', '2025-07-21 14:09:43'),
(20, 56, 55, 10, 1, 35, 7, 1, '2025-07-21 14:09:43', '2025-07-21 14:09:43'),
(21, 90, 55, 10, 1, 36, 8, 1, '2025-07-21 14:09:43', '2025-07-21 14:09:43'),
(22, 40, 28, 6, 1, 6, 3, 1, '2025-08-13 15:39:16', '2025-08-13 15:39:16'),
(23, 56, 29, 6, 1, 6, 3, 1, '2025-08-13 15:39:16', '2025-08-13 15:39:16'),
(24, 90, 33, 6, 1, 6, 3, 1, '2025-08-13 15:39:16', '2025-08-13 15:39:16');

-- --------------------------------------------------------

--
-- Table structure for table `menus`
--

CREATE TABLE `menus` (
  `id` bigint NOT NULL,
  `menu_name` varchar(255) COLLATE utf8mb4_croatian_ci NOT NULL,
  `parent_id` bigint DEFAULT NULL,
  `menu_order` int DEFAULT '0',
  `is_active` tinyint DEFAULT '1',
  `created_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  `route_url` varchar(150) COLLATE utf8mb4_croatian_ci DEFAULT NULL,
  `icon_class_name` varchar(150) COLLATE utf8mb4_croatian_ci DEFAULT NULL,
  `route_parameters` varchar(150) COLLATE utf8mb4_croatian_ci DEFAULT NULL,
  `menu_for` varchar(150) COLLATE utf8mb4_croatian_ci DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_croatian_ci;

--
-- Dumping data for table `menus`
--

INSERT INTO `menus` (`id`, `menu_name`, `parent_id`, `menu_order`, `is_active`, `created_at`, `updated_at`, `route_url`, `icon_class_name`, `route_parameters`, `menu_for`) VALUES
(1, 'Dashboard', NULL, 1, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'dashboard', 'bi-grid', NULL, NULL),
(2, 'Class', NULL, 2, 1, '2025-09-21 12:14:41', '2025-11-19 07:18:28', 'class.list', 'bi-diagram-3', NULL, NULL),
(3, 'Students', NULL, 3, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', '', 'bi-person-lines-fill', NULL, NULL),
(4, 'StudentList', NULL, 3, 1, '2025-09-21 12:14:41', '2025-11-19 15:07:17', 'student.list', 'bi-person-video2', NULL, NULL),
(5, 'AddStudent', NULL, 3, 1, '2025-09-21 12:14:41', '2025-11-19 15:07:24', 'student.create', 'bi-person-plus', NULL, NULL),
(6, 'Attendances', 3, 3, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'studentAttendance.index', 'bi-person-plus', NULL, NULL),
(7, 'Teachers', NULL, 4, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', NULL, 'bi-person-lines-fill', NULL, NULL),
(8, 'TeachersList', 7, 4, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'teacher.list', 'bi-person-video2', '{\"id\":\"@user_id\"}', NULL),
(9, 'AddTeacher', 7, 4, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'teacher.create', 'bi-person-plus', NULL, NULL),
(10, 'TeacherAssign', 7, 4, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'assigned.teachers.index', 'bi-person-plus', NULL, NULL),
(11, 'TeacherAttendance', 7, 4, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'staffAttendance.index', 'bi-person-plus', NULL, NULL),
(12, 'Daily5C', NULL, 5, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'daily-cpr.index', 'bi-eye', NULL, NULL),
(13, 'ReviewDaily5C', NULL, 6, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'daily-cpr.review', 'bi-eye', NULL, NULL),
(14, 'Monthly5C', NULL, 7, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'monthly-cpr.index', 'bi-eye', NULL, NULL),
(15, 'QuarterlyCpr', NULL, 8, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'quarly-cpr.index', 'bi-eye', NULL, NULL),
(16, 'Exams', NULL, 9, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', NULL, 'bi-file-text', NULL, NULL),
(17, 'ViewExam', 16, 9, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'exam.list', 'bi-file-text', NULL, NULL),
(18, 'CreateExam', 16, 9, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'exam.create', 'bi-file-plus', NULL, NULL),
(19, 'GiveMarks', 16, 9, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'course.mark.create', 'bi-file-plus', NULL, NULL),
(20, 'ViewMarks', 16, 9, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'marks.view', 'bi-file-ruled', NULL, NULL),
(21, 'Assets', NULL, 10, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'roomassets.list', 'bi-boxes', NULL, NULL),
(22, 'Notice', NULL, 11, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'notice.index', 'bi-megaphone', NULL, NULL),
(23, 'Event', NULL, 12, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'events.list', 'bi-calendar-event', NULL, NULL),
(24, 'Sylabus', NULL, 13, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'syllabus.create', 'bi-journal-text', NULL, NULL),
(25, 'ClassTimetable', NULL, 14, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'routine.list', 'bi-calendar4-range', '', 'For Admin'),
(26, 'Academic', NULL, 15, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'academic.setting', 'bi-tools', NULL, NULL),
(27, 'MasterSetup', NULL, 16, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', NULL, 'bi-gear-fill', NULL, NULL),
(28, 'City', 27, 16, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'cities.index', 'bi-building', NULL, NULL),
(29, 'Township', 27, 16, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'townships.index', 'bi-geo-alt-fill', NULL, NULL),
(30, 'SchoolAsset', 27, 16, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'schoolassets.index', 'bi-box-seam', NULL, NULL),
(31, 'PersonalType', 27, 16, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'personal-types.index', 'bi-eye', NULL, NULL),
(32, 'GradePromotion', NULL, 17, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'promotions.list', 'bi-sort-numeric-up-alt', NULL, NULL),
(33, 'SchoolFeesPayment', NULL, 18, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'schoolfeespayment.index', 'bi-currency-exchange', '{\"all\":\"all\"}', NULL),
(34, 'TeacherPayroll', NULL, 19, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'teacherfeespayment.list', 'bi-currency-exchange', '{\"all\":\"all\"}', NULL),
(35, 'MenuPermission', NULL, 20, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'menu-permissions.create', 'bi-eye', NULL, NULL),
(36, 'MyAttendance', NULL, 21, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'studentAttendance.showAttendanceById', 'bi-eye', '{\"id\":\"@user_id\"}', 'For Student'),
(37, 'MyAttendance', NULL, 22, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'staffAttendance.showStaffAttendanceById', 'bi-eye', '{\"id\":\"@user_id\"}', 'For Teacher'),
(38, 'MyProfile', NULL, 23, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'teacher.profile', 'bi-eye', '{\"id\":\"@user_id\"}', 'For Teacher'),
(39, 'MyProfile', NULL, 24, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'student.profile', 'bi-eye', '{\"id\":\"@user_id\"}', 'For Student'),
(40, 'ReportCard', NULL, 25, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'export-cpr.index', 'bi-eye', '{\"id\":\"@user_id\"}', 'For Student'),
(41, 'MySubjects', NULL, 26, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'course.teacher.list', 'bi-journal-medical', '{\"teacher_id\":\"@user_id\"}', 'For Teacher'),
(42, 'Subjects', NULL, 27, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'course.student.list', 'bi-journal-medical', '{\"student_id\":\"@user_id\"}', 'For Student'),
(43, 'ClassTimetable', NULL, 28, 1, '2025-09-21 12:14:41', '2025-09-21 12:14:41', 'routine', 'bi-calendar4-range', '{\"class_id\":\"@student_class_id\",\"section_id\":\"@student_section_id\"}', 'For Student'),
(44, 'SchoolInfo', NULL, 29, 1, '2025-09-21 12:14:41', '2025-11-25 10:21:31', 'school-infos.index', 'bi-calendar4-range', NULL, NULL),
(45, 'StudentDataMigration', NULL, 3, 1, '2025-12-24 06:21:20', '2025-12-24 06:39:40', 'student.studentDataMigration', 'bi-building', NULL, NULL),
(46, 'RegionStates', 27, 17, 1, '2025-12-29 14:00:04', '2026-01-12 10:29:36', 'regionstates.index', 'bi-building', NULL, NULL),
(47, 'Distincts', 27, 16, 1, '2025-12-29 14:01:13', '2025-12-29 14:01:13', 'distincts.index', 'bi-building', NULL, NULL);

-- --------------------------------------------------------

--
-- Table structure for table `menu_permissions`
--

CREATE TABLE `menu_permissions` (
  `id` bigint NOT NULL,
  `menu_id` bigint NOT NULL,
  `access_level` varchar(2) COLLATE utf8mb4_croatian_ci NOT NULL,
  `role_name` varchar(255) COLLATE utf8mb4_croatian_ci NOT NULL,
  `created_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_croatian_ci;

--
-- Dumping data for table `menu_permissions`
--

INSERT INTO `menu_permissions` (`id`, `menu_id`, `access_level`, `role_name`, `created_at`, `updated_at`) VALUES
(1, 1, 'RW', 'Admin', '2025-09-21 11:05:51', '2025-09-30 07:58:00'),
(2, 1, 'R', 'Student', '2025-09-21 11:05:51', '2025-09-30 07:58:00'),
(3, 1, 'D', 'Teacher', '2025-09-21 11:05:51', '2025-09-30 07:58:00'),
(4, 2, 'RW', 'Admin', '2025-09-21 11:05:51', '2025-09-30 07:58:00'),
(5, 2, 'D', 'Student', '2025-09-21 11:05:51', '2025-09-30 07:58:00'),
(6, 2, 'D', 'Teacher', '2025-09-21 11:05:51', '2025-09-30 07:58:00'),
(7, 3, 'RW', 'Admin', '2025-09-21 11:23:20', '2025-09-30 07:58:00'),
(8, 3, 'D', 'Student', '2025-09-21 11:23:20', '2025-09-30 07:58:00'),
(9, 3, 'RW', 'Teacher', '2025-09-21 11:23:20', '2025-09-30 07:58:00'),
(10, 4, 'RW', 'Admin', '2025-09-21 11:23:20', '2025-09-30 07:58:00'),
(11, 4, 'D', 'Student', '2025-09-21 11:23:20', '2025-09-30 07:58:00'),
(12, 4, 'RW', 'Teacher', '2025-09-21 11:23:20', '2025-09-30 07:58:00'),
(13, 5, 'RW', 'Admin', '2025-09-21 11:23:20', '2025-09-30 07:58:00'),
(14, 5, 'D', 'Student', '2025-09-21 11:23:20', '2025-09-30 07:58:00'),
(15, 5, 'D', 'Teacher', '2025-09-21 11:23:20', '2025-09-30 07:58:00'),
(16, 6, 'RW', 'Admin', '2025-09-22 11:43:30', '2025-09-30 07:58:00'),
(17, 6, 'D', 'Student', '2025-09-22 11:43:30', '2025-09-30 07:58:00'),
(18, 6, 'RW', 'Teacher', '2025-09-22 11:43:30', '2025-09-30 07:58:00'),
(19, 7, 'RW', 'Admin', '2025-09-22 11:43:30', '2025-09-30 07:58:00'),
(20, 8, 'RW', 'Admin', '2025-09-22 11:43:30', '2025-09-30 07:58:00'),
(21, 9, 'RW', 'Admin', '2025-09-22 11:43:30', '2025-09-30 07:58:00'),
(22, 10, 'RW', 'Admin', '2025-09-22 11:43:30', '2025-09-30 07:58:00'),
(23, 11, 'RW', 'Admin', '2025-09-22 11:43:31', '2025-09-30 07:58:00'),
(24, 12, 'RW', 'Admin', '2025-09-22 11:43:31', '2025-09-30 07:58:00'),
(25, 13, 'RW', 'Admin', '2025-09-22 11:43:31', '2025-09-30 07:58:00'),
(26, 14, 'RW', 'Admin', '2025-09-22 11:43:31', '2025-09-30 07:58:00'),
(27, 15, 'RW', 'Admin', '2025-09-22 11:43:31', '2025-09-30 07:58:00'),
(28, 16, 'RW', 'Admin', '2025-09-22 11:43:31', '2025-09-30 07:58:00'),
(29, 17, 'RW', 'Admin', '2025-09-22 11:43:31', '2025-09-30 07:58:00'),
(30, 18, 'RW', 'Admin', '2025-09-22 11:43:31', '2025-09-30 07:58:00'),
(31, 19, 'RW', 'Admin', '2025-09-22 11:43:31', '2025-09-30 07:58:00'),
(32, 20, 'RW', 'Admin', '2025-09-22 11:43:31', '2025-09-30 07:58:00'),
(33, 21, 'RW', 'Admin', '2025-09-22 11:43:31', '2025-09-30 07:58:00'),
(34, 22, 'RW', 'Admin', '2025-09-22 11:43:31', '2025-09-30 07:58:00'),
(35, 23, 'RW', 'Admin', '2025-09-22 11:43:31', '2025-09-30 07:58:00'),
(36, 24, 'RW', 'Admin', '2025-09-22 11:43:31', '2025-09-30 07:58:00'),
(37, 25, 'RW', 'Admin', '2025-09-22 11:43:31', '2025-09-30 07:58:00'),
(38, 26, 'RW', 'Admin', '2025-09-22 11:43:31', '2025-09-30 07:58:00'),
(39, 27, 'RW', 'Admin', '2025-09-22 11:43:31', '2025-09-30 07:58:00'),
(40, 28, 'RW', 'Admin', '2025-09-22 11:43:31', '2025-09-30 07:58:00'),
(41, 29, 'RW', 'Admin', '2025-09-22 11:43:31', '2025-09-30 07:58:00'),
(42, 30, 'RW', 'Admin', '2025-09-22 11:43:31', '2025-09-30 07:58:00'),
(43, 31, 'RW', 'Admin', '2025-09-22 11:43:31', '2025-09-30 07:58:00'),
(44, 32, 'RW', 'Admin', '2025-09-22 11:43:31', '2025-09-30 07:58:00'),
(45, 33, 'RW', 'Admin', '2025-09-22 11:43:31', '2025-09-30 07:58:00'),
(46, 34, 'RW', 'Admin', '2025-09-22 11:43:31', '2025-09-30 07:58:00'),
(47, 35, 'RW', 'Admin', '2025-09-22 11:43:31', '2025-09-30 07:58:00'),
(48, 7, 'D', 'Student', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(49, 7, 'D', 'Teacher', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(50, 8, 'D', 'Student', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(51, 9, 'D', 'Student', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(52, 10, 'D', 'Student', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(53, 11, 'D', 'Student', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(54, 11, 'RW', 'Teacher', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(55, 12, 'D', 'Student', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(56, 12, 'R', 'Teacher', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(57, 13, 'D', 'Student', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(58, 13, 'R', 'Teacher', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(59, 14, 'D', 'Student', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(60, 14, 'R', 'Teacher', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(61, 15, 'D', 'Student', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(62, 15, 'R', 'Teacher', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(63, 16, 'D', 'Student', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(64, 16, 'R', 'Teacher', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(65, 17, 'D', 'Student', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(66, 17, 'R', 'Teacher', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(67, 18, 'D', 'Student', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(68, 18, 'D', 'Teacher', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(69, 19, 'D', 'Student', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(70, 19, 'D', 'Teacher', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(71, 20, 'D', 'Student', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(72, 20, 'R', 'Teacher', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(73, 21, 'D', 'Student', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(74, 21, 'D', 'Teacher', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(75, 22, 'D', 'Student', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(76, 22, 'D', 'Teacher', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(77, 23, 'D', 'Student', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(78, 23, 'D', 'Teacher', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(79, 24, 'D', 'Student', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(80, 24, 'D', 'Teacher', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(81, 25, 'D', 'Student', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(82, 25, 'D', 'Teacher', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(83, 26, 'D', 'Student', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(84, 26, 'D', 'Teacher', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(85, 27, 'D', 'Student', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(86, 27, 'D', 'Teacher', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(87, 32, 'D', 'Student', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(88, 32, 'D', 'Teacher', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(89, 33, 'D', 'Student', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(90, 33, 'D', 'Teacher', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(91, 34, 'D', 'Student', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(92, 34, 'D', 'Teacher', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(93, 35, 'D', 'Student', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(94, 35, 'D', 'Teacher', '2025-09-22 11:58:56', '2025-09-30 07:58:00'),
(95, 8, 'D', 'Teacher', '2025-09-22 12:25:12', '2025-09-30 07:58:00'),
(96, 36, 'D', 'Admin', '2025-09-22 14:14:15', '2025-09-30 07:58:00'),
(97, 36, 'RW', 'Student', '2025-09-22 14:14:15', '2025-09-30 07:58:00'),
(98, 36, 'D', 'Teacher', '2025-09-22 14:14:15', '2025-09-30 07:58:00'),
(99, 37, 'D', 'Admin', '2025-09-22 14:14:15', '2025-09-30 07:58:00'),
(100, 37, 'D', 'Student', '2025-09-22 14:14:15', '2025-09-30 07:58:00'),
(101, 37, 'RW', 'Teacher', '2025-09-22 14:14:15', '2025-09-30 07:58:00'),
(102, 38, 'D', 'Admin', '2025-09-23 08:10:13', '2025-09-30 07:58:00'),
(103, 38, 'D', 'Student', '2025-09-23 08:10:13', '2025-09-30 07:58:00'),
(104, 38, 'RW', 'Teacher', '2025-09-23 08:10:13', '2025-09-30 07:58:00'),
(105, 39, 'D', 'Admin', '2025-09-23 09:07:17', '2025-09-30 07:58:00'),
(106, 39, 'RW', 'Student', '2025-09-23 09:07:17', '2025-09-30 07:58:00'),
(107, 39, 'D', 'Teacher', '2025-09-23 09:07:17', '2025-09-30 07:58:00'),
(108, 40, 'D', 'Admin', '2025-09-23 09:29:32', '2025-09-30 07:58:00'),
(109, 40, 'RW', 'Student', '2025-09-23 09:29:32', '2025-09-30 07:58:00'),
(110, 40, 'D', 'Teacher', '2025-09-23 09:29:32', '2025-09-30 07:58:00'),
(111, 41, 'D', 'Admin', '2025-09-23 09:29:32', '2025-09-30 07:58:00'),
(112, 41, 'D', 'Student', '2025-09-23 09:29:32', '2025-09-30 07:58:00'),
(113, 41, 'RW', 'Teacher', '2025-09-23 09:29:32', '2025-09-30 07:58:00'),
(114, 42, 'D', 'Admin', '2025-09-23 09:29:32', '2025-09-30 07:58:00'),
(115, 42, 'RW', 'Student', '2025-09-23 09:29:32', '2025-09-30 07:58:00'),
(116, 42, 'D', 'Teacher', '2025-09-23 09:29:32', '2025-09-30 07:58:00'),
(117, 43, 'D', 'Admin', '2025-09-23 11:23:32', '2025-09-30 07:58:00'),
(118, 43, 'RW', 'Student', '2025-09-23 11:23:32', '2025-09-30 07:58:00'),
(119, 43, 'D', 'Teacher', '2025-09-23 11:23:32', '2025-09-30 07:58:00'),
(120, 1, 'RW', 'Staff', '2025-09-28 20:16:29', '2025-11-19 08:30:56'),
(121, 2, 'D', 'Staff', '2025-09-28 20:16:29', '2025-11-19 08:30:56'),
(122, 3, 'D', 'Staff', '2025-09-28 20:16:29', '2025-11-19 08:38:15'),
(123, 4, 'RW', 'Staff', '2025-09-28 20:16:29', '2025-09-30 07:58:00'),
(124, 5, 'RW', 'Staff', '2025-09-28 20:16:29', '2025-09-30 07:58:00'),
(125, 6, 'RW', 'Staff', '2025-09-28 20:16:29', '2025-09-30 07:58:00'),
(126, 7, 'D', 'Staff', '2025-09-28 20:16:29', '2025-11-19 08:30:57'),
(127, 8, 'D', 'Staff', '2025-09-28 20:16:29', '2025-11-19 08:30:57'),
(128, 9, 'D', 'Staff', '2025-09-28 20:16:29', '2025-11-19 08:30:57'),
(129, 10, 'D', 'Staff', '2025-09-28 20:16:29', '2025-11-19 08:30:57'),
(130, 11, 'D', 'Staff', '2025-09-28 20:16:52', '2025-11-19 08:31:17'),
(131, 12, 'D', 'Staff', '2025-09-28 20:16:52', '2025-11-19 08:31:17'),
(132, 13, 'D', 'Staff', '2025-09-28 20:16:52', '2025-11-19 08:31:18'),
(133, 14, 'D', 'Staff', '2025-09-28 20:16:52', '2025-11-19 08:31:18'),
(134, 15, 'D', 'Staff', '2025-09-28 20:16:52', '2025-11-19 08:31:18'),
(135, 16, 'D', 'Staff', '2025-09-28 20:16:52', '2025-11-19 08:31:18'),
(136, 17, 'D', 'Staff', '2025-09-28 20:16:52', '2025-11-19 08:31:18'),
(137, 18, 'D', 'Staff', '2025-09-28 20:16:52', '2025-11-19 08:31:18'),
(138, 19, 'D', 'Staff', '2025-09-28 20:16:52', '2025-11-19 08:31:18'),
(139, 20, 'D', 'Staff', '2025-09-28 20:16:52', '2025-11-19 08:31:18'),
(140, 21, 'D', 'Staff', '2025-09-28 20:17:14', '2025-11-19 08:31:44'),
(141, 22, 'D', 'Staff', '2025-09-28 20:17:14', '2025-11-19 08:31:44'),
(142, 23, 'D', 'Staff', '2025-09-28 20:17:14', '2025-11-19 08:31:44'),
(143, 24, 'D', 'Staff', '2025-09-28 20:17:14', '2025-11-19 08:31:44'),
(144, 25, 'D', 'Staff', '2025-09-28 20:17:14', '2025-11-19 08:31:44'),
(145, 26, 'D', 'Staff', '2025-09-28 20:17:14', '2025-11-19 08:31:44'),
(146, 27, 'RW', 'Staff', '2025-09-28 20:17:14', '2026-01-11 23:19:04'),
(147, 28, 'RW', 'Staff', '2025-09-28 20:17:14', '2026-01-11 23:18:56'),
(148, 29, 'RW', 'Staff', '2025-09-28 20:17:14', '2026-01-11 23:18:56'),
(149, 30, 'D', 'Staff', '2025-09-28 20:17:15', '2025-11-19 08:31:44'),
(150, 31, 'D', 'Staff', '2025-09-28 20:17:35', '2025-11-19 08:32:36'),
(151, 32, 'D', 'Staff', '2025-09-28 20:17:35', '2025-11-19 08:32:36'),
(152, 33, 'D', 'Staff', '2025-09-28 20:17:35', '2025-11-19 08:32:36'),
(153, 34, 'D', 'Staff', '2025-09-28 20:17:35', '2025-11-19 08:32:36'),
(154, 35, 'D', 'Staff', '2025-09-28 20:17:35', '2025-09-30 07:58:00'),
(155, 36, 'D', 'Staff', '2025-09-28 20:17:35', '2025-09-30 07:58:00'),
(156, 37, 'D', 'Staff', '2025-09-28 20:17:35', '2025-11-19 08:32:36'),
(157, 38, 'D', 'Staff', '2025-09-28 20:17:35', '2025-11-19 08:32:36'),
(158, 39, 'D', 'Staff', '2025-09-28 20:17:35', '2025-09-30 07:58:00'),
(159, 40, 'D', 'Staff', '2025-09-28 20:17:35', '2025-11-19 08:32:37'),
(160, 41, 'D', 'Staff', '2025-09-28 20:17:51', '2025-09-30 07:58:00'),
(161, 42, 'D', 'Staff', '2025-09-28 20:17:51', '2025-11-19 08:32:56'),
(162, 43, 'D', 'Staff', '2025-09-28 20:17:51', '2025-11-19 08:32:56'),
(163, 44, 'RW', 'Admin', '2025-11-16 18:53:45', '2025-11-16 18:53:45'),
(164, 44, 'RW', 'Staff', '2025-11-19 08:32:56', '2025-11-19 08:32:56'),
(165, 45, 'RW', 'Admin', '2025-12-23 23:53:28', '2025-12-23 23:53:28'),
(166, 45, 'RW', 'Staff', '2025-12-23 23:53:28', '2025-12-23 23:53:28'),
(167, 46, 'RW', 'Admin', '2025-12-29 07:30:49', '2025-12-29 07:30:49'),
(168, 47, 'RW', 'Admin', '2025-12-29 07:31:27', '2025-12-29 07:31:27'),
(169, 46, 'RW', 'Staff', '2026-01-11 23:19:21', '2026-01-11 23:19:21'),
(170, 47, 'RW', 'Staff', '2026-01-11 23:19:21', '2026-01-11 23:19:21');

-- --------------------------------------------------------

--
-- Table structure for table `migrations`
--

CREATE TABLE `migrations` (
  `id` int UNSIGNED NOT NULL,
  `migration` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `batch` int NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `model_has_permissions`
--

CREATE TABLE `model_has_permissions` (
  `permission_id` bigint UNSIGNED NOT NULL,
  `model_type` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `model_id` bigint UNSIGNED NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `model_has_permissions`
--

INSERT INTO `model_has_permissions` (`permission_id`, `model_type`, `model_id`) VALUES
(1, 'App\\Models\\User', 1),
(2, 'App\\Models\\User', 1),
(3, 'App\\Models\\User', 1),
(5, 'App\\Models\\User', 1),
(6, 'App\\Models\\User', 1),
(7, 'App\\Models\\User', 1),
(8, 'App\\Models\\User', 1),
(9, 'App\\Models\\User', 1),
(10, 'App\\Models\\User', 1),
(11, 'App\\Models\\User', 1),
(12, 'App\\Models\\User', 1),
(13, 'App\\Models\\User', 1),
(14, 'App\\Models\\User', 1),
(15, 'App\\Models\\User', 1),
(16, 'App\\Models\\User', 1),
(17, 'App\\Models\\User', 1),
(18, 'App\\Models\\User', 1),
(19, 'App\\Models\\User', 1),
(20, 'App\\Models\\User', 1),
(21, 'App\\Models\\User', 1),
(22, 'App\\Models\\User', 1),
(23, 'App\\Models\\User', 1),
(25, 'App\\Models\\User', 1),
(26, 'App\\Models\\User', 1),
(27, 'App\\Models\\User', 1),
(28, 'App\\Models\\User', 1),
(30, 'App\\Models\\User', 1),
(31, 'App\\Models\\User', 1),
(32, 'App\\Models\\User', 1),
(33, 'App\\Models\\User', 1),
(34, 'App\\Models\\User', 1),
(35, 'App\\Models\\User', 1),
(36, 'App\\Models\\User', 1),
(37, 'App\\Models\\User', 1),
(38, 'App\\Models\\User', 1),
(39, 'App\\Models\\User', 1),
(40, 'App\\Models\\User', 1),
(43, 'App\\Models\\User', 1),
(45, 'App\\Models\\User', 1),
(46, 'App\\Models\\User', 1),
(47, 'App\\Models\\User', 1),
(49, 'App\\Models\\User', 1),
(50, 'App\\Models\\User', 1),
(51, 'App\\Models\\User', 1),
(52, 'App\\Models\\User', 1),
(53, 'App\\Models\\User', 1),
(54, 'App\\Models\\User', 1),
(55, 'App\\Models\\User', 1),
(56, 'App\\Models\\User', 1),
(57, 'App\\Models\\User', 1),
(58, 'App\\Models\\User', 1),
(59, 'App\\Models\\User', 1),
(60, 'App\\Models\\User', 1),
(61, 'App\\Models\\User', 1),
(62, 'App\\Models\\User', 1),
(2, 'App\\Models\\User', 2),
(7, 'App\\Models\\User', 2),
(11, 'App\\Models\\User', 2),
(15, 'App\\Models\\User', 2),
(19, 'App\\Models\\User', 2),
(23, 'App\\Models\\User', 2),
(39, 'App\\Models\\User', 2),
(41, 'App\\Models\\User', 2),
(43, 'App\\Models\\User', 2),
(45, 'App\\Models\\User', 2),
(2, 'App\\Models\\User', 3),
(7, 'App\\Models\\User', 3),
(11, 'App\\Models\\User', 3),
(15, 'App\\Models\\User', 3),
(19, 'App\\Models\\User', 3),
(23, 'App\\Models\\User', 3),
(39, 'App\\Models\\User', 3),
(41, 'App\\Models\\User', 3),
(43, 'App\\Models\\User', 3),
(45, 'App\\Models\\User', 3),
(2, 'App\\Models\\User', 4),
(7, 'App\\Models\\User', 4),
(11, 'App\\Models\\User', 4),
(15, 'App\\Models\\User', 4),
(19, 'App\\Models\\User', 4),
(22, 'App\\Models\\User', 4),
(23, 'App\\Models\\User', 4),
(25, 'App\\Models\\User', 4),
(26, 'App\\Models\\User', 4),
(27, 'App\\Models\\User', 4),
(28, 'App\\Models\\User', 4),
(38, 'App\\Models\\User', 4),
(39, 'App\\Models\\User', 4),
(42, 'App\\Models\\User', 4),
(43, 'App\\Models\\User', 4),
(44, 'App\\Models\\User', 4),
(2, 'App\\Models\\User', 5),
(7, 'App\\Models\\User', 5),
(11, 'App\\Models\\User', 5),
(15, 'App\\Models\\User', 5),
(19, 'App\\Models\\User', 5),
(23, 'App\\Models\\User', 5),
(39, 'App\\Models\\User', 5),
(41, 'App\\Models\\User', 5),
(43, 'App\\Models\\User', 5),
(45, 'App\\Models\\User', 5),
(2, 'App\\Models\\User', 6),
(7, 'App\\Models\\User', 6),
(11, 'App\\Models\\User', 6),
(15, 'App\\Models\\User', 6),
(19, 'App\\Models\\User', 6),
(23, 'App\\Models\\User', 6),
(39, 'App\\Models\\User', 6),
(41, 'App\\Models\\User', 6),
(43, 'App\\Models\\User', 6),
(45, 'App\\Models\\User', 6),
(2, 'App\\Models\\User', 7),
(7, 'App\\Models\\User', 7),
(11, 'App\\Models\\User', 7),
(15, 'App\\Models\\User', 7),
(19, 'App\\Models\\User', 7),
(22, 'App\\Models\\User', 7),
(23, 'App\\Models\\User', 7),
(25, 'App\\Models\\User', 7),
(26, 'App\\Models\\User', 7),
(27, 'App\\Models\\User', 7),
(28, 'App\\Models\\User', 7),
(38, 'App\\Models\\User', 7),
(39, 'App\\Models\\User', 7),
(42, 'App\\Models\\User', 7),
(43, 'App\\Models\\User', 7),
(44, 'App\\Models\\User', 7),
(2, 'App\\Models\\User', 8),
(7, 'App\\Models\\User', 8),
(11, 'App\\Models\\User', 8),
(15, 'App\\Models\\User', 8),
(19, 'App\\Models\\User', 8),
(23, 'App\\Models\\User', 8),
(39, 'App\\Models\\User', 8),
(41, 'App\\Models\\User', 8),
(43, 'App\\Models\\User', 8),
(45, 'App\\Models\\User', 8),
(2, 'App\\Models\\User', 9),
(7, 'App\\Models\\User', 9),
(11, 'App\\Models\\User', 9),
(15, 'App\\Models\\User', 9),
(19, 'App\\Models\\User', 9),
(23, 'App\\Models\\User', 9),
(39, 'App\\Models\\User', 9),
(41, 'App\\Models\\User', 9),
(43, 'App\\Models\\User', 9),
(45, 'App\\Models\\User', 9),
(2, 'App\\Models\\User', 10),
(7, 'App\\Models\\User', 10),
(11, 'App\\Models\\User', 10),
(15, 'App\\Models\\User', 10),
(19, 'App\\Models\\User', 10),
(23, 'App\\Models\\User', 10),
(39, 'App\\Models\\User', 10),
(41, 'App\\Models\\User', 10),
(43, 'App\\Models\\User', 10),
(45, 'App\\Models\\User', 10),
(2, 'App\\Models\\User', 11),
(7, 'App\\Models\\User', 11),
(11, 'App\\Models\\User', 11),
(15, 'App\\Models\\User', 11),
(19, 'App\\Models\\User', 11),
(23, 'App\\Models\\User', 11),
(39, 'App\\Models\\User', 11),
(41, 'App\\Models\\User', 11),
(43, 'App\\Models\\User', 11),
(45, 'App\\Models\\User', 11),
(2, 'App\\Models\\User', 12),
(7, 'App\\Models\\User', 12),
(11, 'App\\Models\\User', 12),
(15, 'App\\Models\\User', 12),
(19, 'App\\Models\\User', 12),
(23, 'App\\Models\\User', 12),
(39, 'App\\Models\\User', 12),
(41, 'App\\Models\\User', 12),
(43, 'App\\Models\\User', 12),
(45, 'App\\Models\\User', 12),
(2, 'App\\Models\\User', 13),
(7, 'App\\Models\\User', 13),
(11, 'App\\Models\\User', 13),
(15, 'App\\Models\\User', 13),
(19, 'App\\Models\\User', 13),
(23, 'App\\Models\\User', 13),
(39, 'App\\Models\\User', 13),
(41, 'App\\Models\\User', 13),
(43, 'App\\Models\\User', 13),
(45, 'App\\Models\\User', 13),
(2, 'App\\Models\\User', 14),
(7, 'App\\Models\\User', 14),
(11, 'App\\Models\\User', 14),
(15, 'App\\Models\\User', 14),
(19, 'App\\Models\\User', 14),
(23, 'App\\Models\\User', 14),
(39, 'App\\Models\\User', 14),
(41, 'App\\Models\\User', 14),
(43, 'App\\Models\\User', 14),
(45, 'App\\Models\\User', 14),
(2, 'App\\Models\\User', 15),
(7, 'App\\Models\\User', 15),
(11, 'App\\Models\\User', 15),
(15, 'App\\Models\\User', 15),
(19, 'App\\Models\\User', 15),
(23, 'App\\Models\\User', 15),
(39, 'App\\Models\\User', 15),
(41, 'App\\Models\\User', 15),
(43, 'App\\Models\\User', 15),
(45, 'App\\Models\\User', 15),
(2, 'App\\Models\\User', 16),
(7, 'App\\Models\\User', 16),
(11, 'App\\Models\\User', 16),
(15, 'App\\Models\\User', 16),
(19, 'App\\Models\\User', 16),
(23, 'App\\Models\\User', 16),
(39, 'App\\Models\\User', 16),
(41, 'App\\Models\\User', 16),
(43, 'App\\Models\\User', 16),
(45, 'App\\Models\\User', 16),
(2, 'App\\Models\\User', 17),
(7, 'App\\Models\\User', 17),
(11, 'App\\Models\\User', 17),
(15, 'App\\Models\\User', 17),
(19, 'App\\Models\\User', 17),
(23, 'App\\Models\\User', 17),
(39, 'App\\Models\\User', 17),
(41, 'App\\Models\\User', 17),
(43, 'App\\Models\\User', 17),
(45, 'App\\Models\\User', 17),
(2, 'App\\Models\\User', 18),
(7, 'App\\Models\\User', 18),
(11, 'App\\Models\\User', 18),
(15, 'App\\Models\\User', 18),
(19, 'App\\Models\\User', 18),
(23, 'App\\Models\\User', 18),
(39, 'App\\Models\\User', 18),
(41, 'App\\Models\\User', 18),
(43, 'App\\Models\\User', 18),
(45, 'App\\Models\\User', 18),
(2, 'App\\Models\\User', 19),
(7, 'App\\Models\\User', 19),
(11, 'App\\Models\\User', 19),
(15, 'App\\Models\\User', 19),
(19, 'App\\Models\\User', 19),
(23, 'App\\Models\\User', 19),
(39, 'App\\Models\\User', 19),
(41, 'App\\Models\\User', 19),
(43, 'App\\Models\\User', 19),
(45, 'App\\Models\\User', 19),
(2, 'App\\Models\\User', 20),
(7, 'App\\Models\\User', 20),
(11, 'App\\Models\\User', 20),
(15, 'App\\Models\\User', 20),
(19, 'App\\Models\\User', 20),
(23, 'App\\Models\\User', 20),
(39, 'App\\Models\\User', 20),
(41, 'App\\Models\\User', 20),
(43, 'App\\Models\\User', 20),
(45, 'App\\Models\\User', 20),
(2, 'App\\Models\\User', 21),
(7, 'App\\Models\\User', 21),
(11, 'App\\Models\\User', 21),
(15, 'App\\Models\\User', 21),
(19, 'App\\Models\\User', 21),
(23, 'App\\Models\\User', 21),
(39, 'App\\Models\\User', 21),
(41, 'App\\Models\\User', 21),
(43, 'App\\Models\\User', 21),
(45, 'App\\Models\\User', 21),
(2, 'App\\Models\\User', 22),
(7, 'App\\Models\\User', 22),
(11, 'App\\Models\\User', 22),
(15, 'App\\Models\\User', 22),
(19, 'App\\Models\\User', 22),
(23, 'App\\Models\\User', 22),
(39, 'App\\Models\\User', 22),
(41, 'App\\Models\\User', 22),
(43, 'App\\Models\\User', 22),
(45, 'App\\Models\\User', 22),
(2, 'App\\Models\\User', 23),
(7, 'App\\Models\\User', 23),
(11, 'App\\Models\\User', 23),
(15, 'App\\Models\\User', 23),
(19, 'App\\Models\\User', 23),
(23, 'App\\Models\\User', 23),
(39, 'App\\Models\\User', 23),
(41, 'App\\Models\\User', 23),
(43, 'App\\Models\\User', 23),
(45, 'App\\Models\\User', 23),
(2, 'App\\Models\\User', 24),
(7, 'App\\Models\\User', 24),
(11, 'App\\Models\\User', 24),
(15, 'App\\Models\\User', 24),
(19, 'App\\Models\\User', 24),
(23, 'App\\Models\\User', 24),
(39, 'App\\Models\\User', 24),
(41, 'App\\Models\\User', 24),
(43, 'App\\Models\\User', 24),
(45, 'App\\Models\\User', 24),
(2, 'App\\Models\\User', 25),
(7, 'App\\Models\\User', 25),
(11, 'App\\Models\\User', 25),
(15, 'App\\Models\\User', 25),
(19, 'App\\Models\\User', 25),
(23, 'App\\Models\\User', 25),
(39, 'App\\Models\\User', 25),
(41, 'App\\Models\\User', 25),
(43, 'App\\Models\\User', 25),
(45, 'App\\Models\\User', 25),
(2, 'App\\Models\\User', 26),
(7, 'App\\Models\\User', 26),
(11, 'App\\Models\\User', 26),
(15, 'App\\Models\\User', 26),
(19, 'App\\Models\\User', 26),
(23, 'App\\Models\\User', 26),
(39, 'App\\Models\\User', 26),
(41, 'App\\Models\\User', 26),
(43, 'App\\Models\\User', 26),
(45, 'App\\Models\\User', 26),
(2, 'App\\Models\\User', 27),
(7, 'App\\Models\\User', 27),
(11, 'App\\Models\\User', 27),
(15, 'App\\Models\\User', 27),
(19, 'App\\Models\\User', 27),
(23, 'App\\Models\\User', 27),
(39, 'App\\Models\\User', 27),
(41, 'App\\Models\\User', 27),
(43, 'App\\Models\\User', 27),
(45, 'App\\Models\\User', 27),
(2, 'App\\Models\\User', 28),
(7, 'App\\Models\\User', 28),
(11, 'App\\Models\\User', 28),
(15, 'App\\Models\\User', 28),
(19, 'App\\Models\\User', 28),
(23, 'App\\Models\\User', 28),
(39, 'App\\Models\\User', 28),
(41, 'App\\Models\\User', 28),
(43, 'App\\Models\\User', 28),
(45, 'App\\Models\\User', 28),
(2, 'App\\Models\\User', 29),
(7, 'App\\Models\\User', 29),
(11, 'App\\Models\\User', 29),
(15, 'App\\Models\\User', 29),
(19, 'App\\Models\\User', 29),
(23, 'App\\Models\\User', 29),
(39, 'App\\Models\\User', 29),
(41, 'App\\Models\\User', 29),
(43, 'App\\Models\\User', 29),
(45, 'App\\Models\\User', 29),
(2, 'App\\Models\\User', 30),
(7, 'App\\Models\\User', 30),
(11, 'App\\Models\\User', 30),
(15, 'App\\Models\\User', 30),
(19, 'App\\Models\\User', 30),
(22, 'App\\Models\\User', 30),
(23, 'App\\Models\\User', 30),
(25, 'App\\Models\\User', 30),
(26, 'App\\Models\\User', 30),
(27, 'App\\Models\\User', 30),
(28, 'App\\Models\\User', 30),
(38, 'App\\Models\\User', 30),
(39, 'App\\Models\\User', 30),
(42, 'App\\Models\\User', 30),
(43, 'App\\Models\\User', 30),
(44, 'App\\Models\\User', 30),
(2, 'App\\Models\\User', 31),
(7, 'App\\Models\\User', 31),
(11, 'App\\Models\\User', 31),
(15, 'App\\Models\\User', 31),
(19, 'App\\Models\\User', 31),
(22, 'App\\Models\\User', 31),
(23, 'App\\Models\\User', 31),
(25, 'App\\Models\\User', 31),
(26, 'App\\Models\\User', 31),
(27, 'App\\Models\\User', 31),
(28, 'App\\Models\\User', 31),
(38, 'App\\Models\\User', 31),
(39, 'App\\Models\\User', 31),
(42, 'App\\Models\\User', 31),
(43, 'App\\Models\\User', 31),
(44, 'App\\Models\\User', 31),
(2, 'App\\Models\\User', 32),
(7, 'App\\Models\\User', 32),
(11, 'App\\Models\\User', 32),
(15, 'App\\Models\\User', 32),
(19, 'App\\Models\\User', 32),
(23, 'App\\Models\\User', 32),
(39, 'App\\Models\\User', 32),
(41, 'App\\Models\\User', 32),
(43, 'App\\Models\\User', 32),
(45, 'App\\Models\\User', 32),
(2, 'App\\Models\\User', 33),
(7, 'App\\Models\\User', 33),
(11, 'App\\Models\\User', 33),
(15, 'App\\Models\\User', 33),
(19, 'App\\Models\\User', 33),
(23, 'App\\Models\\User', 33),
(39, 'App\\Models\\User', 33),
(41, 'App\\Models\\User', 33),
(43, 'App\\Models\\User', 33),
(45, 'App\\Models\\User', 33),
(2, 'App\\Models\\User', 34),
(7, 'App\\Models\\User', 34),
(11, 'App\\Models\\User', 34),
(15, 'App\\Models\\User', 34),
(19, 'App\\Models\\User', 34),
(23, 'App\\Models\\User', 34),
(39, 'App\\Models\\User', 34),
(41, 'App\\Models\\User', 34),
(43, 'App\\Models\\User', 34),
(45, 'App\\Models\\User', 34),
(2, 'App\\Models\\User', 35),
(7, 'App\\Models\\User', 35),
(11, 'App\\Models\\User', 35),
(15, 'App\\Models\\User', 35),
(19, 'App\\Models\\User', 35),
(23, 'App\\Models\\User', 35),
(39, 'App\\Models\\User', 35),
(41, 'App\\Models\\User', 35),
(43, 'App\\Models\\User', 35),
(45, 'App\\Models\\User', 35),
(2, 'App\\Models\\User', 36),
(7, 'App\\Models\\User', 36),
(11, 'App\\Models\\User', 36),
(15, 'App\\Models\\User', 36),
(19, 'App\\Models\\User', 36),
(23, 'App\\Models\\User', 36),
(39, 'App\\Models\\User', 36),
(41, 'App\\Models\\User', 36),
(43, 'App\\Models\\User', 36),
(45, 'App\\Models\\User', 36),
(2, 'App\\Models\\User', 37),
(7, 'App\\Models\\User', 37),
(11, 'App\\Models\\User', 37),
(15, 'App\\Models\\User', 37),
(19, 'App\\Models\\User', 37),
(23, 'App\\Models\\User', 37),
(39, 'App\\Models\\User', 37),
(41, 'App\\Models\\User', 37),
(43, 'App\\Models\\User', 37),
(45, 'App\\Models\\User', 37),
(2, 'App\\Models\\User', 38),
(7, 'App\\Models\\User', 38),
(11, 'App\\Models\\User', 38),
(15, 'App\\Models\\User', 38),
(19, 'App\\Models\\User', 38),
(23, 'App\\Models\\User', 38),
(39, 'App\\Models\\User', 38),
(41, 'App\\Models\\User', 38),
(43, 'App\\Models\\User', 38),
(45, 'App\\Models\\User', 38),
(2, 'App\\Models\\User', 39),
(7, 'App\\Models\\User', 39),
(11, 'App\\Models\\User', 39),
(15, 'App\\Models\\User', 39),
(19, 'App\\Models\\User', 39),
(23, 'App\\Models\\User', 39),
(39, 'App\\Models\\User', 39),
(41, 'App\\Models\\User', 39),
(43, 'App\\Models\\User', 39),
(45, 'App\\Models\\User', 39),
(2, 'App\\Models\\User', 40),
(7, 'App\\Models\\User', 40),
(11, 'App\\Models\\User', 40),
(15, 'App\\Models\\User', 40),
(19, 'App\\Models\\User', 40),
(23, 'App\\Models\\User', 40),
(39, 'App\\Models\\User', 40),
(41, 'App\\Models\\User', 40),
(43, 'App\\Models\\User', 40),
(45, 'App\\Models\\User', 40),
(2, 'App\\Models\\User', 41),
(7, 'App\\Models\\User', 41),
(11, 'App\\Models\\User', 41),
(15, 'App\\Models\\User', 41),
(19, 'App\\Models\\User', 41),
(23, 'App\\Models\\User', 41),
(39, 'App\\Models\\User', 41),
(41, 'App\\Models\\User', 41),
(43, 'App\\Models\\User', 41),
(45, 'App\\Models\\User', 41),
(2, 'App\\Models\\User', 42),
(7, 'App\\Models\\User', 42),
(11, 'App\\Models\\User', 42),
(15, 'App\\Models\\User', 42),
(19, 'App\\Models\\User', 42),
(23, 'App\\Models\\User', 42),
(39, 'App\\Models\\User', 42),
(41, 'App\\Models\\User', 42),
(43, 'App\\Models\\User', 42),
(45, 'App\\Models\\User', 42),
(2, 'App\\Models\\User', 43),
(7, 'App\\Models\\User', 43),
(11, 'App\\Models\\User', 43),
(15, 'App\\Models\\User', 43),
(19, 'App\\Models\\User', 43),
(23, 'App\\Models\\User', 43),
(39, 'App\\Models\\User', 43),
(41, 'App\\Models\\User', 43),
(43, 'App\\Models\\User', 43),
(45, 'App\\Models\\User', 43),
(2, 'App\\Models\\User', 44),
(7, 'App\\Models\\User', 44),
(11, 'App\\Models\\User', 44),
(15, 'App\\Models\\User', 44),
(19, 'App\\Models\\User', 44),
(23, 'App\\Models\\User', 44),
(39, 'App\\Models\\User', 44),
(41, 'App\\Models\\User', 44),
(43, 'App\\Models\\User', 44),
(45, 'App\\Models\\User', 44),
(2, 'App\\Models\\User', 45),
(7, 'App\\Models\\User', 45),
(11, 'App\\Models\\User', 45),
(15, 'App\\Models\\User', 45),
(19, 'App\\Models\\User', 45),
(23, 'App\\Models\\User', 45),
(39, 'App\\Models\\User', 45),
(41, 'App\\Models\\User', 45),
(43, 'App\\Models\\User', 45),
(45, 'App\\Models\\User', 45),
(2, 'App\\Models\\User', 46),
(7, 'App\\Models\\User', 46),
(11, 'App\\Models\\User', 46),
(15, 'App\\Models\\User', 46),
(19, 'App\\Models\\User', 46),
(23, 'App\\Models\\User', 46),
(39, 'App\\Models\\User', 46),
(41, 'App\\Models\\User', 46),
(43, 'App\\Models\\User', 46),
(45, 'App\\Models\\User', 46),
(2, 'App\\Models\\User', 47),
(7, 'App\\Models\\User', 47),
(11, 'App\\Models\\User', 47),
(15, 'App\\Models\\User', 47),
(19, 'App\\Models\\User', 47),
(23, 'App\\Models\\User', 47),
(39, 'App\\Models\\User', 47),
(41, 'App\\Models\\User', 47),
(43, 'App\\Models\\User', 47),
(45, 'App\\Models\\User', 47),
(2, 'App\\Models\\User', 48),
(7, 'App\\Models\\User', 48),
(11, 'App\\Models\\User', 48),
(15, 'App\\Models\\User', 48),
(19, 'App\\Models\\User', 48),
(23, 'App\\Models\\User', 48),
(39, 'App\\Models\\User', 48),
(41, 'App\\Models\\User', 48),
(43, 'App\\Models\\User', 48),
(45, 'App\\Models\\User', 48),
(2, 'App\\Models\\User', 49),
(7, 'App\\Models\\User', 49),
(11, 'App\\Models\\User', 49),
(15, 'App\\Models\\User', 49),
(19, 'App\\Models\\User', 49),
(23, 'App\\Models\\User', 49),
(39, 'App\\Models\\User', 49),
(41, 'App\\Models\\User', 49),
(43, 'App\\Models\\User', 49),
(45, 'App\\Models\\User', 49),
(2, 'App\\Models\\User', 50),
(7, 'App\\Models\\User', 50),
(11, 'App\\Models\\User', 50),
(15, 'App\\Models\\User', 50),
(19, 'App\\Models\\User', 50),
(23, 'App\\Models\\User', 50),
(39, 'App\\Models\\User', 50),
(41, 'App\\Models\\User', 50),
(43, 'App\\Models\\User', 50),
(45, 'App\\Models\\User', 50),
(2, 'App\\Models\\User', 51),
(7, 'App\\Models\\User', 51),
(11, 'App\\Models\\User', 51),
(15, 'App\\Models\\User', 51),
(19, 'App\\Models\\User', 51),
(23, 'App\\Models\\User', 51),
(39, 'App\\Models\\User', 51),
(41, 'App\\Models\\User', 51),
(43, 'App\\Models\\User', 51),
(45, 'App\\Models\\User', 51),
(2, 'App\\Models\\User', 52),
(7, 'App\\Models\\User', 52),
(11, 'App\\Models\\User', 52),
(15, 'App\\Models\\User', 52),
(19, 'App\\Models\\User', 52),
(23, 'App\\Models\\User', 52),
(39, 'App\\Models\\User', 52),
(41, 'App\\Models\\User', 52),
(43, 'App\\Models\\User', 52),
(45, 'App\\Models\\User', 52),
(2, 'App\\Models\\User', 53),
(7, 'App\\Models\\User', 53),
(11, 'App\\Models\\User', 53),
(15, 'App\\Models\\User', 53),
(19, 'App\\Models\\User', 53),
(23, 'App\\Models\\User', 53),
(39, 'App\\Models\\User', 53),
(41, 'App\\Models\\User', 53),
(43, 'App\\Models\\User', 53),
(45, 'App\\Models\\User', 53),
(2, 'App\\Models\\User', 54),
(7, 'App\\Models\\User', 54),
(11, 'App\\Models\\User', 54),
(15, 'App\\Models\\User', 54),
(19, 'App\\Models\\User', 54),
(23, 'App\\Models\\User', 54),
(39, 'App\\Models\\User', 54),
(41, 'App\\Models\\User', 54),
(43, 'App\\Models\\User', 54),
(45, 'App\\Models\\User', 54),
(2, 'App\\Models\\User', 55),
(7, 'App\\Models\\User', 55),
(11, 'App\\Models\\User', 55),
(15, 'App\\Models\\User', 55),
(19, 'App\\Models\\User', 55),
(23, 'App\\Models\\User', 55),
(39, 'App\\Models\\User', 55),
(41, 'App\\Models\\User', 55),
(43, 'App\\Models\\User', 55),
(45, 'App\\Models\\User', 55),
(2, 'App\\Models\\User', 56),
(7, 'App\\Models\\User', 56),
(11, 'App\\Models\\User', 56),
(15, 'App\\Models\\User', 56),
(19, 'App\\Models\\User', 56),
(22, 'App\\Models\\User', 56),
(23, 'App\\Models\\User', 56),
(25, 'App\\Models\\User', 56),
(26, 'App\\Models\\User', 56),
(27, 'App\\Models\\User', 56),
(28, 'App\\Models\\User', 56),
(38, 'App\\Models\\User', 56),
(39, 'App\\Models\\User', 56),
(42, 'App\\Models\\User', 56),
(43, 'App\\Models\\User', 56),
(44, 'App\\Models\\User', 56),
(2, 'App\\Models\\User', 57),
(7, 'App\\Models\\User', 57),
(11, 'App\\Models\\User', 57),
(15, 'App\\Models\\User', 57),
(19, 'App\\Models\\User', 57),
(22, 'App\\Models\\User', 57),
(23, 'App\\Models\\User', 57),
(25, 'App\\Models\\User', 57),
(26, 'App\\Models\\User', 57),
(27, 'App\\Models\\User', 57),
(28, 'App\\Models\\User', 57),
(38, 'App\\Models\\User', 57),
(39, 'App\\Models\\User', 57),
(42, 'App\\Models\\User', 57),
(43, 'App\\Models\\User', 57),
(44, 'App\\Models\\User', 57),
(2, 'App\\Models\\User', 58),
(7, 'App\\Models\\User', 58),
(11, 'App\\Models\\User', 58),
(15, 'App\\Models\\User', 58),
(19, 'App\\Models\\User', 58),
(22, 'App\\Models\\User', 58),
(23, 'App\\Models\\User', 58),
(25, 'App\\Models\\User', 58),
(26, 'App\\Models\\User', 58),
(27, 'App\\Models\\User', 58),
(28, 'App\\Models\\User', 58),
(38, 'App\\Models\\User', 58),
(39, 'App\\Models\\User', 58),
(42, 'App\\Models\\User', 58),
(43, 'App\\Models\\User', 58),
(44, 'App\\Models\\User', 58),
(2, 'App\\Models\\User', 59),
(7, 'App\\Models\\User', 59),
(11, 'App\\Models\\User', 59),
(15, 'App\\Models\\User', 59),
(19, 'App\\Models\\User', 59),
(23, 'App\\Models\\User', 59),
(39, 'App\\Models\\User', 59),
(41, 'App\\Models\\User', 59),
(43, 'App\\Models\\User', 59),
(45, 'App\\Models\\User', 59),
(2, 'App\\Models\\User', 60),
(7, 'App\\Models\\User', 60),
(11, 'App\\Models\\User', 60),
(15, 'App\\Models\\User', 60),
(19, 'App\\Models\\User', 60),
(22, 'App\\Models\\User', 60),
(23, 'App\\Models\\User', 60),
(25, 'App\\Models\\User', 60),
(26, 'App\\Models\\User', 60),
(27, 'App\\Models\\User', 60),
(28, 'App\\Models\\User', 60),
(38, 'App\\Models\\User', 60),
(39, 'App\\Models\\User', 60),
(42, 'App\\Models\\User', 60),
(43, 'App\\Models\\User', 60),
(44, 'App\\Models\\User', 60),
(2, 'App\\Models\\User', 61),
(7, 'App\\Models\\User', 61),
(11, 'App\\Models\\User', 61),
(15, 'App\\Models\\User', 61),
(19, 'App\\Models\\User', 61),
(22, 'App\\Models\\User', 61),
(23, 'App\\Models\\User', 61),
(25, 'App\\Models\\User', 61),
(26, 'App\\Models\\User', 61),
(27, 'App\\Models\\User', 61),
(28, 'App\\Models\\User', 61),
(38, 'App\\Models\\User', 61),
(39, 'App\\Models\\User', 61),
(42, 'App\\Models\\User', 61),
(43, 'App\\Models\\User', 61),
(44, 'App\\Models\\User', 61),
(2, 'App\\Models\\User', 62),
(7, 'App\\Models\\User', 62),
(11, 'App\\Models\\User', 62),
(15, 'App\\Models\\User', 62),
(19, 'App\\Models\\User', 62),
(22, 'App\\Models\\User', 62),
(23, 'App\\Models\\User', 62),
(25, 'App\\Models\\User', 62),
(26, 'App\\Models\\User', 62),
(27, 'App\\Models\\User', 62),
(28, 'App\\Models\\User', 62),
(38, 'App\\Models\\User', 62),
(39, 'App\\Models\\User', 62),
(42, 'App\\Models\\User', 62),
(43, 'App\\Models\\User', 62),
(44, 'App\\Models\\User', 62),
(2, 'App\\Models\\User', 63),
(7, 'App\\Models\\User', 63),
(11, 'App\\Models\\User', 63),
(15, 'App\\Models\\User', 63),
(19, 'App\\Models\\User', 63),
(22, 'App\\Models\\User', 63),
(23, 'App\\Models\\User', 63),
(25, 'App\\Models\\User', 63),
(26, 'App\\Models\\User', 63),
(27, 'App\\Models\\User', 63),
(28, 'App\\Models\\User', 63),
(38, 'App\\Models\\User', 63),
(39, 'App\\Models\\User', 63),
(42, 'App\\Models\\User', 63),
(43, 'App\\Models\\User', 63),
(44, 'App\\Models\\User', 63),
(2, 'App\\Models\\User', 64),
(7, 'App\\Models\\User', 64),
(11, 'App\\Models\\User', 64),
(15, 'App\\Models\\User', 64),
(19, 'App\\Models\\User', 64),
(22, 'App\\Models\\User', 64),
(23, 'App\\Models\\User', 64),
(25, 'App\\Models\\User', 64),
(26, 'App\\Models\\User', 64),
(27, 'App\\Models\\User', 64),
(28, 'App\\Models\\User', 64),
(38, 'App\\Models\\User', 64),
(39, 'App\\Models\\User', 64),
(42, 'App\\Models\\User', 64),
(43, 'App\\Models\\User', 64),
(44, 'App\\Models\\User', 64),
(2, 'App\\Models\\User', 65),
(7, 'App\\Models\\User', 65),
(11, 'App\\Models\\User', 65),
(15, 'App\\Models\\User', 65),
(19, 'App\\Models\\User', 65),
(23, 'App\\Models\\User', 65),
(39, 'App\\Models\\User', 65),
(41, 'App\\Models\\User', 65),
(43, 'App\\Models\\User', 65),
(45, 'App\\Models\\User', 65),
(2, 'App\\Models\\User', 66),
(7, 'App\\Models\\User', 66),
(11, 'App\\Models\\User', 66),
(15, 'App\\Models\\User', 66),
(19, 'App\\Models\\User', 66),
(23, 'App\\Models\\User', 66),
(39, 'App\\Models\\User', 66),
(41, 'App\\Models\\User', 66),
(43, 'App\\Models\\User', 66),
(45, 'App\\Models\\User', 66),
(2, 'App\\Models\\User', 67),
(7, 'App\\Models\\User', 67),
(11, 'App\\Models\\User', 67),
(15, 'App\\Models\\User', 67),
(19, 'App\\Models\\User', 67),
(22, 'App\\Models\\User', 67),
(23, 'App\\Models\\User', 67),
(25, 'App\\Models\\User', 67),
(26, 'App\\Models\\User', 67),
(27, 'App\\Models\\User', 67),
(28, 'App\\Models\\User', 67),
(38, 'App\\Models\\User', 67),
(39, 'App\\Models\\User', 67),
(42, 'App\\Models\\User', 67),
(43, 'App\\Models\\User', 67),
(44, 'App\\Models\\User', 67),
(2, 'App\\Models\\User', 68),
(7, 'App\\Models\\User', 68),
(11, 'App\\Models\\User', 68),
(15, 'App\\Models\\User', 68),
(19, 'App\\Models\\User', 68),
(23, 'App\\Models\\User', 68),
(39, 'App\\Models\\User', 68),
(41, 'App\\Models\\User', 68),
(43, 'App\\Models\\User', 68),
(45, 'App\\Models\\User', 68),
(2, 'App\\Models\\User', 69),
(7, 'App\\Models\\User', 69),
(11, 'App\\Models\\User', 69),
(15, 'App\\Models\\User', 69),
(19, 'App\\Models\\User', 69),
(23, 'App\\Models\\User', 69),
(39, 'App\\Models\\User', 69),
(41, 'App\\Models\\User', 69),
(43, 'App\\Models\\User', 69),
(45, 'App\\Models\\User', 69),
(2, 'App\\Models\\User', 70),
(7, 'App\\Models\\User', 70),
(11, 'App\\Models\\User', 70),
(15, 'App\\Models\\User', 70),
(19, 'App\\Models\\User', 70),
(23, 'App\\Models\\User', 70),
(39, 'App\\Models\\User', 70),
(41, 'App\\Models\\User', 70),
(43, 'App\\Models\\User', 70),
(45, 'App\\Models\\User', 70),
(2, 'App\\Models\\User', 71),
(7, 'App\\Models\\User', 71),
(11, 'App\\Models\\User', 71),
(15, 'App\\Models\\User', 71),
(19, 'App\\Models\\User', 71),
(23, 'App\\Models\\User', 71),
(39, 'App\\Models\\User', 71),
(41, 'App\\Models\\User', 71),
(43, 'App\\Models\\User', 71),
(45, 'App\\Models\\User', 71),
(2, 'App\\Models\\User', 72),
(7, 'App\\Models\\User', 72),
(11, 'App\\Models\\User', 72),
(15, 'App\\Models\\User', 72),
(19, 'App\\Models\\User', 72),
(23, 'App\\Models\\User', 72),
(39, 'App\\Models\\User', 72),
(41, 'App\\Models\\User', 72),
(43, 'App\\Models\\User', 72),
(45, 'App\\Models\\User', 72),
(2, 'App\\Models\\User', 73),
(7, 'App\\Models\\User', 73),
(11, 'App\\Models\\User', 73),
(15, 'App\\Models\\User', 73),
(19, 'App\\Models\\User', 73),
(23, 'App\\Models\\User', 73),
(39, 'App\\Models\\User', 73),
(41, 'App\\Models\\User', 73),
(43, 'App\\Models\\User', 73),
(45, 'App\\Models\\User', 73),
(2, 'App\\Models\\User', 74),
(7, 'App\\Models\\User', 74),
(11, 'App\\Models\\User', 74),
(15, 'App\\Models\\User', 74),
(19, 'App\\Models\\User', 74),
(23, 'App\\Models\\User', 74),
(39, 'App\\Models\\User', 74),
(41, 'App\\Models\\User', 74),
(43, 'App\\Models\\User', 74),
(45, 'App\\Models\\User', 74),
(2, 'App\\Models\\User', 75),
(7, 'App\\Models\\User', 75),
(11, 'App\\Models\\User', 75),
(15, 'App\\Models\\User', 75),
(19, 'App\\Models\\User', 75),
(23, 'App\\Models\\User', 75),
(39, 'App\\Models\\User', 75),
(41, 'App\\Models\\User', 75),
(43, 'App\\Models\\User', 75),
(45, 'App\\Models\\User', 75),
(2, 'App\\Models\\User', 76),
(7, 'App\\Models\\User', 76),
(11, 'App\\Models\\User', 76),
(15, 'App\\Models\\User', 76),
(19, 'App\\Models\\User', 76),
(23, 'App\\Models\\User', 76),
(39, 'App\\Models\\User', 76),
(41, 'App\\Models\\User', 76),
(43, 'App\\Models\\User', 76),
(45, 'App\\Models\\User', 76),
(2, 'App\\Models\\User', 77),
(7, 'App\\Models\\User', 77),
(11, 'App\\Models\\User', 77),
(15, 'App\\Models\\User', 77),
(19, 'App\\Models\\User', 77),
(23, 'App\\Models\\User', 77),
(39, 'App\\Models\\User', 77),
(41, 'App\\Models\\User', 77),
(43, 'App\\Models\\User', 77),
(45, 'App\\Models\\User', 77),
(2, 'App\\Models\\User', 78),
(7, 'App\\Models\\User', 78),
(11, 'App\\Models\\User', 78),
(15, 'App\\Models\\User', 78),
(19, 'App\\Models\\User', 78),
(23, 'App\\Models\\User', 78),
(39, 'App\\Models\\User', 78),
(41, 'App\\Models\\User', 78),
(43, 'App\\Models\\User', 78),
(45, 'App\\Models\\User', 78),
(2, 'App\\Models\\User', 79),
(7, 'App\\Models\\User', 79),
(11, 'App\\Models\\User', 79),
(15, 'App\\Models\\User', 79),
(19, 'App\\Models\\User', 79),
(23, 'App\\Models\\User', 79),
(39, 'App\\Models\\User', 79),
(41, 'App\\Models\\User', 79),
(43, 'App\\Models\\User', 79),
(45, 'App\\Models\\User', 79),
(2, 'App\\Models\\User', 80),
(7, 'App\\Models\\User', 80),
(11, 'App\\Models\\User', 80),
(15, 'App\\Models\\User', 80),
(19, 'App\\Models\\User', 80),
(23, 'App\\Models\\User', 80),
(39, 'App\\Models\\User', 80),
(41, 'App\\Models\\User', 80),
(43, 'App\\Models\\User', 80),
(45, 'App\\Models\\User', 80),
(2, 'App\\Models\\User', 81),
(7, 'App\\Models\\User', 81),
(11, 'App\\Models\\User', 81),
(15, 'App\\Models\\User', 81),
(19, 'App\\Models\\User', 81),
(23, 'App\\Models\\User', 81),
(39, 'App\\Models\\User', 81),
(41, 'App\\Models\\User', 81),
(43, 'App\\Models\\User', 81),
(45, 'App\\Models\\User', 81),
(2, 'App\\Models\\User', 82),
(7, 'App\\Models\\User', 82),
(11, 'App\\Models\\User', 82),
(15, 'App\\Models\\User', 82),
(19, 'App\\Models\\User', 82),
(23, 'App\\Models\\User', 82),
(39, 'App\\Models\\User', 82),
(41, 'App\\Models\\User', 82),
(43, 'App\\Models\\User', 82),
(45, 'App\\Models\\User', 82),
(2, 'App\\Models\\User', 83),
(7, 'App\\Models\\User', 83),
(11, 'App\\Models\\User', 83),
(15, 'App\\Models\\User', 83),
(19, 'App\\Models\\User', 83),
(23, 'App\\Models\\User', 83),
(39, 'App\\Models\\User', 83),
(41, 'App\\Models\\User', 83),
(43, 'App\\Models\\User', 83),
(45, 'App\\Models\\User', 83),
(2, 'App\\Models\\User', 84),
(7, 'App\\Models\\User', 84),
(11, 'App\\Models\\User', 84),
(15, 'App\\Models\\User', 84),
(19, 'App\\Models\\User', 84),
(23, 'App\\Models\\User', 84),
(39, 'App\\Models\\User', 84),
(41, 'App\\Models\\User', 84),
(43, 'App\\Models\\User', 84),
(45, 'App\\Models\\User', 84),
(2, 'App\\Models\\User', 85),
(7, 'App\\Models\\User', 85),
(11, 'App\\Models\\User', 85),
(15, 'App\\Models\\User', 85),
(19, 'App\\Models\\User', 85),
(23, 'App\\Models\\User', 85),
(39, 'App\\Models\\User', 85),
(41, 'App\\Models\\User', 85),
(43, 'App\\Models\\User', 85),
(45, 'App\\Models\\User', 85),
(2, 'App\\Models\\User', 86),
(7, 'App\\Models\\User', 86),
(11, 'App\\Models\\User', 86),
(15, 'App\\Models\\User', 86),
(19, 'App\\Models\\User', 86),
(23, 'App\\Models\\User', 86),
(39, 'App\\Models\\User', 86),
(41, 'App\\Models\\User', 86),
(43, 'App\\Models\\User', 86),
(45, 'App\\Models\\User', 86),
(2, 'App\\Models\\User', 87),
(7, 'App\\Models\\User', 87),
(11, 'App\\Models\\User', 87),
(15, 'App\\Models\\User', 87),
(19, 'App\\Models\\User', 87),
(23, 'App\\Models\\User', 87),
(39, 'App\\Models\\User', 87),
(41, 'App\\Models\\User', 87),
(43, 'App\\Models\\User', 87),
(45, 'App\\Models\\User', 87),
(2, 'App\\Models\\User', 88),
(7, 'App\\Models\\User', 88),
(11, 'App\\Models\\User', 88),
(15, 'App\\Models\\User', 88),
(19, 'App\\Models\\User', 88),
(23, 'App\\Models\\User', 88),
(39, 'App\\Models\\User', 88),
(41, 'App\\Models\\User', 88),
(43, 'App\\Models\\User', 88),
(45, 'App\\Models\\User', 88),
(2, 'App\\Models\\User', 89),
(7, 'App\\Models\\User', 89),
(11, 'App\\Models\\User', 89),
(15, 'App\\Models\\User', 89),
(19, 'App\\Models\\User', 89),
(23, 'App\\Models\\User', 89),
(39, 'App\\Models\\User', 89),
(41, 'App\\Models\\User', 89),
(43, 'App\\Models\\User', 89),
(45, 'App\\Models\\User', 89),
(2, 'App\\Models\\User', 90),
(7, 'App\\Models\\User', 90),
(11, 'App\\Models\\User', 90),
(15, 'App\\Models\\User', 90),
(19, 'App\\Models\\User', 90),
(23, 'App\\Models\\User', 90),
(39, 'App\\Models\\User', 90),
(41, 'App\\Models\\User', 90),
(43, 'App\\Models\\User', 90),
(45, 'App\\Models\\User', 90),
(2, 'App\\Models\\User', 91),
(7, 'App\\Models\\User', 91),
(11, 'App\\Models\\User', 91),
(15, 'App\\Models\\User', 91),
(19, 'App\\Models\\User', 91),
(23, 'App\\Models\\User', 91),
(39, 'App\\Models\\User', 91),
(41, 'App\\Models\\User', 91),
(43, 'App\\Models\\User', 91),
(45, 'App\\Models\\User', 91),
(2, 'App\\Models\\User', 92),
(7, 'App\\Models\\User', 92),
(11, 'App\\Models\\User', 92),
(15, 'App\\Models\\User', 92),
(19, 'App\\Models\\User', 92),
(23, 'App\\Models\\User', 92),
(39, 'App\\Models\\User', 92),
(41, 'App\\Models\\User', 92),
(43, 'App\\Models\\User', 92),
(45, 'App\\Models\\User', 92),
(2, 'App\\Models\\User', 93),
(7, 'App\\Models\\User', 93),
(11, 'App\\Models\\User', 93),
(15, 'App\\Models\\User', 93),
(19, 'App\\Models\\User', 93),
(23, 'App\\Models\\User', 93),
(39, 'App\\Models\\User', 93),
(41, 'App\\Models\\User', 93),
(43, 'App\\Models\\User', 93),
(45, 'App\\Models\\User', 93),
(2, 'App\\Models\\User', 94),
(7, 'App\\Models\\User', 94),
(11, 'App\\Models\\User', 94),
(15, 'App\\Models\\User', 94),
(19, 'App\\Models\\User', 94),
(23, 'App\\Models\\User', 94),
(39, 'App\\Models\\User', 94),
(41, 'App\\Models\\User', 94),
(43, 'App\\Models\\User', 94),
(45, 'App\\Models\\User', 94),
(2, 'App\\Models\\User', 95),
(7, 'App\\Models\\User', 95),
(11, 'App\\Models\\User', 95),
(15, 'App\\Models\\User', 95),
(19, 'App\\Models\\User', 95),
(23, 'App\\Models\\User', 95),
(39, 'App\\Models\\User', 95),
(41, 'App\\Models\\User', 95),
(43, 'App\\Models\\User', 95),
(45, 'App\\Models\\User', 95),
(2, 'App\\Models\\User', 96),
(7, 'App\\Models\\User', 96),
(11, 'App\\Models\\User', 96),
(15, 'App\\Models\\User', 96),
(19, 'App\\Models\\User', 96),
(23, 'App\\Models\\User', 96),
(39, 'App\\Models\\User', 96),
(41, 'App\\Models\\User', 96),
(43, 'App\\Models\\User', 96),
(45, 'App\\Models\\User', 96),
(2, 'App\\Models\\User', 97),
(7, 'App\\Models\\User', 97),
(11, 'App\\Models\\User', 97),
(15, 'App\\Models\\User', 97),
(19, 'App\\Models\\User', 97),
(23, 'App\\Models\\User', 97),
(39, 'App\\Models\\User', 97),
(41, 'App\\Models\\User', 97),
(43, 'App\\Models\\User', 97),
(45, 'App\\Models\\User', 97),
(2, 'App\\Models\\User', 98),
(7, 'App\\Models\\User', 98),
(11, 'App\\Models\\User', 98),
(15, 'App\\Models\\User', 98),
(19, 'App\\Models\\User', 98),
(23, 'App\\Models\\User', 98),
(39, 'App\\Models\\User', 98),
(41, 'App\\Models\\User', 98),
(43, 'App\\Models\\User', 98),
(45, 'App\\Models\\User', 98),
(2, 'App\\Models\\User', 99),
(7, 'App\\Models\\User', 99),
(11, 'App\\Models\\User', 99),
(15, 'App\\Models\\User', 99),
(19, 'App\\Models\\User', 99),
(23, 'App\\Models\\User', 99),
(39, 'App\\Models\\User', 99),
(41, 'App\\Models\\User', 99),
(43, 'App\\Models\\User', 99),
(45, 'App\\Models\\User', 99),
(2, 'App\\Models\\User', 100),
(7, 'App\\Models\\User', 100),
(11, 'App\\Models\\User', 100),
(15, 'App\\Models\\User', 100),
(19, 'App\\Models\\User', 100),
(23, 'App\\Models\\User', 100),
(39, 'App\\Models\\User', 100),
(41, 'App\\Models\\User', 100),
(43, 'App\\Models\\User', 100),
(45, 'App\\Models\\User', 100),
(2, 'App\\Models\\User', 101),
(7, 'App\\Models\\User', 101),
(11, 'App\\Models\\User', 101),
(15, 'App\\Models\\User', 101),
(19, 'App\\Models\\User', 101),
(23, 'App\\Models\\User', 101),
(39, 'App\\Models\\User', 101),
(41, 'App\\Models\\User', 101),
(43, 'App\\Models\\User', 101),
(45, 'App\\Models\\User', 101),
(2, 'App\\Models\\User', 102),
(7, 'App\\Models\\User', 102),
(11, 'App\\Models\\User', 102),
(15, 'App\\Models\\User', 102),
(19, 'App\\Models\\User', 102),
(23, 'App\\Models\\User', 102),
(39, 'App\\Models\\User', 102),
(41, 'App\\Models\\User', 102),
(43, 'App\\Models\\User', 102),
(45, 'App\\Models\\User', 102),
(2, 'App\\Models\\User', 103),
(7, 'App\\Models\\User', 103),
(11, 'App\\Models\\User', 103),
(15, 'App\\Models\\User', 103),
(19, 'App\\Models\\User', 103),
(23, 'App\\Models\\User', 103),
(39, 'App\\Models\\User', 103),
(41, 'App\\Models\\User', 103),
(43, 'App\\Models\\User', 103),
(45, 'App\\Models\\User', 103),
(2, 'App\\Models\\User', 104),
(7, 'App\\Models\\User', 104),
(11, 'App\\Models\\User', 104),
(15, 'App\\Models\\User', 104),
(19, 'App\\Models\\User', 104),
(23, 'App\\Models\\User', 104),
(39, 'App\\Models\\User', 104),
(41, 'App\\Models\\User', 104),
(43, 'App\\Models\\User', 104),
(45, 'App\\Models\\User', 104),
(2, 'App\\Models\\User', 105),
(7, 'App\\Models\\User', 105),
(11, 'App\\Models\\User', 105),
(15, 'App\\Models\\User', 105),
(19, 'App\\Models\\User', 105),
(23, 'App\\Models\\User', 105),
(39, 'App\\Models\\User', 105),
(41, 'App\\Models\\User', 105),
(43, 'App\\Models\\User', 105),
(45, 'App\\Models\\User', 105),
(2, 'App\\Models\\User', 106),
(7, 'App\\Models\\User', 106),
(11, 'App\\Models\\User', 106),
(15, 'App\\Models\\User', 106),
(19, 'App\\Models\\User', 106),
(23, 'App\\Models\\User', 106),
(39, 'App\\Models\\User', 106),
(41, 'App\\Models\\User', 106),
(43, 'App\\Models\\User', 106),
(45, 'App\\Models\\User', 106),
(2, 'App\\Models\\User', 107),
(7, 'App\\Models\\User', 107),
(11, 'App\\Models\\User', 107),
(15, 'App\\Models\\User', 107),
(19, 'App\\Models\\User', 107),
(23, 'App\\Models\\User', 107),
(39, 'App\\Models\\User', 107),
(41, 'App\\Models\\User', 107),
(43, 'App\\Models\\User', 107),
(45, 'App\\Models\\User', 107),
(2, 'App\\Models\\User', 108),
(7, 'App\\Models\\User', 108),
(11, 'App\\Models\\User', 108),
(15, 'App\\Models\\User', 108),
(19, 'App\\Models\\User', 108),
(23, 'App\\Models\\User', 108),
(39, 'App\\Models\\User', 108),
(41, 'App\\Models\\User', 108),
(43, 'App\\Models\\User', 108),
(45, 'App\\Models\\User', 108),
(2, 'App\\Models\\User', 109),
(7, 'App\\Models\\User', 109),
(11, 'App\\Models\\User', 109),
(15, 'App\\Models\\User', 109),
(19, 'App\\Models\\User', 109),
(23, 'App\\Models\\User', 109),
(39, 'App\\Models\\User', 109),
(41, 'App\\Models\\User', 109),
(43, 'App\\Models\\User', 109),
(45, 'App\\Models\\User', 109),
(2, 'App\\Models\\User', 110),
(7, 'App\\Models\\User', 110),
(11, 'App\\Models\\User', 110),
(15, 'App\\Models\\User', 110),
(19, 'App\\Models\\User', 110),
(23, 'App\\Models\\User', 110),
(39, 'App\\Models\\User', 110),
(41, 'App\\Models\\User', 110),
(43, 'App\\Models\\User', 110),
(45, 'App\\Models\\User', 110),
(2, 'App\\Models\\User', 111),
(7, 'App\\Models\\User', 111),
(11, 'App\\Models\\User', 111),
(15, 'App\\Models\\User', 111),
(19, 'App\\Models\\User', 111),
(23, 'App\\Models\\User', 111),
(39, 'App\\Models\\User', 111),
(41, 'App\\Models\\User', 111),
(43, 'App\\Models\\User', 111),
(45, 'App\\Models\\User', 111),
(2, 'App\\Models\\User', 112),
(7, 'App\\Models\\User', 112),
(11, 'App\\Models\\User', 112),
(15, 'App\\Models\\User', 112),
(19, 'App\\Models\\User', 112),
(23, 'App\\Models\\User', 112),
(39, 'App\\Models\\User', 112),
(41, 'App\\Models\\User', 112),
(43, 'App\\Models\\User', 112),
(45, 'App\\Models\\User', 112),
(2, 'App\\Models\\User', 113),
(7, 'App\\Models\\User', 113),
(11, 'App\\Models\\User', 113),
(15, 'App\\Models\\User', 113),
(19, 'App\\Models\\User', 113),
(23, 'App\\Models\\User', 113),
(39, 'App\\Models\\User', 113),
(41, 'App\\Models\\User', 113),
(43, 'App\\Models\\User', 113),
(45, 'App\\Models\\User', 113),
(2, 'App\\Models\\User', 114),
(7, 'App\\Models\\User', 114),
(11, 'App\\Models\\User', 114),
(15, 'App\\Models\\User', 114),
(19, 'App\\Models\\User', 114),
(23, 'App\\Models\\User', 114),
(39, 'App\\Models\\User', 114),
(41, 'App\\Models\\User', 114),
(43, 'App\\Models\\User', 114),
(45, 'App\\Models\\User', 114),
(2, 'App\\Models\\User', 115),
(7, 'App\\Models\\User', 115),
(11, 'App\\Models\\User', 115),
(15, 'App\\Models\\User', 115),
(19, 'App\\Models\\User', 115),
(23, 'App\\Models\\User', 115),
(39, 'App\\Models\\User', 115),
(41, 'App\\Models\\User', 115),
(43, 'App\\Models\\User', 115),
(45, 'App\\Models\\User', 115),
(2, 'App\\Models\\User', 116),
(7, 'App\\Models\\User', 116),
(11, 'App\\Models\\User', 116),
(15, 'App\\Models\\User', 116),
(19, 'App\\Models\\User', 116),
(23, 'App\\Models\\User', 116),
(39, 'App\\Models\\User', 116),
(41, 'App\\Models\\User', 116),
(43, 'App\\Models\\User', 116),
(45, 'App\\Models\\User', 116),
(2, 'App\\Models\\User', 117),
(7, 'App\\Models\\User', 117),
(11, 'App\\Models\\User', 117),
(15, 'App\\Models\\User', 117),
(19, 'App\\Models\\User', 117),
(23, 'App\\Models\\User', 117),
(39, 'App\\Models\\User', 117),
(41, 'App\\Models\\User', 117),
(43, 'App\\Models\\User', 117),
(45, 'App\\Models\\User', 117),
(2, 'App\\Models\\User', 118),
(7, 'App\\Models\\User', 118),
(11, 'App\\Models\\User', 118),
(15, 'App\\Models\\User', 118),
(19, 'App\\Models\\User', 118),
(23, 'App\\Models\\User', 118),
(39, 'App\\Models\\User', 118),
(41, 'App\\Models\\User', 118),
(43, 'App\\Models\\User', 118),
(45, 'App\\Models\\User', 118),
(2, 'App\\Models\\User', 119),
(7, 'App\\Models\\User', 119),
(11, 'App\\Models\\User', 119),
(15, 'App\\Models\\User', 119),
(19, 'App\\Models\\User', 119),
(23, 'App\\Models\\User', 119),
(39, 'App\\Models\\User', 119),
(41, 'App\\Models\\User', 119),
(43, 'App\\Models\\User', 119),
(45, 'App\\Models\\User', 119),
(2, 'App\\Models\\User', 120),
(7, 'App\\Models\\User', 120),
(11, 'App\\Models\\User', 120),
(15, 'App\\Models\\User', 120),
(19, 'App\\Models\\User', 120),
(23, 'App\\Models\\User', 120),
(39, 'App\\Models\\User', 120),
(41, 'App\\Models\\User', 120),
(43, 'App\\Models\\User', 120),
(45, 'App\\Models\\User', 120),
(2, 'App\\Models\\User', 121),
(7, 'App\\Models\\User', 121),
(11, 'App\\Models\\User', 121),
(15, 'App\\Models\\User', 121),
(19, 'App\\Models\\User', 121),
(23, 'App\\Models\\User', 121),
(39, 'App\\Models\\User', 121),
(41, 'App\\Models\\User', 121),
(43, 'App\\Models\\User', 121),
(45, 'App\\Models\\User', 121),
(2, 'App\\Models\\User', 122),
(7, 'App\\Models\\User', 122),
(11, 'App\\Models\\User', 122),
(15, 'App\\Models\\User', 122),
(19, 'App\\Models\\User', 122),
(23, 'App\\Models\\User', 122),
(39, 'App\\Models\\User', 122),
(41, 'App\\Models\\User', 122),
(43, 'App\\Models\\User', 122),
(45, 'App\\Models\\User', 122),
(2, 'App\\Models\\User', 123),
(7, 'App\\Models\\User', 123),
(11, 'App\\Models\\User', 123),
(15, 'App\\Models\\User', 123),
(19, 'App\\Models\\User', 123),
(23, 'App\\Models\\User', 123),
(39, 'App\\Models\\User', 123),
(41, 'App\\Models\\User', 123),
(43, 'App\\Models\\User', 123),
(45, 'App\\Models\\User', 123),
(2, 'App\\Models\\User', 124),
(7, 'App\\Models\\User', 124),
(11, 'App\\Models\\User', 124),
(15, 'App\\Models\\User', 124),
(19, 'App\\Models\\User', 124),
(23, 'App\\Models\\User', 124),
(39, 'App\\Models\\User', 124),
(41, 'App\\Models\\User', 124),
(43, 'App\\Models\\User', 124),
(45, 'App\\Models\\User', 124),
(2, 'App\\Models\\User', 125),
(7, 'App\\Models\\User', 125),
(11, 'App\\Models\\User', 125),
(15, 'App\\Models\\User', 125),
(19, 'App\\Models\\User', 125),
(22, 'App\\Models\\User', 125),
(23, 'App\\Models\\User', 125),
(25, 'App\\Models\\User', 125),
(26, 'App\\Models\\User', 125),
(27, 'App\\Models\\User', 125),
(28, 'App\\Models\\User', 125),
(38, 'App\\Models\\User', 125),
(39, 'App\\Models\\User', 125),
(42, 'App\\Models\\User', 125),
(43, 'App\\Models\\User', 125),
(44, 'App\\Models\\User', 125),
(2, 'App\\Models\\User', 126),
(7, 'App\\Models\\User', 126),
(11, 'App\\Models\\User', 126),
(15, 'App\\Models\\User', 126),
(19, 'App\\Models\\User', 126),
(22, 'App\\Models\\User', 126),
(23, 'App\\Models\\User', 126),
(25, 'App\\Models\\User', 126),
(26, 'App\\Models\\User', 126),
(27, 'App\\Models\\User', 126),
(28, 'App\\Models\\User', 126),
(38, 'App\\Models\\User', 126),
(39, 'App\\Models\\User', 126),
(42, 'App\\Models\\User', 126),
(43, 'App\\Models\\User', 126),
(44, 'App\\Models\\User', 126),
(2, 'App\\Models\\User', 127),
(7, 'App\\Models\\User', 127),
(11, 'App\\Models\\User', 127),
(15, 'App\\Models\\User', 127),
(19, 'App\\Models\\User', 127),
(22, 'App\\Models\\User', 127),
(23, 'App\\Models\\User', 127),
(25, 'App\\Models\\User', 127),
(26, 'App\\Models\\User', 127),
(27, 'App\\Models\\User', 127),
(28, 'App\\Models\\User', 127),
(38, 'App\\Models\\User', 127),
(39, 'App\\Models\\User', 127),
(42, 'App\\Models\\User', 127),
(43, 'App\\Models\\User', 127),
(44, 'App\\Models\\User', 127),
(2, 'App\\Models\\User', 128),
(7, 'App\\Models\\User', 128),
(11, 'App\\Models\\User', 128),
(15, 'App\\Models\\User', 128),
(19, 'App\\Models\\User', 128),
(22, 'App\\Models\\User', 128),
(23, 'App\\Models\\User', 128),
(25, 'App\\Models\\User', 128),
(26, 'App\\Models\\User', 128),
(27, 'App\\Models\\User', 128),
(28, 'App\\Models\\User', 128),
(38, 'App\\Models\\User', 128),
(39, 'App\\Models\\User', 128),
(42, 'App\\Models\\User', 128),
(43, 'App\\Models\\User', 128),
(44, 'App\\Models\\User', 128),
(2, 'App\\Models\\User', 129),
(7, 'App\\Models\\User', 129),
(11, 'App\\Models\\User', 129),
(15, 'App\\Models\\User', 129),
(19, 'App\\Models\\User', 129),
(22, 'App\\Models\\User', 129),
(23, 'App\\Models\\User', 129),
(25, 'App\\Models\\User', 129),
(26, 'App\\Models\\User', 129),
(27, 'App\\Models\\User', 129),
(28, 'App\\Models\\User', 129),
(38, 'App\\Models\\User', 129),
(39, 'App\\Models\\User', 129),
(42, 'App\\Models\\User', 129),
(43, 'App\\Models\\User', 129),
(44, 'App\\Models\\User', 129),
(2, 'App\\Models\\User', 130),
(7, 'App\\Models\\User', 130),
(11, 'App\\Models\\User', 130),
(15, 'App\\Models\\User', 130),
(19, 'App\\Models\\User', 130),
(22, 'App\\Models\\User', 130),
(23, 'App\\Models\\User', 130),
(25, 'App\\Models\\User', 130),
(26, 'App\\Models\\User', 130),
(27, 'App\\Models\\User', 130),
(28, 'App\\Models\\User', 130),
(38, 'App\\Models\\User', 130),
(39, 'App\\Models\\User', 130),
(42, 'App\\Models\\User', 130),
(43, 'App\\Models\\User', 130),
(44, 'App\\Models\\User', 130),
(2, 'App\\Models\\User', 131),
(7, 'App\\Models\\User', 131),
(11, 'App\\Models\\User', 131),
(15, 'App\\Models\\User', 131),
(19, 'App\\Models\\User', 131),
(22, 'App\\Models\\User', 131),
(23, 'App\\Models\\User', 131),
(25, 'App\\Models\\User', 131),
(26, 'App\\Models\\User', 131),
(27, 'App\\Models\\User', 131),
(28, 'App\\Models\\User', 131),
(38, 'App\\Models\\User', 131),
(39, 'App\\Models\\User', 131),
(42, 'App\\Models\\User', 131),
(43, 'App\\Models\\User', 131),
(44, 'App\\Models\\User', 131),
(2, 'App\\Models\\User', 132),
(7, 'App\\Models\\User', 132),
(11, 'App\\Models\\User', 132),
(15, 'App\\Models\\User', 132),
(19, 'App\\Models\\User', 132),
(22, 'App\\Models\\User', 132),
(23, 'App\\Models\\User', 132),
(25, 'App\\Models\\User', 132),
(26, 'App\\Models\\User', 132),
(27, 'App\\Models\\User', 132),
(28, 'App\\Models\\User', 132),
(38, 'App\\Models\\User', 132),
(39, 'App\\Models\\User', 132),
(42, 'App\\Models\\User', 132),
(43, 'App\\Models\\User', 132),
(44, 'App\\Models\\User', 132),
(2, 'App\\Models\\User', 133),
(7, 'App\\Models\\User', 133),
(11, 'App\\Models\\User', 133),
(15, 'App\\Models\\User', 133),
(19, 'App\\Models\\User', 133),
(22, 'App\\Models\\User', 133),
(23, 'App\\Models\\User', 133),
(25, 'App\\Models\\User', 133),
(26, 'App\\Models\\User', 133),
(27, 'App\\Models\\User', 133),
(28, 'App\\Models\\User', 133),
(38, 'App\\Models\\User', 133),
(39, 'App\\Models\\User', 133),
(42, 'App\\Models\\User', 133),
(43, 'App\\Models\\User', 133),
(44, 'App\\Models\\User', 133),
(2, 'App\\Models\\User', 134),
(7, 'App\\Models\\User', 134),
(11, 'App\\Models\\User', 134),
(15, 'App\\Models\\User', 134),
(19, 'App\\Models\\User', 134),
(22, 'App\\Models\\User', 134),
(23, 'App\\Models\\User', 134),
(25, 'App\\Models\\User', 134),
(26, 'App\\Models\\User', 134),
(27, 'App\\Models\\User', 134),
(28, 'App\\Models\\User', 134),
(38, 'App\\Models\\User', 134),
(39, 'App\\Models\\User', 134),
(42, 'App\\Models\\User', 134),
(43, 'App\\Models\\User', 134),
(44, 'App\\Models\\User', 134),
(2, 'App\\Models\\User', 135),
(7, 'App\\Models\\User', 135),
(11, 'App\\Models\\User', 135),
(15, 'App\\Models\\User', 135),
(19, 'App\\Models\\User', 135),
(22, 'App\\Models\\User', 135),
(23, 'App\\Models\\User', 135),
(25, 'App\\Models\\User', 135),
(26, 'App\\Models\\User', 135),
(27, 'App\\Models\\User', 135),
(28, 'App\\Models\\User', 135),
(38, 'App\\Models\\User', 135),
(39, 'App\\Models\\User', 135),
(42, 'App\\Models\\User', 135),
(43, 'App\\Models\\User', 135),
(44, 'App\\Models\\User', 135),
(2, 'App\\Models\\User', 136),
(7, 'App\\Models\\User', 136),
(11, 'App\\Models\\User', 136),
(15, 'App\\Models\\User', 136),
(19, 'App\\Models\\User', 136),
(22, 'App\\Models\\User', 136),
(23, 'App\\Models\\User', 136),
(25, 'App\\Models\\User', 136),
(26, 'App\\Models\\User', 136),
(27, 'App\\Models\\User', 136),
(28, 'App\\Models\\User', 136),
(38, 'App\\Models\\User', 136),
(39, 'App\\Models\\User', 136),
(42, 'App\\Models\\User', 136),
(43, 'App\\Models\\User', 136),
(44, 'App\\Models\\User', 136),
(2, 'App\\Models\\User', 137),
(7, 'App\\Models\\User', 137),
(11, 'App\\Models\\User', 137),
(15, 'App\\Models\\User', 137),
(19, 'App\\Models\\User', 137),
(22, 'App\\Models\\User', 137),
(23, 'App\\Models\\User', 137),
(25, 'App\\Models\\User', 137),
(26, 'App\\Models\\User', 137),
(27, 'App\\Models\\User', 137),
(28, 'App\\Models\\User', 137),
(38, 'App\\Models\\User', 137),
(39, 'App\\Models\\User', 137),
(42, 'App\\Models\\User', 137),
(43, 'App\\Models\\User', 137),
(44, 'App\\Models\\User', 137),
(2, 'App\\Models\\User', 138),
(7, 'App\\Models\\User', 138),
(11, 'App\\Models\\User', 138),
(15, 'App\\Models\\User', 138),
(19, 'App\\Models\\User', 138),
(22, 'App\\Models\\User', 138),
(23, 'App\\Models\\User', 138),
(25, 'App\\Models\\User', 138),
(26, 'App\\Models\\User', 138),
(27, 'App\\Models\\User', 138),
(28, 'App\\Models\\User', 138),
(38, 'App\\Models\\User', 138),
(39, 'App\\Models\\User', 138),
(42, 'App\\Models\\User', 138),
(43, 'App\\Models\\User', 138),
(44, 'App\\Models\\User', 138),
(2, 'App\\Models\\User', 139),
(7, 'App\\Models\\User', 139),
(11, 'App\\Models\\User', 139),
(15, 'App\\Models\\User', 139),
(19, 'App\\Models\\User', 139),
(22, 'App\\Models\\User', 139),
(23, 'App\\Models\\User', 139),
(25, 'App\\Models\\User', 139),
(26, 'App\\Models\\User', 139),
(27, 'App\\Models\\User', 139),
(28, 'App\\Models\\User', 139),
(38, 'App\\Models\\User', 139),
(39, 'App\\Models\\User', 139),
(42, 'App\\Models\\User', 139),
(43, 'App\\Models\\User', 139),
(44, 'App\\Models\\User', 139),
(2, 'App\\Models\\User', 140),
(7, 'App\\Models\\User', 140),
(11, 'App\\Models\\User', 140),
(15, 'App\\Models\\User', 140),
(19, 'App\\Models\\User', 140),
(22, 'App\\Models\\User', 140),
(23, 'App\\Models\\User', 140),
(25, 'App\\Models\\User', 140),
(26, 'App\\Models\\User', 140),
(27, 'App\\Models\\User', 140),
(28, 'App\\Models\\User', 140),
(38, 'App\\Models\\User', 140),
(39, 'App\\Models\\User', 140),
(42, 'App\\Models\\User', 140),
(43, 'App\\Models\\User', 140),
(44, 'App\\Models\\User', 140),
(2, 'App\\Models\\User', 141),
(7, 'App\\Models\\User', 141),
(11, 'App\\Models\\User', 141),
(15, 'App\\Models\\User', 141),
(19, 'App\\Models\\User', 141),
(22, 'App\\Models\\User', 141),
(23, 'App\\Models\\User', 141),
(25, 'App\\Models\\User', 141),
(26, 'App\\Models\\User', 141),
(27, 'App\\Models\\User', 141),
(28, 'App\\Models\\User', 141),
(38, 'App\\Models\\User', 141),
(39, 'App\\Models\\User', 141),
(42, 'App\\Models\\User', 141),
(43, 'App\\Models\\User', 141),
(44, 'App\\Models\\User', 141),
(2, 'App\\Models\\User', 152),
(7, 'App\\Models\\User', 152),
(11, 'App\\Models\\User', 152),
(15, 'App\\Models\\User', 152),
(19, 'App\\Models\\User', 152),
(22, 'App\\Models\\User', 152),
(23, 'App\\Models\\User', 152),
(25, 'App\\Models\\User', 152),
(26, 'App\\Models\\User', 152),
(27, 'App\\Models\\User', 152),
(28, 'App\\Models\\User', 152),
(38, 'App\\Models\\User', 152),
(39, 'App\\Models\\User', 152),
(42, 'App\\Models\\User', 152),
(43, 'App\\Models\\User', 152),
(44, 'App\\Models\\User', 152);

-- --------------------------------------------------------

--
-- Table structure for table `model_has_roles`
--

CREATE TABLE `model_has_roles` (
  `role_id` bigint UNSIGNED NOT NULL,
  `model_type` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `model_id` bigint UNSIGNED NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `monthly_cprs`
--

CREATE TABLE `monthly_cprs` (
  `id` bigint NOT NULL,
  `student_id` bigint UNSIGNED NOT NULL,
  `class_id` bigint UNSIGNED NOT NULL,
  `assessment_month` date NOT NULL,
  `criteria_id` bigint NOT NULL,
  `grade` char(1) COLLATE utf8mb4_croatian_ci NOT NULL,
  `average_grade` char(1) COLLATE utf8mb4_croatian_ci DEFAULT NULL,
  `notes` text COLLATE utf8mb4_croatian_ci,
  `created_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_croatian_ci;

-- --------------------------------------------------------

--
-- Table structure for table `notices`
--

CREATE TABLE `notices` (
  `id` bigint UNSIGNED NOT NULL,
  `notice` text COLLATE utf8mb4_unicode_ci NOT NULL,
  `session_id` int UNSIGNED NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL,
  `from_date` timestamp NULL DEFAULT NULL,
  `to_date` timestamp NULL DEFAULT NULL,
  `notice_type` text COLLATE utf8mb4_unicode_ci,
  `class_id` bigint UNSIGNED DEFAULT NULL,
  `notice_title` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `password_reset_tokens`
--

CREATE TABLE `password_reset_tokens` (
  `email` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `token` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `permissions`
--

CREATE TABLE `permissions` (
  `id` bigint UNSIGNED NOT NULL,
  `name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `guard_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `permissions`
--

INSERT INTO `permissions` (`id`, `name`, `guard_name`, `created_at`, `updated_at`) VALUES
(1, 'create users', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(2, 'view users', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(3, 'edit users', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(4, 'delete users', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(5, 'promote students', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(6, 'create notices', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(7, 'view notices', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(8, 'edit notices', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(9, 'delete notices', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(10, 'create events', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(11, 'view events', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(12, 'edit events', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(13, 'delete events', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(14, 'create syllabi', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(15, 'view syllabi', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(16, 'edit syllabi', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(17, 'delete syllabi', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(18, 'create routines', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(19, 'view routines', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(20, 'edit routines', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(21, 'delete routines', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(22, 'create exams', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(23, 'view exams', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(24, 'delete exams', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(25, 'create exams rule', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(26, 'view exams rule', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(27, 'edit exams rule', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(28, 'delete exams rule', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(29, 'view exams history', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(30, 'create grading systems', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(31, 'view grading systems', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(32, 'edit grading systems', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(33, 'delete grading systems', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(34, 'create grading systems rule', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(35, 'view grading systems rule', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(36, 'edit grading systems rule', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(37, 'delete grading systems rule', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(38, 'take attendances', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(39, 'view attendances', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(40, 'update attendances type', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(41, 'submit assignments', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(42, 'create assignments', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(43, 'view assignments', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(44, 'save marks', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(45, 'view marks', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(46, 'create school sessions', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(47, 'create semesters', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(48, 'view semesters', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(49, 'edit semesters', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(50, 'assign teachers', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(51, 'create courses', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(52, 'view courses', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(53, 'edit courses', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(54, 'view academic settings', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(55, 'update marks submission window', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(56, 'update browse by session', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(57, 'create classes', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(58, 'view classes', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(59, 'edit classes', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(60, 'create sections', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(61, 'view sections', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02'),
(62, 'edit sections', 'web', '2025-06-12 03:34:02', '2025-06-12 03:34:02');

-- --------------------------------------------------------

--
-- Table structure for table `personal_access_tokens`
--

CREATE TABLE `personal_access_tokens` (
  `id` bigint UNSIGNED NOT NULL,
  `tokenable_type` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `tokenable_id` bigint UNSIGNED NOT NULL,
  `name` text COLLATE utf8mb4_unicode_ci NOT NULL,
  `token` varchar(64) COLLATE utf8mb4_unicode_ci NOT NULL,
  `abilities` text COLLATE utf8mb4_unicode_ci,
  `last_used_at` timestamp NULL DEFAULT NULL,
  `expires_at` timestamp NULL DEFAULT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `personal_access_tokens`
--

INSERT INTO `personal_access_tokens` (`id`, `tokenable_type`, `tokenable_id`, `name`, `token`, `abilities`, `last_used_at`, `expires_at`, `created_at`, `updated_at`) VALUES
(9, 'App\\Models\\SchoolUser', 26, 'api-token', '7555deeb4d33a3fa3877e27f3e496bbd9122b80ec41954fa51d9bea6ecd35496', '[\"*\"]', NULL, NULL, '2025-11-03 01:12:03', '2025-11-03 01:12:03'),
(10, 'App\\Models\\SchoolUser', 26, 'api-token', '7864f25416af7064f2678e3fe4d39acb1c774ee6ceb1cdf5ebdce6c24a3a506c', '[\"*\"]', NULL, NULL, '2025-11-03 15:22:41', '2025-11-03 15:22:41'),
(11, 'App\\Models\\SchoolUser', 26, 'api-token', '55a8117211b79164982f3eaae7ec38402afafce2bc5c5844b3b736acba8d2467', '[\"*\"]', '2025-11-03 15:51:51', NULL, '2025-11-03 15:51:41', '2025-11-03 15:51:51'),
(12, 'App\\Models\\SchoolUser', 26, 'api-token', '67a12d7dcb53acbd7e47eec5a09ff7c9086cdb9106879ef580c2ee5072224a46', '[\"*\"]', NULL, NULL, '2025-11-03 18:50:37', '2025-11-03 18:50:37'),
(13, 'App\\Models\\SchoolUser', 26, 'api-token', 'e4040e36d3706829e47e8b8974ad0522b4be855939d5809b0f7ca2d4f17846ef', '[\"*\"]', NULL, NULL, '2025-11-03 18:55:36', '2025-11-03 18:55:36'),
(14, 'App\\Models\\SchoolUser', 26, 'api-token', 'd6d48c62c8e98d33069a7168d7fa5c94808fc2342dd0feacf3b4114952562f6e', '[\"*\"]', '2025-11-03 18:59:13', NULL, '2025-11-03 18:56:50', '2025-11-03 18:59:13'),
(15, 'App\\Models\\SchoolUser', 26, 'api-token', 'c3882e9732c39506a36579b7a4f19c8896ffc4afdf64cb9e99c1e7094d382f14', '[\"*\"]', NULL, NULL, '2025-11-03 18:59:56', '2025-11-03 18:59:56'),
(16, 'App\\Models\\SchoolUser', 26, 'api-token', '1ce2ff8f2071ccbaa6aecc3c72b90a10bcf8caf340b42ba8ca865a3e259d4390', '[\"*\"]', NULL, NULL, '2025-11-03 19:19:21', '2025-11-03 19:19:21'),
(17, 'App\\Models\\SchoolUser', 26, 'api-token', 'c5bd2e3b97a8d8902fe446f622f0e3fae22243899075da12cbfed7441f285a31', '[\"*\"]', '2025-11-03 19:48:30', NULL, '2025-11-03 19:46:04', '2025-11-03 19:48:30'),
(18, 'App\\Models\\SchoolUser', 26, 'api-token', '7173b2f6542655e3ad89bf50ceb516582dbc2ffa002de369f16edb859822c158', '[\"*\"]', '2025-11-03 20:26:14', NULL, '2025-11-03 20:18:50', '2025-11-03 20:26:14'),
(19, 'App\\Models\\SchoolUser', 29, 'api-token', 'e098c22f3a02a27d86d2679c53699c3b9c806cbe530091e46e8bcec0215593b9', '[\"*\"]', '2025-11-04 21:53:11', NULL, '2025-11-03 21:16:06', '2025-11-04 21:53:11'),
(20, 'App\\Models\\SchoolUser', 26, 'api-token', '701b7ce6e1a9c4cd6cd1a89bb68e3f969a1061a9f26cfffe4776645957da4392', '[\"*\"]', '2025-11-04 13:26:01', NULL, '2025-11-04 13:25:49', '2025-11-04 13:26:01'),
(21, 'App\\Models\\SchoolUser', 26, 'api-token', '862428dd45a5f0ee16d29cdcbd964fbba82b0099b16687500bfe43090d04bc5c', '[\"*\"]', '2025-11-04 13:54:01', NULL, '2025-11-04 13:29:17', '2025-11-04 13:54:01'),
(22, 'App\\Models\\SchoolUser', 26, 'api-token', '70e159546e5988389833571411658402ad1a436414ecb1d298d535af3ae44841', '[\"*\"]', '2025-11-04 13:54:34', NULL, '2025-11-04 13:54:30', '2025-11-04 13:54:34'),
(23, 'App\\Models\\SchoolUser', 26, 'api-token', '80d6d561db10f6bfc224532f2a6452518f857f4c94caca3b1d8fa334c3f4c00f', '[\"*\"]', '2025-11-04 13:58:47', NULL, '2025-11-04 13:58:44', '2025-11-04 13:58:47'),
(24, 'App\\Models\\SchoolUser', 26, 'api-token', '2702bc7dd2854e4b50eb0859710f5f0905030ec98d76c2a85d62bdace4ea1e06', '[\"*\"]', '2025-11-04 14:47:21', NULL, '2025-11-04 14:19:24', '2025-11-04 14:47:21'),
(25, 'App\\Models\\SchoolUser', 26, 'api-token', 'd8445dd182e743fa842ce351373ca4c5f3a6cdc5b1e82d2860de8b3bc5eaa3e8', '[\"*\"]', '2025-11-04 14:54:40', NULL, '2025-11-04 14:50:49', '2025-11-04 14:54:40'),
(26, 'App\\Models\\SchoolUser', 26, 'api-token', '662f103322d04a0f8eb0c78ce696bfaca92246daf2ecf217227fd6566f427327', '[\"*\"]', NULL, NULL, '2025-11-04 15:10:53', '2025-11-04 15:10:53'),
(27, 'App\\Models\\SchoolUser', 26, 'api-token', 'be802ca74e5259145d1d7a4cd4f7b0f4e88f9925a6e68252e80138374516fdec', '[\"*\"]', '2025-11-04 15:36:00', NULL, '2025-11-04 15:35:56', '2025-11-04 15:36:00'),
(28, 'App\\Models\\SchoolUser', 26, 'api-token', '791af767b42eb8c1bbcb66d8fd7609c155306bfd85f6683bf416990a90d041b2', '[\"*\"]', NULL, NULL, '2025-11-04 16:43:30', '2025-11-04 16:43:30'),
(29, 'App\\Models\\SchoolUser', 26, 'api-token', 'fb0fd26636b2b00e7a75e2326b16d1558ee124b794d1e221ef2ccf03511a579c', '[\"*\"]', NULL, NULL, '2025-11-04 16:43:30', '2025-11-04 16:43:30'),
(30, 'App\\Models\\SchoolUser', 26, 'api-token', '747bf9889e3f76390ba3a0ba6f061924f3eb46067e1c2cf4129711a8df06e457', '[\"*\"]', NULL, NULL, '2025-11-04 16:43:30', '2025-11-04 16:43:30'),
(31, 'App\\Models\\SchoolUser', 26, 'api-token', 'd5f20a3a7d5b9458d46e2485010c50e73dc9045f60c08e96b2afe64e0ff9b430', '[\"*\"]', NULL, NULL, '2025-11-04 16:43:30', '2025-11-04 16:43:30'),
(32, 'App\\Models\\SchoolUser', 26, 'api-token', '57400a64ba2fc09be49a277f9ef825e034de05458146ac52479e918733286365', '[\"*\"]', NULL, NULL, '2025-11-04 16:43:30', '2025-11-04 16:43:30'),
(33, 'App\\Models\\SchoolUser', 26, 'api-token', '6374550ceaecce7f5f253644980bd16088a8e035b887137709859d61441531f4', '[\"*\"]', '2025-11-04 16:43:42', NULL, '2025-11-04 16:43:35', '2025-11-04 16:43:42'),
(34, 'App\\Models\\SchoolUser', 26, 'api-token', '4bfeecdd27a31446df3510ec17470f94e6ab577c5847156d88c2c7f29ab2f907', '[\"*\"]', '2025-11-04 16:48:00', NULL, '2025-11-04 16:47:56', '2025-11-04 16:48:00'),
(35, 'App\\Models\\SchoolUser', 26, 'api-token', 'a00748f9b5db2e3f5b3991c4ae5017222b402eb7c8fbe8a68031c726ab82366b', '[\"*\"]', NULL, NULL, '2025-11-04 16:55:50', '2025-11-04 16:55:50'),
(36, 'App\\Models\\SchoolUser', 26, 'api-token', 'c73361910c71ec82223154c750c88a8d34a96a409f140bd0f7ef725ee5da004a', '[\"*\"]', '2025-11-04 16:58:41', NULL, '2025-11-04 16:55:58', '2025-11-04 16:58:41'),
(37, 'App\\Models\\SchoolUser', 26, 'api-token', '683bc613aef982e41fb8556a537d73094914d03ea386ad2843fbf598a2113cd1', '[\"*\"]', NULL, NULL, '2025-11-04 17:49:34', '2025-11-04 17:49:34'),
(38, 'App\\Models\\SchoolUser', 26, 'api-token', 'a435f967fbf7dfcd0d32d80279aae07b101efe0398672f242f619e127e9f15f4', '[\"*\"]', NULL, NULL, '2025-11-04 17:49:34', '2025-11-04 17:49:34'),
(39, 'App\\Models\\SchoolUser', 26, 'api-token', 'a18738c19edae65f57cb570c47dc61119908900f9440ee1503fe0d1d6146e184', '[\"*\"]', NULL, NULL, '2025-11-04 17:49:34', '2025-11-04 17:49:34'),
(40, 'App\\Models\\SchoolUser', 26, 'api-token', 'ad0df9e29a0c804996a7c6b547060d41a8383e68fed5b6f2f7415eeae6de5e54', '[\"*\"]', NULL, NULL, '2025-11-04 17:49:34', '2025-11-04 17:49:34'),
(41, 'App\\Models\\SchoolUser', 26, 'api-token', 'e132ad21b957fcbdb40cf601d08bfc8c0e0a1c5ccb4a2d5ddb83479945de05e2', '[\"*\"]', '2025-11-04 17:50:00', NULL, '2025-11-04 17:49:34', '2025-11-04 17:50:00'),
(42, 'App\\Models\\SchoolUser', 26, 'api-token', 'd513db709ff1ec059516311a2242e1adc279c8ec374a033331daadd4ed88823d', '[\"*\"]', '2025-11-04 18:00:47', NULL, '2025-11-04 18:00:40', '2025-11-04 18:00:47'),
(43, 'App\\Models\\SchoolUser', 26, 'api-token', '42aa49f9c415852ee963ed89104a76aab89e67854de02c15a7d1bf8606fe74fd', '[\"*\"]', '2025-11-04 19:40:40', NULL, '2025-11-04 18:30:18', '2025-11-04 19:40:40'),
(44, 'App\\Models\\SchoolUser', 26, 'api-token', '7aa47f5fcbd5b3a4dbd53248451a145b029c631046721207906a980260277b66', '[\"*\"]', '2025-11-04 18:37:41', NULL, '2025-11-04 18:34:00', '2025-11-04 18:37:41'),
(45, 'App\\Models\\SchoolUser', 26, 'api-token', '082ef1c6b06d469c1878d9b18af75fd93c01e85ced7d354c047fe9e113d3d8d3', '[\"*\"]', '2025-11-04 18:39:51', NULL, '2025-11-04 18:38:53', '2025-11-04 18:39:51'),
(46, 'App\\Models\\SchoolUser', 26, 'api-token', '34be1ad60cf7d537ddded2867369bd863a80387c2820099f83f9053fce69f32b', '[\"*\"]', NULL, NULL, '2025-11-04 19:38:40', '2025-11-04 19:38:40'),
(47, 'App\\Models\\SchoolUser', 26, 'api-token', '1bfe52abdcf224212123850b5e6f986ae2d42cf78fe4ca13d2ba64e4801e374a', '[\"*\"]', '2025-11-04 20:19:27', NULL, '2025-11-04 20:13:49', '2025-11-04 20:19:27'),
(48, 'App\\Models\\SchoolUser', 29, 'api-token', '6f3dc807524af3511408306a916d4816a675ff928bdc65938222f56611ebf7d1', '[\"*\"]', '2025-11-04 22:07:53', NULL, '2025-11-04 21:53:38', '2025-11-04 22:07:53'),
(49, 'App\\Models\\SchoolUser', 29, 'api-token', '7ff23fc58913493febd1737f14e832b6ce2c817a0aa56483a32834c999bcd40d', '[\"*\"]', NULL, NULL, '2025-11-05 02:46:06', '2025-11-05 02:46:06'),
(50, 'App\\Models\\SchoolUser', 29, 'api-token', '5e6b6ed596e9a20c62b1e526b3a3b4fe0ffb4d3b8c9d316d3ea71f98462b2669', '[\"*\"]', '2025-11-05 02:47:23', NULL, '2025-11-05 02:46:28', '2025-11-05 02:47:23'),
(51, 'App\\Models\\User', 143, 'api-token', 'd3d6e0a1fe03250f854eee33395ce6e515117d2210ecb66988b955a0fd1f8511', '[\"*\"]', '2025-11-05 02:48:02', NULL, '2025-11-05 02:47:34', '2025-11-05 02:48:02'),
(52, 'App\\Models\\SchoolUser', 29, 'api-token', '8850ce4c6a9aae3371277fe7e5046d6b6bc5221ee2b3fd9975ee1257e0c80fdd', '[\"*\"]', '2025-11-05 19:32:29', NULL, '2025-11-05 02:48:14', '2025-11-05 19:32:29'),
(53, 'App\\Models\\SchoolUser', 26, 'api-token', '1b0703f179daa097859768f464232b5f6995d0d05d8edad381becad72be42884', '[\"*\"]', '2025-11-05 14:31:10', NULL, '2025-11-05 14:31:07', '2025-11-05 14:31:10'),
(54, 'App\\Models\\SchoolUser', 26, 'api-token', 'c5bcbec2c30a03f8ea98a88cbaf5068023680e67f80509928d71bb45b126b80f', '[\"*\"]', '2025-11-05 15:45:25', NULL, '2025-11-05 15:45:24', '2025-11-05 15:45:25'),
(55, 'App\\Models\\SchoolUser', 26, 'api-token', '51aca8a5ab42c180150f79c55d2b6efda59f28c30eea9b929ab698b988bf4c23', '[\"*\"]', '2025-11-05 17:38:39', NULL, '2025-11-05 17:28:33', '2025-11-05 17:38:39'),
(56, 'App\\Models\\SchoolUser', 26, 'api-token', '5fb429a7b9edb322d67411df51edf93e1e4f51b58fb1424691c2f5a09f76ebac', '[\"*\"]', '2025-11-05 18:21:48', NULL, '2025-11-05 17:40:03', '2025-11-05 18:21:48'),
(57, 'App\\Models\\SchoolUser', 29, 'api-token', 'bc8274ff1dcc3550c9b32eaa43d856eb5ce4b3756b93c4c4141b5b05ba574a6e', '[\"*\"]', NULL, NULL, '2025-11-05 18:51:23', '2025-11-05 18:51:23'),
(58, 'App\\Models\\SchoolUser', 26, 'api-token', 'b4cfed5003080bde60949ffef7bcce6ad3dab74edf42ee76dd6e37a9d5304c66', '[\"*\"]', '2025-11-05 19:18:09', NULL, '2025-11-05 19:17:33', '2025-11-05 19:18:09'),
(59, 'App\\Models\\SchoolUser', 26, 'api-token', 'bd2edd020e2a99413a0b14ceace81fc6e1f6f1f6992f7a82f7fc9c172de8b87d', '[\"*\"]', '2025-11-05 19:42:20', NULL, '2025-11-05 19:27:53', '2025-11-05 19:42:20'),
(60, 'App\\Models\\SchoolUser', 29, 'api-token', '56331d3152029c2ded00cb27491d00b3473ec3d7e8b7890acd2a61699d39c2ec', '[\"*\"]', NULL, NULL, '2025-11-05 19:31:15', '2025-11-05 19:31:15'),
(61, 'App\\Models\\SchoolUser', 29, 'api-token', '993e50fd6f57481a95c090fc7cd92584b73b8c532beca8013351f9370ac68ff8', '[\"*\"]', NULL, NULL, '2025-11-05 19:31:44', '2025-11-05 19:31:44'),
(62, 'App\\Models\\SchoolUser', 29, 'api-token', '382d353753f3945d5291f80826cf8d390145ee43fa39cbaf17aeb7ce9fcb4edc', '[\"*\"]', NULL, NULL, '2025-11-05 19:32:25', '2025-11-05 19:32:25'),
(63, 'App\\Models\\SchoolUser', 29, 'api-token', '9692e108f132fe3f424d79d52ec637c2edc6d1b970a1b57afaa5ce42ede1fe00', '[\"*\"]', '2025-11-06 20:34:54', NULL, '2025-11-05 19:48:21', '2025-11-06 20:34:54'),
(64, 'App\\Models\\SchoolUser', 26, 'api-token', 'f554fed916da6baba2ee4527c31c64f60d380822055aa03ae9a235ff3d771b79', '[\"*\"]', '2025-11-05 19:49:09', NULL, '2025-11-05 19:49:03', '2025-11-05 19:49:09'),
(65, 'App\\Models\\SchoolUser', 26, 'api-token', 'f6738da8af16566d0ec333feda690f04889315a87742fedd6f12de569b7b5a09', '[\"*\"]', '2025-11-05 19:57:32', NULL, '2025-11-05 19:50:12', '2025-11-05 19:57:32'),
(66, 'App\\Models\\SchoolUser', 26, 'api-token', 'caf94002b03d66020450451b67071226eb80bc5117283667d5f43426b9469ec9', '[\"*\"]', '2025-11-05 20:09:22', NULL, '2025-11-05 20:00:40', '2025-11-05 20:09:22'),
(67, 'App\\Models\\SchoolUser', 30, 'api-token', '7f3081560c4df1b242e8343b75c9cfc2a4853148660a50a0b749be1c382d4013', '[\"*\"]', '2025-11-05 20:33:31', NULL, '2025-11-05 20:26:25', '2025-11-05 20:33:31'),
(68, 'App\\Models\\SchoolUser', 30, 'api-token', '70d51b70d2243c1deb5cfaa147c6fa540f7b7dfde548c3a00294fd7079dab57d', '[\"*\"]', '2025-11-05 20:42:59', NULL, '2025-11-05 20:42:49', '2025-11-05 20:42:59'),
(69, 'App\\Models\\SchoolUser', 30, 'api-token', '1f5a072c4f41da28189d8343e5e5bad55ecb28ce01c198575c2a60d61f81e9cb', '[\"*\"]', '2025-11-05 21:05:51', NULL, '2025-11-05 21:05:46', '2025-11-05 21:05:51'),
(70, 'App\\Models\\SchoolUser', 30, 'api-token', '11ca304e9ae790f59e010d1d02a0454b9f6662287ba1d0b6aa4ad69df79300f0', '[\"*\"]', '2025-11-05 21:20:02', NULL, '2025-11-05 21:14:26', '2025-11-05 21:20:02'),
(71, 'App\\Models\\SchoolUser', 30, 'api-token', 'f0f56e469056fa07d1a622f701034a47fc7bc6176529a236d0156b1d8dad1168', '[\"*\"]', '2025-11-05 21:21:01', NULL, '2025-11-05 21:21:00', '2025-11-05 21:21:01'),
(72, 'App\\Models\\SchoolUser', 30, 'api-token', '88a2ecd92fc2ec078a110c43c506598d3548c97d93f40d11412e322657b5adb0', '[\"*\"]', '2025-11-05 21:25:32', NULL, '2025-11-05 21:25:27', '2025-11-05 21:25:32'),
(73, 'App\\Models\\SchoolUser', 26, 'api-token', 'c63043a920389f43b97bf331cfea0e50f26f75e05542e9e1f0c553f550103d1a', '[\"*\"]', '2025-11-06 13:47:37', NULL, '2025-11-06 13:47:27', '2025-11-06 13:47:37'),
(74, 'App\\Models\\SchoolUser', 32, 'api-token', 'c7f3f03289ab6edda5202d3538d3568962359f8745e1d55862d25e3d8fb54949', '[\"*\"]', '2025-11-06 13:58:44', NULL, '2025-11-06 13:52:46', '2025-11-06 13:58:44'),
(75, 'App\\Models\\User', 146, 'api-token', '37498892ee678112b3bb2fc9a06c39563049e59ff59c22ffa768a998845708b9', '[\"*\"]', NULL, NULL, '2025-11-06 13:59:15', '2025-11-06 13:59:15'),
(76, 'App\\Models\\SchoolUser', 30, 'api-token', '8ce59ada254966893ef712b8a376abaa2cdae73764fdde8ea4bb204394fb22b3', '[\"*\"]', '2025-11-06 14:00:43', NULL, '2025-11-06 14:00:12', '2025-11-06 14:00:43'),
(77, 'App\\Models\\SchoolUser', 33, 'api-token', '6873b76b752b0484d1d3853961392225586c92f68d7ef5e245f8c9033dcaaa64', '[\"*\"]', '2025-11-06 15:44:28', NULL, '2025-11-06 15:44:26', '2025-11-06 15:44:28'),
(78, 'App\\Models\\SchoolUser', 33, 'api-token', '7ada9417c68532b23f3131114567a74b93bfa2edd2e89bd068ed6ec7060f0f06', '[\"*\"]', '2025-11-06 15:58:07', NULL, '2025-11-06 15:58:05', '2025-11-06 15:58:07'),
(79, 'App\\Models\\SchoolUser', 33, 'api-token', '211acf6ffe22ee653e93d23076bfa98c62e493e087af71703bbaf31b17b328ac', '[\"*\"]', '2025-11-06 15:59:39', NULL, '2025-11-06 15:59:38', '2025-11-06 15:59:39'),
(80, 'App\\Models\\SchoolUser', 33, 'api-token', '347619b3cc4615fe5cf852f78728b8a8bc04c5f1f1739862cdd7b9cbf9054834', '[\"*\"]', '2025-11-06 16:05:24', NULL, '2025-11-06 16:04:10', '2025-11-06 16:05:24'),
(81, 'App\\Models\\SchoolUser', 33, 'api-token', 'e1f14ea5aeca08d15f89c3c10b3b3e06f73850b9d0f6e36b90b2426a00cce24a', '[\"*\"]', '2025-11-06 17:57:32', NULL, '2025-11-06 17:57:31', '2025-11-06 17:57:32'),
(82, 'App\\Models\\SchoolUser', 33, 'api-token', '14c4889c9564aa1626a6c5715ccc2fcea67d7f137e79b2ff04dab895913eb098', '[\"*\"]', '2025-11-06 17:59:08', NULL, '2025-11-06 17:59:07', '2025-11-06 17:59:08'),
(83, 'App\\Models\\SchoolUser', 33, 'api-token', 'eb5e5b88f96f94296b3f778fc987b1f250b7e1782625d5c015b5d32555a35ff3', '[\"*\"]', '2025-11-06 18:54:33', NULL, '2025-11-06 18:54:32', '2025-11-06 18:54:33'),
(84, 'App\\Models\\SchoolUser', 33, 'api-token', '8fec9742746166c433c27990a54726c717370f69b9700a1c8923cd2599664ee6', '[\"*\"]', '2025-11-06 18:59:13', NULL, '2025-11-06 18:59:11', '2025-11-06 18:59:13'),
(85, 'App\\Models\\SchoolUser', 33, 'api-token', '505af96adda3dfd7dc05fceee1bc6fafb3b901c8a0fdfdbc61f9280801cef941', '[\"*\"]', '2025-11-06 19:25:12', NULL, '2025-11-06 19:00:29', '2025-11-06 19:25:12'),
(86, 'App\\Models\\SchoolUser', 33, 'api-token', 'c7dc18df456b4a17e45fc4535f963e2ea245efb1cda746455dce6248d9a9d2b0', '[\"*\"]', '2025-11-06 19:28:15', NULL, '2025-11-06 19:26:49', '2025-11-06 19:28:15'),
(87, 'App\\Models\\SchoolUser', 29, 'api-token', 'c88998764e94018e3c2d0a06273926e97eb10ead07d7680de72f6bbbdc0385b4', '[\"*\"]', '2025-11-06 19:46:44', NULL, '2025-11-06 19:46:27', '2025-11-06 19:46:44'),
(88, 'App\\Models\\SchoolUser', 33, 'api-token', '9485c0eb8748b5c1094d96a66c0aaa1f40b7d18e8f72eab38b62dbee4e793732', '[\"*\"]', '2025-11-06 19:48:53', NULL, '2025-11-06 19:48:51', '2025-11-06 19:48:53'),
(89, 'App\\Models\\SchoolUser', 33, 'api-token', '721dbac3e42fc6ecb3393bfaf8e23d3d2e3a336215aa238ce902984549e36b95', '[\"*\"]', '2025-11-06 20:15:53', NULL, '2025-11-06 20:15:48', '2025-11-06 20:15:53'),
(90, 'App\\Models\\SchoolUser', 33, 'api-token', '2c3886f82c89fcf133bb72bffe77eb31cab162f94ce647b55ab921bd636c92c8', '[\"*\"]', '2025-11-06 20:16:58', NULL, '2025-11-06 20:16:57', '2025-11-06 20:16:58'),
(91, 'App\\Models\\SchoolUser', 33, 'api-token', '4cb91eff44920b40cca5c951dd096708778d6c36552e1361f7c0c991a79709e7', '[\"*\"]', '2025-11-06 20:23:57', NULL, '2025-11-06 20:21:47', '2025-11-06 20:23:57'),
(92, 'App\\Models\\User', 148, 'api-token', '50f384523248b1e383792c44c1b4d01468989d54f8bb169a9a0c7551d94db7d9', '[\"*\"]', NULL, NULL, '2025-11-06 20:24:23', '2025-11-06 20:24:23'),
(93, 'App\\Models\\SchoolUser', 29, 'api-token', '685122691136cc2e6ff5bb06b4add1e8f09c664d4664997abc08ef9468469e0e', '[\"*\"]', '2025-11-06 20:27:09', NULL, '2025-11-06 20:24:57', '2025-11-06 20:27:09'),
(94, 'App\\Models\\User', 149, 'api-token', 'db60594ce6a0d7cbddee0114f14cac1b582cae2d768acc50e704cf58d7096537', '[\"*\"]', '2025-11-06 21:23:20', NULL, '2025-11-06 20:27:31', '2025-11-06 21:23:20'),
(95, 'App\\Models\\User', 149, 'api-token', '65445f400d06b9f836f50343a6789cb55d16d0972f6e7f2335166dbd023c7b9a', '[\"*\"]', NULL, NULL, '2025-11-06 20:31:12', '2025-11-06 20:31:12'),
(96, 'App\\Models\\SchoolUser', 33, 'api-token', 'c9d0d48391a3f5a3f94d12ba5e2c81f004208faca3dc8f2ef461a521ae1719b6', '[\"*\"]', '2025-11-06 20:56:13', NULL, '2025-11-06 20:54:45', '2025-11-06 20:56:13'),
(97, 'App\\Models\\User', 148, 'api-token', 'a15c3f689126c3a1d44ba901ee97a1221d80b8fea93a760bee4e50c050611fb7', '[\"*\"]', '2025-11-06 21:19:22', NULL, '2025-11-06 21:19:20', '2025-11-06 21:19:22'),
(98, 'App\\Models\\SchoolUser', 29, 'api-token', '8fecd44f784158a7f424470b26ea6153b57ded0c106d54ff8e335407805d74e3', '[\"*\"]', NULL, NULL, '2025-11-06 21:22:31', '2025-11-06 21:22:31'),
(99, 'App\\Models\\User', 148, 'api-token', '3ef1294e245864c6bf98ef91de3f54a6bac68666bcd4fc6ad975db46a3e7a163', '[\"*\"]', '2025-11-06 21:28:52', NULL, '2025-11-06 21:28:08', '2025-11-06 21:28:52'),
(100, 'App\\Models\\SchoolUser', 33, 'api-token', '1eab89a4e033914a313ed71075b503aa16d3c50e7c8293d5602223c6fbf6f7d1', '[\"*\"]', '2025-11-06 21:30:11', NULL, '2025-11-06 21:29:49', '2025-11-06 21:30:11'),
(101, 'App\\Models\\SchoolUser', 34, 'api-token', '63a47723aba1b3d8676dfad71d98da7ee03a7301c2a4ef2be0ec1b53fadf54b4', '[\"*\"]', '2025-11-06 21:38:31', NULL, '2025-11-06 21:38:30', '2025-11-06 21:38:31'),
(102, 'App\\Models\\SchoolUser', 34, 'api-token', '70d0eebd3464fccd23ce54fd0378b83348615a0a5d1afdd851cd14e6ca5325ab', '[\"*\"]', '2025-11-06 21:41:20', NULL, '2025-11-06 21:39:18', '2025-11-06 21:41:20'),
(103, 'App\\Models\\User', 150, 'api-token', '54cecefb4ed551519bf1022176fd92403e6d8003fe7aa3146c50712d8adb56c1', '[\"*\"]', '2025-11-06 21:42:41', NULL, '2025-11-06 21:42:39', '2025-11-06 21:42:41'),
(104, 'App\\Models\\SchoolUser', 33, 'api-token', 'e2f4b2453256ec5ebe89ca6ea20fa9d83c89004fbc8b4d9ee6189ba27b6eedcf', '[\"*\"]', '2025-11-09 14:22:21', NULL, '2025-11-09 14:22:18', '2025-11-09 14:22:21'),
(105, 'App\\Models\\SchoolUser', 33, 'api-token', 'c2988279498ddcdcd91efa0c1347d807d35b05027ec96de7bf32e24776200e5c', '[\"*\"]', '2025-11-09 14:33:01', NULL, '2025-11-09 14:31:07', '2025-11-09 14:33:01'),
(106, 'App\\Models\\SchoolUser', 33, 'api-token', 'e637a725e4ecf88d14b0e090fd9db9ddedd48723893330a6f8a5e1d6e43dbc76', '[\"*\"]', '2025-11-09 14:42:46', NULL, '2025-11-09 14:41:15', '2025-11-09 14:42:46'),
(107, 'App\\Models\\SchoolUser', 33, 'api-token', '3d9514cc5e9a6271ab367c0e3f3af1cc0d86421cb2bc9bf0bb73172ac9a246d7', '[\"*\"]', '2025-11-09 14:48:09', NULL, '2025-11-09 14:48:08', '2025-11-09 14:48:09'),
(108, 'App\\Models\\SchoolUser', 33, 'api-token', '5d122f5e763762b564bd20bb3b219435dfdb3465712ad47cbb6adc55a46a526c', '[\"*\"]', '2025-11-09 14:53:48', NULL, '2025-11-09 14:53:47', '2025-11-09 14:53:48'),
(109, 'App\\Models\\SchoolUser', 33, 'api-token', '9acafd9b2516c8a2505cd409b5c29e56d05964d08cb650dc6f3dbe9f71a25a2a', '[\"*\"]', '2025-11-09 15:19:47', NULL, '2025-11-09 15:19:46', '2025-11-09 15:19:47'),
(110, 'App\\Models\\SchoolUser', 33, 'api-token', '3efeeedfac5057c5c40951cc2f349341530b2b52d44cecdca7bcfd2829eda7c1', '[\"*\"]', '2025-11-09 15:51:47', NULL, '2025-11-09 15:51:45', '2025-11-09 15:51:47'),
(111, 'App\\Models\\SchoolUser', 33, 'api-token', 'd2cc23bf051fd287056d73e761b0809e2575be7ddade518851a051c265bff682', '[\"*\"]', '2025-11-09 16:11:12', NULL, '2025-11-09 16:09:50', '2025-11-09 16:11:12'),
(112, 'App\\Models\\SchoolUser', 33, 'api-token', 'c8b9648d3adb5af72d0f215df7e0a1b002321bf87a9f44706532b523181e89e6', '[\"*\"]', '2025-11-09 16:12:42', NULL, '2025-11-09 16:12:40', '2025-11-09 16:12:42'),
(113, 'App\\Models\\SchoolUser', 33, 'api-token', '1f3da607640a37d98ffdad1762a33262ee15e58ec6f2822b0445cbcc3e6ad279', '[\"*\"]', '2025-11-09 18:36:13', NULL, '2025-11-09 16:25:57', '2025-11-09 18:36:13'),
(114, 'App\\Models\\SchoolUser', 33, 'api-token', '00fe944929d50bf7f7fbb7104d140c54a69846c18506b2e2d2f73a7856e8887b', '[\"*\"]', '2025-11-09 16:28:51', NULL, '2025-11-09 16:28:49', '2025-11-09 16:28:51'),
(115, 'App\\Models\\SchoolUser', 33, 'api-token', 'd1d6b52f558f1428b8cf63a382362b278f8f71e41ec43da1f8900f8383a9c398', '[\"*\"]', '2025-11-09 16:35:54', NULL, '2025-11-09 16:29:50', '2025-11-09 16:35:54'),
(116, 'App\\Models\\SchoolUser', 33, 'api-token', '15dffa167701f22c72851b443ca4ff00ee917544a06ee49f2364c41246a5d887', '[\"*\"]', '2025-11-09 16:55:12', NULL, '2025-11-09 16:55:10', '2025-11-09 16:55:12'),
(117, 'App\\Models\\SchoolUser', 33, 'api-token', '1a23a4fe078617abc371b5c824d20c2264ec29891851633f06b16e7668c7497a', '[\"*\"]', '2025-11-09 16:56:37', NULL, '2025-11-09 16:56:31', '2025-11-09 16:56:37'),
(118, 'App\\Models\\SchoolUser', 33, 'api-token', 'e6a455c532b084329012096b941af6338d465ec280d5f1aed9d9bbd10eaec911', '[\"*\"]', '2025-11-09 17:45:06', NULL, '2025-11-09 17:42:38', '2025-11-09 17:45:06'),
(119, 'App\\Models\\SchoolUser', 33, 'api-token', 'fb8782e13db29092ced51fb70a2745d5b9ca4df5bb104471331f2478c0ee5726', '[\"*\"]', '2025-11-09 17:48:10', NULL, '2025-11-09 17:46:23', '2025-11-09 17:48:10'),
(120, 'App\\Models\\SchoolUser', 33, 'api-token', 'b1880c462eccaf49a90d952dffb3f8449cf42037eddea8bfacca01d71974790e', '[\"*\"]', '2025-11-09 17:53:06', NULL, '2025-11-09 17:50:34', '2025-11-09 17:53:06'),
(121, 'App\\Models\\SchoolUser', 33, 'api-token', 'c9a88ef8f89567f1275b71536ae6338c2d1f2abdad636483b84805be28639177', '[\"*\"]', '2025-11-09 18:34:11', NULL, '2025-11-09 18:07:49', '2025-11-09 18:34:11'),
(122, 'App\\Models\\SchoolUser', 33, 'api-token', 'f499ff5b2d4475a72a475222170ff3d731ccb4d629808a29bbc9fcfc17a8713e', '[\"*\"]', '2025-11-09 18:35:01', NULL, '2025-11-09 18:34:58', '2025-11-09 18:35:01'),
(123, 'App\\Models\\SchoolUser', 33, 'api-token', 'da50d46ddba3b92308b1af17490010aa7df3a1bab4dda3e5f86557b5a4f7d5f9', '[\"*\"]', '2025-11-09 19:33:22', NULL, '2025-11-09 19:32:13', '2025-11-09 19:33:22'),
(124, 'App\\Models\\SchoolUser', 33, 'api-token', '0459051bd35a7cd835e04ea9f1b812c70bda70d8c42aa4d4548dd08836059447', '[\"*\"]', '2025-11-09 19:59:45', NULL, '2025-11-09 19:59:32', '2025-11-09 19:59:45'),
(125, 'App\\Models\\SchoolUser', 33, 'api-token', '87010e948c45544f29a8e3742e19f515662c1ac68502dbba47f8e1e17f0d670e', '[\"*\"]', '2025-11-09 20:00:17', NULL, '2025-11-09 20:00:04', '2025-11-09 20:00:17'),
(126, 'App\\Models\\SchoolUser', 29, 'api-token', 'cbb605bbf915cdc62c5722f72eee0c2e0f57f1cba61514cdc8b0005d6297c609', '[\"*\"]', '2025-11-09 21:43:13', NULL, '2025-11-09 21:35:41', '2025-11-09 21:43:13'),
(127, 'App\\Models\\SchoolUser', 33, 'api-token', '5bfcf21f390284e04eaac0ed769457be18013492a278e7397b5c5e0d558259d7', '[\"*\"]', '2025-11-10 13:58:24', NULL, '2025-11-10 13:58:18', '2025-11-10 13:58:24'),
(128, 'App\\Models\\SchoolUser', 33, 'api-token', 'ba7932279a2132df73bcdaab583a6e916eb796e807fdd88e270f8d43378807fb', '[\"*\"]', '2025-11-10 19:51:12', NULL, '2025-11-10 14:01:17', '2025-11-10 19:51:12'),
(129, 'App\\Models\\SchoolUser', 33, 'api-token', '298a187103b325ae4299059217ff26f7a26b226a2c6512838cbe83bfc56c5147', '[\"*\"]', '2025-11-10 14:06:41', NULL, '2025-11-10 14:06:40', '2025-11-10 14:06:41'),
(130, 'App\\Models\\SchoolUser', 33, 'api-token', '1c563e770477aa25b0bd18cb912d192799947e5ddb22935c2289c0feebceddd0', '[\"*\"]', '2025-11-10 14:13:11', NULL, '2025-11-10 14:13:10', '2025-11-10 14:13:11'),
(131, 'App\\Models\\SchoolUser', 33, 'api-token', '45ac0b266a997332520ed3e54afabfc0f75d720602d1c16d25abbb011d14ca3f', '[\"*\"]', '2025-11-10 14:29:52', NULL, '2025-11-10 14:20:05', '2025-11-10 14:29:52'),
(132, 'App\\Models\\SchoolUser', 33, 'api-token', 'c7879c566588d37eab2434932d437d2ef547566e700adb26518f4cf7fce39cf3', '[\"*\"]', '2025-11-10 14:35:13', NULL, '2025-11-10 14:35:09', '2025-11-10 14:35:13'),
(133, 'App\\Models\\SchoolUser', 33, 'api-token', 'e4ecf2e80ecdd11b767aa8569d4ef589652b573965b8849a793f701363fcb6f9', '[\"*\"]', '2025-11-10 14:36:58', NULL, '2025-11-10 14:36:14', '2025-11-10 14:36:58'),
(134, 'App\\Models\\SchoolUser', 33, 'api-token', '38debf35a3df0dee837d18ddb5e9db0a4ceddac4206e8ad3d807d5a2db22b7e6', '[\"*\"]', '2025-11-10 14:42:36', NULL, '2025-11-10 14:38:21', '2025-11-10 14:42:36'),
(135, 'App\\Models\\SchoolUser', 33, 'api-token', '74f100af89713c16d474c563b0481ed3e9b56410c23405301574880d8262ab01', '[\"*\"]', '2025-11-10 14:58:25', NULL, '2025-11-10 14:58:22', '2025-11-10 14:58:25'),
(136, 'App\\Models\\SchoolUser', 33, 'api-token', 'fb3c63838cd3ed1221cceb3dedbdb269bcda55505b1456fc126d1acf80b68615', '[\"*\"]', '2025-11-10 15:00:29', NULL, '2025-11-10 15:00:21', '2025-11-10 15:00:29'),
(137, 'App\\Models\\SchoolUser', 33, 'api-token', 'd0048696a33334253e34e26d9a13904ecc20b21e07bf83aa30d012bfdf1adb22', '[\"*\"]', '2025-11-10 15:06:29', NULL, '2025-11-10 15:06:25', '2025-11-10 15:06:29'),
(138, 'App\\Models\\SchoolUser', 33, 'api-token', '23d17bae63d182cb4879c2291239e3ea0880ceb5f8f31186c9b8cb149ba14289', '[\"*\"]', '2025-11-10 19:32:46', NULL, '2025-11-10 15:07:07', '2025-11-10 19:32:46'),
(139, 'App\\Models\\SchoolUser', 33, 'api-token', 'dbbad5453216dc1f92e924e5fa9fe591d29228057e1b708d70eab5026f91cf1e', '[\"*\"]', '2025-11-10 19:43:28', NULL, '2025-11-10 19:36:04', '2025-11-10 19:43:28'),
(140, 'App\\Models\\SchoolUser', 33, 'api-token', 'a7ae4f59c429dcbcb32bad96ade2822cf4d20392d605c8a77325f3b426d76cf6', '[\"*\"]', '2025-11-10 19:55:23', NULL, '2025-11-10 19:52:04', '2025-11-10 19:55:23'),
(141, 'App\\Models\\SchoolUser', 33, 'api-token', '4b41ce1ead004f56a12f9623c4c3dafdb6d1b03790e064865f27ebe7e1128264', '[\"*\"]', '2025-11-10 20:44:13', NULL, '2025-11-10 20:44:11', '2025-11-10 20:44:13'),
(142, 'App\\Models\\SchoolUser', 33, 'api-token', '93b7f9d358a41bf5dfbd9f2d45737296a027d46b6a93ddc508c80f2b7045866b', '[\"*\"]', '2025-11-10 20:44:47', NULL, '2025-11-10 20:44:45', '2025-11-10 20:44:47'),
(143, 'App\\Models\\SchoolUser', 33, 'api-token', 'f6c6cdca0e1bbf7aa4bca39f1330c3724de27929530139f8bbd559addb805a80', '[\"*\"]', '2025-11-10 21:32:08', NULL, '2025-11-10 20:45:11', '2025-11-10 21:32:08'),
(144, 'App\\Models\\SchoolUser', 29, 'api-token', '6bd21a3173c0cc4cf0b843226fa24527bb4303ca3b5a3abe4fbfca0ff02ef88e', '[\"*\"]', '2025-11-10 21:30:32', NULL, '2025-11-10 21:30:07', '2025-11-10 21:30:32'),
(145, 'App\\Models\\SchoolUser', 33, 'api-token', '60ea20979907042cf2f67517ea0f821fb5c44d2681addebd3449802476291e1a', '[\"*\"]', '2025-11-10 21:41:29', NULL, '2025-11-10 21:36:15', '2025-11-10 21:41:29'),
(146, 'App\\Models\\SchoolUser', 33, 'api-token', '34b40fae37d83a3d104a581cd897214747e99aa52b1db627679e494ce5db255c', '[\"*\"]', '2025-11-11 04:13:05', NULL, '2025-11-11 04:00:27', '2025-11-11 04:13:05'),
(147, 'App\\Models\\SchoolUser', 33, 'api-token', 'f59cbe14eda0b37b1383198934289848de20be04a12a09460071b76646a27b8b', '[\"*\"]', '2025-11-11 16:48:12', NULL, '2025-11-11 16:48:09', '2025-11-11 16:48:12'),
(148, 'App\\Models\\SchoolUser', 33, 'api-token', '5cce783b54ad2f0f949fd32d2f156e30a2dc01f0ec21c7d4ab838c1aa3b6b82b', '[\"*\"]', '2025-11-11 16:49:02', NULL, '2025-11-11 16:48:59', '2025-11-11 16:49:02'),
(149, 'App\\Models\\SchoolUser', 33, 'api-token', 'd85146d67d26f0a0dc88af07be286cb06d84471fc0d298ff257632f771317364', '[\"*\"]', '2025-11-11 16:49:35', NULL, '2025-11-11 16:49:33', '2025-11-11 16:49:35'),
(150, 'App\\Models\\SchoolUser', 33, 'api-token', '8d310a0dceb475ffcb7d0953bc319eae896d57f8fee6749fa0916efa88fdf6aa', '[\"*\"]', '2025-11-11 16:50:50', NULL, '2025-11-11 16:50:47', '2025-11-11 16:50:50'),
(151, 'App\\Models\\SchoolUser', 33, 'api-token', '64c59c213a0a5e7787734d14b9d61cb10051daab95f611aea12bdbc3a019f644', '[\"*\"]', '2025-11-11 16:53:18', NULL, '2025-11-11 16:53:15', '2025-11-11 16:53:18'),
(152, 'App\\Models\\SchoolUser', 34, 'api-token', '805dc595037acfad27657e93002afc043f4581ac210fc5352bab308fad756498', '[\"*\"]', '2025-11-11 16:56:55', NULL, '2025-11-11 16:56:52', '2025-11-11 16:56:55'),
(153, 'App\\Models\\SchoolUser', 34, 'api-token', '4f5caf24d714363fc13cb16a83d0f0a332e74422a543b4475d919e9e1dc760f4', '[\"*\"]', '2025-11-11 16:58:15', NULL, '2025-11-11 16:58:12', '2025-11-11 16:58:15'),
(154, 'App\\Models\\SchoolUser', 34, 'api-token', '9bfd531083ab453a83adafab332a867e1a19f6a5abb284853e447bb400528d96', '[\"*\"]', '2025-11-11 17:04:28', NULL, '2025-11-11 17:04:24', '2025-11-11 17:04:28'),
(155, 'App\\Models\\SchoolUser', 33, 'api-token', '7a7a2aab227d94ae372f6bd1bf5ba37bef521dbc6e838c8a827e2ccc12d4a4f5', '[\"*\"]', '2025-11-11 17:06:33', NULL, '2025-11-11 17:06:29', '2025-11-11 17:06:33'),
(156, 'App\\Models\\SchoolUser', 29, 'api-token', '0cd82ddf995699447cd8a3f1211c8158b3f9c128705d45e02f3f19b19de4d2c1', '[\"*\"]', '2025-11-11 18:23:35', NULL, '2025-11-11 18:23:17', '2025-11-11 18:23:35'),
(157, 'App\\Models\\SchoolUser', 35, 'api-token', '29eaf2015824cee4c9edead71dccb0ca1b60af84bfad864065f8d2527fade9a4', '[\"*\"]', '2025-11-11 18:35:36', NULL, '2025-11-11 18:34:12', '2025-11-11 18:35:36'),
(158, 'App\\Models\\SchoolUser', 33, 'api-token', '5c6d690be894e4c20181d41e2b6291755085f22a3c5a032c60d9b71a17e517f9', '[\"*\"]', '2025-11-11 18:43:17', NULL, '2025-11-11 18:37:40', '2025-11-11 18:43:17'),
(159, 'App\\Models\\SchoolUser', 33, 'api-token', '3461c5b4aa56b7d2c8e01cd3a7fe8fa8e42c738e9031aba47a88ba798ef0bcef', '[\"*\"]', '2025-11-11 18:49:26', NULL, '2025-11-11 18:44:48', '2025-11-11 18:49:26'),
(160, 'App\\Models\\SchoolUser', 33, 'api-token', '93c78c1d3ccc1553c7b0758823e18df9b72296c6c21ae06eb0d1fe409bc6f3f9', '[\"*\"]', '2025-11-11 19:22:38', NULL, '2025-11-11 19:22:35', '2025-11-11 19:22:38'),
(161, 'App\\Models\\SchoolUser', 33, 'api-token', '0641c856617c8f9b4709a15895c419d799ff9cf881940446b692e92008af7e8d', '[\"*\"]', '2025-11-11 19:23:27', NULL, '2025-11-11 19:23:10', '2025-11-11 19:23:27'),
(162, 'App\\Models\\SchoolUser', 33, 'api-token', 'bfa78c8fe2d54222554803802962ec88fe50584f67589318fa2e5d1e512f4f05', '[\"*\"]', '2025-11-11 19:24:21', NULL, '2025-11-11 19:24:18', '2025-11-11 19:24:21'),
(163, 'App\\Models\\SchoolUser', 33, 'api-token', '60d95898388979be163c6fbb859eedeb9a0281e75b57361f140be9cd1e83909b', '[\"*\"]', '2025-11-11 19:24:55', NULL, '2025-11-11 19:24:52', '2025-11-11 19:24:55'),
(164, 'App\\Models\\SchoolUser', 33, 'api-token', '65b54ba6b1ca0e0ae5d2e68895f63c309db7db4d2037ccdeb8fdcb4dfd6468f9', '[\"*\"]', '2025-11-11 19:30:54', NULL, '2025-11-11 19:30:49', '2025-11-11 19:30:54'),
(165, 'App\\Models\\SchoolUser', 33, 'api-token', '05c00daa0710b0a07658b847f06a47e9a52855d543d4faeebff277643179db90', '[\"*\"]', '2025-11-11 19:33:10', NULL, '2025-11-11 19:32:02', '2025-11-11 19:33:10'),
(166, 'App\\Models\\SchoolUser', 33, 'api-token', 'faeb75d6977c5db35a03fcc0657d2247c2e072a7d25638db10f59aadb3f653ed', '[\"*\"]', '2025-11-11 19:34:05', NULL, '2025-11-11 19:34:01', '2025-11-11 19:34:05'),
(167, 'App\\Models\\SchoolUser', 29, 'api-token', '9f7468c1abe7fa33727228e29add89eb27c53ebe9537392ee13659e54969ec78', '[\"*\"]', NULL, NULL, '2025-11-11 20:12:11', '2025-11-11 20:12:11'),
(168, 'App\\Models\\SchoolUser', 29, 'api-token', '4ea29ec48c9c8ea51a456fa224d0e4f6a26a6874ce7e2903e77550adef729972', '[\"*\"]', '2025-11-11 20:16:46', NULL, '2025-11-11 20:13:03', '2025-11-11 20:16:46'),
(169, 'App\\Models\\SchoolUser', 33, 'api-token', 'a3f82b6457bf218d22a8a8bd62ae5dd54637136ec8da7bb53b3dd198e2a0a436', '[\"*\"]', '2025-11-11 20:24:45', NULL, '2025-11-11 20:23:09', '2025-11-11 20:24:45'),
(170, 'App\\Models\\SchoolUser', 33, 'api-token', '194e6231d137da9b6b59eacb391df37ca767f1954c9782c72ae761ab5715a583', '[\"*\"]', NULL, NULL, '2025-11-11 20:50:46', '2025-11-11 20:50:46'),
(171, 'App\\Models\\SchoolUser', 34, 'api-token', 'f33a2c4bc1458a555e4f711615f33e98a863889ea6f2e31b908691e4a470a11a', '[\"*\"]', '2025-11-11 20:52:24', NULL, '2025-11-11 20:52:20', '2025-11-11 20:52:24'),
(172, 'App\\Models\\SchoolUser', 34, 'api-token', '8387c437d4aa709f9ba288a78db894cb8fab58f5cdddda8e9af836202e5b8f4c', '[\"*\"]', '2025-11-11 20:52:56', NULL, '2025-11-11 20:52:49', '2025-11-11 20:52:56'),
(173, 'App\\Models\\SchoolUser', 33, 'api-token', '4bc6239566534a276f01a4f2d9af2e5efbc7a3b58dbe9bc9781c94cd6eb8f19e', '[\"*\"]', '2025-11-11 20:53:18', NULL, '2025-11-11 20:53:06', '2025-11-11 20:53:18'),
(174, 'App\\Models\\SchoolUser', 33, 'api-token', '4ed5992ec31da9355c4916d903cc8b1025b5647200519a2a648cd6cb04351e76', '[\"*\"]', '2025-11-11 20:54:21', NULL, '2025-11-11 20:54:17', '2025-11-11 20:54:21'),
(175, 'App\\Models\\SchoolUser', 34, 'api-token', 'c5dcc69b26dd1b9d764073b6d071e94810a67a2f6f9ae59e069c73e5b134b812', '[\"*\"]', '2025-11-11 20:56:11', NULL, '2025-11-11 20:56:07', '2025-11-11 20:56:11'),
(176, 'App\\Models\\SchoolUser', 33, 'api-token', '67a7758cba2bab6ce4413cccdc2aabdb5558c8445b52913f57da95434de81647', '[\"*\"]', '2025-11-11 21:02:18', NULL, '2025-11-11 21:02:13', '2025-11-11 21:02:18'),
(177, 'App\\Models\\SchoolUser', 36, 'api-token', '0fbef962b9c6ed317a894c024da18f3e56da5c8f20cc8e5f8bd89c268f1db662', '[\"*\"]', '2025-11-11 21:07:28', NULL, '2025-11-11 21:07:09', '2025-11-11 21:07:28'),
(178, 'App\\Models\\SchoolUser', 36, 'api-token', 'b06faf083ac72391620568831d6959d8f6bd24d6a49a47643691a40f182b6243', '[\"*\"]', '2025-11-11 21:09:05', NULL, '2025-11-11 21:09:01', '2025-11-11 21:09:05'),
(179, 'App\\Models\\SchoolUser', 36, 'api-token', 'a58bb0b45bf711c0ed8139cbf6bad9a7d730a2ecb53eccaaa506d9eec76edf22', '[\"*\"]', '2025-11-11 21:09:24', NULL, '2025-11-11 21:09:20', '2025-11-11 21:09:24'),
(180, 'App\\Models\\SchoolUser', 33, 'api-token', 'a5a2d312786b7b11b103e9616f4aab28ebf0aac31a7ad53978fe561991819375', '[\"*\"]', '2025-11-11 21:57:50', NULL, '2025-11-11 21:29:11', '2025-11-11 21:57:50'),
(181, 'App\\Models\\SchoolUser', 33, 'api-token', 'a4ed326e909f7b314cd64a78b99e0a095877c0c555ad61e00dd8d943c027d913', '[\"*\"]', '2025-11-11 21:40:33', NULL, '2025-11-11 21:40:29', '2025-11-11 21:40:33'),
(182, 'App\\Models\\SchoolUser', 33, 'api-token', 'd2776a01a438de7661489484bf62ddf46ea53680ea7cbc227f203d3176327970', '[\"*\"]', NULL, NULL, '2025-11-11 21:41:22', '2025-11-11 21:41:22'),
(183, 'App\\Models\\SchoolUser', 33, 'api-token', '3d0eb8f21b024c3f6a1d9a6ae1e39c8b34aeea34dfc1c29694b4c4fb67b7982b', '[\"*\"]', '2025-11-11 21:42:18', NULL, '2025-11-11 21:42:14', '2025-11-11 21:42:18'),
(184, 'App\\Models\\SchoolUser', 34, 'api-token', 'f9fd05731023f7778ff71e4562aaddc44ced5207ba9a311e9002500597921020', '[\"*\"]', '2025-11-11 23:24:18', NULL, '2025-11-11 23:24:13', '2025-11-11 23:24:18'),
(185, 'App\\Models\\SchoolUser', 34, 'api-token', '4a2a5773bde09f3a4b34d1825f91d26eac15a1bcac8c2c90f24a06ba06bfd0df', '[\"*\"]', '2025-11-11 23:25:10', NULL, '2025-11-11 23:25:07', '2025-11-11 23:25:10'),
(186, 'App\\Models\\SchoolUser', 34, 'api-token', '3a1fe89453a4f1bb5af2917a00eb11e9b5b0d7f7971b9cb94b3d3e66d9b470f9', '[\"*\"]', '2025-11-11 23:26:18', NULL, '2025-11-11 23:26:17', '2025-11-11 23:26:18'),
(187, 'App\\Models\\SchoolUser', 34, 'api-token', 'd66c2d6f012d6713f21d10fb4be9e70e0511d11b0db5d64015319c0eabda0f8f', '[\"*\"]', '2025-11-11 23:34:23', NULL, '2025-11-11 23:34:21', '2025-11-11 23:34:23'),
(188, 'App\\Models\\SchoolUser', 34, 'api-token', '8a9fa8114cf1399e264ecadf91e12b341fca4619d926117751de9c9b637ec5cf', '[\"*\"]', '2025-11-11 23:36:29', NULL, '2025-11-11 23:36:26', '2025-11-11 23:36:29'),
(189, 'App\\Models\\SchoolUser', 34, 'api-token', '29cb733801031eeae4b8d0463a079bbb1e889c74b6fc756d3700027cb3db1fd3', '[\"*\"]', '2025-11-11 23:37:31', NULL, '2025-11-11 23:37:29', '2025-11-11 23:37:31'),
(190, 'App\\Models\\SchoolUser', 34, 'api-token', '4f6bcc78d561ef48290a44b6929b0ea073ff495ed0afdbc03d3f99117cd1db4f', '[\"*\"]', '2025-11-11 23:38:42', NULL, '2025-11-11 23:38:39', '2025-11-11 23:38:42'),
(191, 'App\\Models\\SchoolUser', 29, 'api-token', '1da85a5d2d6741a98180c5656c9d1b610301f7f170e28e0ffdfc9437c503046b', '[\"*\"]', '2025-11-12 03:05:46', NULL, '2025-11-12 03:04:08', '2025-11-12 03:05:46'),
(192, 'App\\Models\\SchoolUser', 34, 'api-token', '9cd962c3bab37d405c8bacf3c167966cb58d6d889c5239721085bbbe01c1cf3d', '[\"*\"]', '2025-11-12 03:20:07', NULL, '2025-11-12 03:20:03', '2025-11-12 03:20:07'),
(193, 'App\\Models\\SchoolUser', 34, 'api-token', 'd1ffe156f32861a1083aa46d36ddac6db8cf3d340331ec4b6115904683ec944b', '[\"*\"]', '2025-11-12 03:20:53', NULL, '2025-11-12 03:20:50', '2025-11-12 03:20:53'),
(194, 'App\\Models\\SchoolUser', 33, 'api-token', '5cae98e2e8398ed327a92c72a803b863cd67a55e75441911967e46802b9a3df3', '[\"*\"]', '2025-11-12 14:33:30', NULL, '2025-11-12 14:22:21', '2025-11-12 14:33:30'),
(195, 'App\\Models\\SchoolUser', 33, 'api-token', '2d94e921d4cbf2415bcfb02e828581cda8cb3c5e864fdcf154c97877d91ae2d1', '[\"*\"]', '2025-11-12 15:30:22', NULL, '2025-11-12 15:26:34', '2025-11-12 15:30:22'),
(196, 'App\\Models\\SchoolUser', 33, 'api-token', '6ae699968fb988268da034a425b38523ceafb9c6343f64588df34de425b80100', '[\"*\"]', '2025-11-12 15:34:51', NULL, '2025-11-12 15:32:21', '2025-11-12 15:34:51'),
(197, 'App\\Models\\SchoolUser', 33, 'api-token', 'f74f443e27fae43e6cebccfe164c8d0f3e1eb0d6c775c9036a0f18602bcc312b', '[\"*\"]', '2025-11-12 15:35:37', NULL, '2025-11-12 15:35:35', '2025-11-12 15:35:37'),
(198, 'App\\Models\\SchoolUser', 33, 'api-token', '8c16bd3a61a81ba04938f51c1b688d5a3e6ec54044b4c2f40c939cc929645d75', '[\"*\"]', '2025-11-12 15:44:53', NULL, '2025-11-12 15:44:52', '2025-11-12 15:44:53'),
(199, 'App\\Models\\SchoolUser', 34, 'api-token', 'd2e16decbd7c6d6f5e1673f64fa61e01fbf046e4a5728c7378773446ae2c8e66', '[\"*\"]', '2025-11-12 15:48:12', NULL, '2025-11-12 15:47:24', '2025-11-12 15:48:12'),
(200, 'App\\Models\\SchoolUser', 34, 'api-token', '8fed718335d8b9d73e480f3c36d34d79c29eecd4d35cf7beb49b2a62d12c53e1', '[\"*\"]', '2025-11-12 15:49:17', NULL, '2025-11-12 15:48:42', '2025-11-12 15:49:17'),
(201, 'App\\Models\\SchoolUser', 33, 'api-token', '3c37c0742721708e3c3e2c562e52198877abd1e38e5213da7661b11c115b3a22', '[\"*\"]', '2025-11-12 15:52:18', NULL, '2025-11-12 15:52:09', '2025-11-12 15:52:18'),
(202, 'App\\Models\\SchoolUser', 33, 'api-token', 'e014c874d821b689f1ec561a7519184c34223e3747f0c2d30fc59f2898679b5c', '[\"*\"]', '2025-11-12 16:14:37', NULL, '2025-11-12 16:14:34', '2025-11-12 16:14:37'),
(203, 'App\\Models\\SchoolUser', 33, 'api-token', 'ace90a56ed40698cf660a42934c5f6377abe3ebdc7a9d54d6b1928a8d9133a00', '[\"*\"]', '2025-11-12 16:21:39', NULL, '2025-11-12 16:15:57', '2025-11-12 16:21:39'),
(204, 'App\\Models\\SchoolUser', 33, 'api-token', 'ac7719a408e4b492ddeda13e341d02dde613bc922ca2876397b83614ed8478a4', '[\"*\"]', '2025-11-12 17:46:56', NULL, '2025-11-12 17:44:36', '2025-11-12 17:46:56'),
(205, 'App\\Models\\SchoolUser', 33, 'api-token', '8bd9aaf625346a89d028b89be2ddbc5dbb89c6790939f88c9ce983500c4db3c0', '[\"*\"]', '2025-11-12 17:52:22', NULL, '2025-11-12 17:49:56', '2025-11-12 17:52:22'),
(206, 'App\\Models\\SchoolUser', 33, 'api-token', 'd2b529aeae3a7b08d5c5b4bbf263b86f19d99fb812bc6c8d32036d71864e3795', '[\"*\"]', '2025-11-12 17:52:54', NULL, '2025-11-12 17:52:50', '2025-11-12 17:52:54'),
(207, 'App\\Models\\SchoolUser', 33, 'api-token', '34d06f331d67f185c0622c72db3bfa91a1f30c45f79596ff57c117a3bce71c1d', '[\"*\"]', '2025-11-12 17:59:45', NULL, '2025-11-12 17:56:37', '2025-11-12 17:59:45'),
(208, 'App\\Models\\SchoolUser', 33, 'api-token', 'fcdc45060cf61d8b9ec3de52e12b0d89ad43b6747adbaa5d6ec97afbdedae916', '[\"*\"]', '2025-11-12 18:02:43', NULL, '2025-11-12 18:01:13', '2025-11-12 18:02:43'),
(209, 'App\\Models\\SchoolUser', 33, 'api-token', '1864a51de581d26fd4f05556acca96edeeafe7df4f65e45a3642d424164566fa', '[\"*\"]', '2025-11-12 18:08:32', NULL, '2025-11-12 18:06:58', '2025-11-12 18:08:32'),
(210, 'App\\Models\\SchoolUser', 33, 'api-token', 'e9597039ed7b43d8bb5bfdaac327856d4e78089d4f706850b2fd9d7dbc2de3e0', '[\"*\"]', '2025-11-12 18:23:42', NULL, '2025-11-12 18:15:50', '2025-11-12 18:23:42'),
(211, 'App\\Models\\SchoolUser', 33, 'api-token', 'd80249a393fe20aeb6b03319a856bcb12e585b0bf098667e3ae1201dc403c8c7', '[\"*\"]', '2025-11-12 18:29:47', NULL, '2025-11-12 18:25:10', '2025-11-12 18:29:47'),
(212, 'App\\Models\\SchoolUser', 33, 'api-token', '2af1065dc94a5ade992b7341659ab5876ba35ac5aa719dbd978d597d2abd2c9c', '[\"*\"]', '2025-11-12 18:31:31', NULL, '2025-11-12 18:30:58', '2025-11-12 18:31:31'),
(213, 'App\\Models\\SchoolUser', 33, 'api-token', '2fb757c218a537f4c4c095b40277c5957fbadbab298f048e6944b12ef23b332f', '[\"*\"]', '2025-11-12 18:32:57', NULL, '2025-11-12 18:32:22', '2025-11-12 18:32:57'),
(214, 'App\\Models\\SchoolUser', 29, 'api-token', '323fd09fefb1ea3c7077c72ec878e93039b3d78808409bc86207291886da818c', '[\"*\"]', '2025-11-12 19:36:03', NULL, '2025-11-12 19:32:47', '2025-11-12 19:36:03'),
(215, 'App\\Models\\SchoolUser', 33, 'api-token', '72100cd43ecc89c0cbebb0b7330fb9085260716a206ebcef46b166eda679b052', '[\"*\"]', '2025-11-12 21:04:50', NULL, '2025-11-12 21:04:47', '2025-11-12 21:04:50'),
(216, 'App\\Models\\SchoolUser', 33, 'api-token', '1a3adb38dc6f2bb377f478b73c54e82e9405b3d3da475019da770affdf5f9ae5', '[\"*\"]', NULL, NULL, '2025-11-12 21:04:47', '2025-11-12 21:04:47'),
(217, 'App\\Models\\SchoolUser', 33, 'api-token', '7ddbfcd69aafd370fc6df5e911d2ab412dfc4caa1dbe1d6848be52a057e685f0', '[\"*\"]', NULL, NULL, '2025-11-12 21:04:47', '2025-11-12 21:04:47'),
(218, 'App\\Models\\SchoolUser', 33, 'api-token', 'a2b66c1cf626eb4fa2a364e6205ef7c36d97dbf4e9ef73152e31dae6c76f5cb3', '[\"*\"]', NULL, NULL, '2025-11-12 21:04:47', '2025-11-12 21:04:47'),
(219, 'App\\Models\\SchoolUser', 33, 'api-token', 'a37b70af2b8ef9d4c7159dce8ce05ac3e54ceca5c2e51112955a1e7655fb76e3', '[\"*\"]', NULL, NULL, '2025-11-12 21:04:47', '2025-11-12 21:04:47'),
(220, 'App\\Models\\SchoolUser', 33, 'api-token', 'a9383271a0df9b7e53a514b46a4ff6572e091e79569afc08c84f37882dd84963', '[\"*\"]', NULL, NULL, '2025-11-12 21:04:47', '2025-11-12 21:04:47'),
(221, 'App\\Models\\SchoolUser', 33, 'api-token', '0e49cd87d87b028b828c4223d96c07d546390731ac4ef15295a16ccc52252778', '[\"*\"]', NULL, NULL, '2025-11-12 21:04:49', '2025-11-12 21:04:49'),
(222, 'App\\Models\\SchoolUser', 33, 'api-token', '6e5dd73a61f10de4630257cca2014cb6f5e43bee085623faf5ed891f05084c41', '[\"*\"]', '2025-11-12 21:14:31', NULL, '2025-11-12 21:04:50', '2025-11-12 21:14:31'),
(223, 'App\\Models\\SchoolUser', 29, 'api-token', 'c1bc4ceafa6d6bba44da954a3a0900acbd9ddbbe06464a22e13a199d7ef89e80', '[\"*\"]', '2025-11-12 21:09:29', NULL, '2025-11-12 21:08:39', '2025-11-12 21:09:29'),
(224, 'App\\Models\\SchoolUser', 33, 'api-token', '1c8293d5871d88cd67b2f4c3250e0f37b90a01dcfcfcca841057660638229d4c', '[\"*\"]', '2025-11-12 21:16:40', NULL, '2025-11-12 21:16:28', '2025-11-12 21:16:40'),
(225, 'App\\Models\\SchoolUser', 33, 'api-token', 'f619520b57e15f36e71bbc901b57a353af89bdd163012da9d6585c9d80101c69', '[\"*\"]', '2025-11-12 21:35:13', NULL, '2025-11-12 21:28:36', '2025-11-12 21:35:13'),
(226, 'App\\Models\\SchoolUser', 33, 'api-token', '54789e0a55126e2bfa4ae1e67972cf712ef38545dd6ba78335cc6f9ad39220f0', '[\"*\"]', '2025-11-13 01:41:20', NULL, '2025-11-13 01:41:14', '2025-11-13 01:41:20'),
(227, 'App\\Models\\SchoolUser', 33, 'api-token', '560972358921a8dbfbef14cd0a38fcabde56df045cb282daa109a6f47f0a2df7', '[\"*\"]', NULL, NULL, '2025-11-13 01:48:03', '2025-11-13 01:48:03'),
(228, 'App\\Models\\SchoolUser', 33, 'api-token', 'd0636ac475c77651196e60df857cff3a4faa42d02f5a734abc4d0be6cce87620', '[\"*\"]', '2025-11-13 01:49:01', NULL, '2025-11-13 01:48:59', '2025-11-13 01:49:01'),
(229, 'App\\Models\\SchoolUser', 33, 'api-token', '85b6eb295e004a76ab2c35798bed3856bdf9d700d8ffb1a14caa9e23479582fd', '[\"*\"]', '2025-11-13 02:24:30', NULL, '2025-11-13 02:20:46', '2025-11-13 02:24:30'),
(230, 'App\\Models\\SchoolUser', 34, 'api-token', '2bdbbf47cc0d207932b67e5e3d175c0b0fc37d3ce03af0e442e06d6e6b53de33', '[\"*\"]', '2025-11-13 02:26:21', NULL, '2025-11-13 02:26:19', '2025-11-13 02:26:21'),
(231, 'App\\Models\\SchoolUser', 34, 'api-token', 'd7964a32f8b60d61eb14662596913d26f118ac5ba9bb47071343fd0b72348017', '[\"*\"]', '2025-11-13 03:23:13', NULL, '2025-11-13 03:23:10', '2025-11-13 03:23:13'),
(232, 'App\\Models\\SchoolUser', 33, 'api-token', 'a2fcb30fafe325de73f79b1bd26157ce2d650e4438459e468453c04f3b2cdd62', '[\"*\"]', '2025-11-13 04:20:53', NULL, '2025-11-13 04:15:58', '2025-11-13 04:20:53');

-- --------------------------------------------------------

--
-- Table structure for table `personal_types`
--

CREATE TABLE `personal_types` (
  `id` bigint NOT NULL,
  `personal_type_name` varchar(255) COLLATE utf8mb4_croatian_ci NOT NULL,
  `personal_type_category` varchar(255) COLLATE utf8mb4_croatian_ci NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_croatian_ci;

--
-- Dumping data for table `personal_types`
--

INSERT INTO `personal_types` (`id`, `personal_type_name`, `personal_type_category`, `created_at`, `updated_at`) VALUES
(1, 'စည်းကမ်းရိုသေမှု', 'စာရိတ္တဗလ', '2025-08-29 17:56:02', '2025-08-29 17:56:02'),
(2, 'ဇွဲ(ဝီရိယ+စိတ်ဝင်စားမှု)', 'စာရိတ္တဗလ', '2025-08-29 17:56:47', '2025-08-29 17:56:47'),
(3, 'ကျန်းမာမှု့', 'ကာယဗလ', '2025-08-29 17:57:09', '2025-08-29 17:57:09'),
(4, 'ပေါင်းသင်းဆက်ဆံမှု့', 'မိတ္တဗလ', '2025-08-29 17:57:38', '2025-08-29 17:57:38'),
(5, 'တာဝန်သိမှု့', 'စာရိတ္တဗလ', '2025-08-29 17:59:36', '2025-08-29 17:59:36'),
(6, 'ကိုယ်ကျင့်တရား', 'စာရိတ္တဗလ', '2025-08-29 17:59:48', '2025-08-29 17:59:48'),
(7, 'ကိုယ်ခန္ဓာဖွံ့ဖြိုးမှု့', 'ကာယဗလ', '2025-08-29 18:00:33', '2025-08-29 18:00:49'),
(8, 'လူမှူ့ရေးလုပ်ငန်းများ', 'မိတ္တဗလ', '2025-08-29 18:01:50', '2025-08-29 18:01:50');

-- --------------------------------------------------------

--
-- Table structure for table `promotions`
--

CREATE TABLE `promotions` (
  `id` bigint UNSIGNED NOT NULL,
  `student_id` int UNSIGNED NOT NULL,
  `class_id` int UNSIGNED NOT NULL,
  `section_id` int UNSIGNED NOT NULL,
  `session_id` int UNSIGNED NOT NULL,
  `id_card_number` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `promotions`
--

INSERT INTO `promotions` (`id`, `student_id`, `class_id`, `section_id`, `session_id`, `id_card_number`, `created_at`, `updated_at`) VALUES
(38, 43, 11, 1, 1, '0130', '2025-07-06 11:47:38', '2025-08-14 21:53:15'),
(40, 45, 12, 1, 1, '0082', '2025-07-06 12:22:35', '2025-08-14 19:22:40'),
(41, 46, 12, 1, 1, '0020', '2025-07-06 12:24:35', '2025-08-14 19:27:09'),
(43, 48, 12, 1, 1, '0215', '2025-07-06 12:31:41', '2025-08-14 19:33:07'),
(44, 49, 12, 1, 1, 'G12-006', '2025-07-06 12:35:07', '2025-08-14 19:34:58'),
(45, 50, 12, 1, 1, '0050', '2025-07-06 12:37:33', '2025-08-14 19:37:11'),
(48, 53, 12, 1, 1, '0122', '2025-07-06 12:45:33', '2025-08-14 19:41:30'),
(49, 54, 12, 1, 1, '0105', '2025-07-06 12:48:04', '2025-08-14 19:43:11'),
(50, 55, 10, 1, 1, '0104', '2025-07-06 14:34:54', '2025-08-03 20:28:40'),
(52, 65, 12, 1, 1, 'G12-001', '2025-08-13 15:10:31', '2025-08-13 15:10:31'),
(54, 68, 6, 1, 1, '0300', '2025-08-13 19:08:07', '2025-08-13 19:08:07'),
(55, 69, 6, 1, 1, '0302', '2025-08-13 19:12:09', '2025-08-13 19:12:09'),
(56, 70, 6, 1, 1, '0303', '2025-08-13 19:18:59', '2025-08-13 19:18:59'),
(57, 71, 6, 1, 1, '0305', '2025-08-13 19:30:34', '2025-08-13 19:30:34'),
(58, 72, 6, 1, 1, '0306', '2025-08-13 19:33:20', '2025-08-13 19:33:20'),
(59, 73, 7, 1, 1, '0235', '2025-08-13 19:45:34', '2025-08-13 19:45:34'),
(60, 74, 7, 1, 1, '0236', '2025-08-13 19:50:42', '2025-08-13 19:50:42'),
(61, 75, 7, 1, 1, '0237', '2025-08-13 19:53:52', '2025-08-13 19:53:52'),
(62, 76, 7, 1, 1, '0238', '2025-08-13 19:57:46', '2025-08-13 19:57:46'),
(63, 77, 7, 1, 1, '0309', '2025-08-13 20:00:53', '2025-08-13 20:00:53'),
(64, 78, 7, 1, 1, '0219', '2025-08-13 20:03:43', '2025-08-13 20:03:43'),
(65, 79, 7, 1, 1, '0299', '2025-08-13 20:18:24', '2025-08-13 20:18:24'),
(66, 80, 7, 1, 1, '0310', '2025-08-13 20:21:39', '2025-08-13 20:21:39'),
(67, 81, 7, 1, 1, '0296', '2025-08-13 20:24:56', '2025-08-13 20:24:56'),
(68, 82, 7, 1, 1, '0311', '2025-08-13 20:28:47', '2025-08-13 20:28:47'),
(69, 83, 7, 1, 1, '3728', '2025-08-13 20:32:26', '2025-08-13 20:32:26'),
(70, 84, 8, 1, 1, '0099', '2025-08-13 20:57:33', '2025-08-13 20:57:33'),
(71, 85, 8, 1, 1, '0107', '2025-08-13 21:00:20', '2025-08-13 21:00:20'),
(72, 86, 8, 1, 1, '0135', '2025-08-13 21:03:06', '2025-08-13 21:03:06'),
(73, 87, 8, 1, 1, '0227', '2025-08-13 21:08:08', '2025-08-13 21:08:08'),
(74, 88, 8, 1, 1, '0213', '2025-08-13 21:11:20', '2025-08-13 21:11:20'),
(75, 89, 8, 1, 1, '0239', '2025-08-13 21:18:22', '2025-08-13 21:18:22'),
(76, 90, 8, 1, 1, '0240', '2025-08-13 21:21:17', '2025-08-13 21:21:17'),
(77, 91, 8, 1, 1, '0313', '2025-08-13 21:33:12', '2025-08-13 21:33:12'),
(78, 92, 8, 1, 1, '0108', '2025-08-13 21:38:21', '2025-08-13 21:38:21'),
(79, 93, 8, 1, 1, '0114', '2025-08-13 21:40:50', '2025-08-13 21:40:50'),
(80, 94, 8, 1, 1, '0179', '2025-08-13 21:43:09', '2025-08-13 21:43:09'),
(81, 95, 8, 1, 1, '0210', '2025-08-13 21:45:08', '2025-08-13 21:45:08'),
(82, 96, 8, 1, 1, '0312', '2025-08-13 21:48:19', '2025-08-13 21:48:19'),
(83, 97, 10, 1, 1, '0111', '2025-08-14 14:06:57', '2025-09-02 21:51:24'),
(84, 98, 10, 1, 1, '0123', '2025-08-14 14:13:00', '2025-08-14 14:13:00'),
(85, 99, 10, 1, 1, '0221', '2025-08-14 14:20:34', '2025-08-14 14:24:42'),
(86, 100, 10, 1, 1, '0222', '2025-08-14 14:24:00', '2025-08-14 14:24:00'),
(87, 101, 10, 1, 1, '0103', '2025-08-14 14:34:59', '2025-08-14 14:34:59'),
(88, 102, 10, 1, 1, '0119', '2025-08-14 14:38:12', '2025-08-14 14:38:12'),
(89, 103, 10, 1, 1, '0245', '2025-08-14 14:42:27', '2025-08-14 14:42:27'),
(90, 104, 10, 1, 1, '0195', '2025-08-14 14:47:43', '2025-08-14 14:47:43'),
(91, 105, 10, 1, 1, '0291', '2025-08-14 18:49:08', '2025-08-14 18:49:08'),
(92, 106, 11, 1, 1, '0251', '2025-08-14 18:58:28', '2025-08-14 18:58:28'),
(93, 107, 11, 1, 1, '0297', '2025-08-14 19:04:27', '2025-08-14 19:04:27'),
(94, 108, 11, 1, 1, '0032', '2025-08-14 19:08:05', '2025-08-14 19:08:05'),
(95, 109, 11, 1, 1, '0126', '2025-08-14 19:11:14', '2025-08-14 19:11:14'),
(96, 110, 11, 1, 1, '0315', '2025-08-14 19:14:16', '2025-08-14 19:14:16'),
(97, 111, 12, 1, 1, '0001', '2025-08-14 19:46:44', '2025-08-14 19:46:44'),
(98, 112, 12, 1, 1, '0055', '2025-08-14 19:50:00', '2025-08-14 21:38:10'),
(99, 113, 12, 1, 1, '0093', '2025-08-14 20:00:37', '2025-08-14 20:00:37'),
(100, 114, 12, 1, 1, '0144', '2025-08-14 20:52:18', '2025-08-14 20:52:18'),
(101, 115, 12, 1, 1, '0197', '2025-08-14 20:58:21', '2025-08-14 20:58:21'),
(102, 116, 12, 1, 1, '0314', '2025-08-14 21:03:29', '2025-08-14 21:03:29');

-- --------------------------------------------------------

--
-- Table structure for table `quarly_cprs`
--

CREATE TABLE `quarly_cprs` (
  `id` bigint NOT NULL,
  `class_id` bigint UNSIGNED NOT NULL,
  `student_id` bigint UNSIGNED NOT NULL,
  `chapter_end_type_id` bigint NOT NULL,
  `course_id` bigint UNSIGNED NOT NULL,
  `grade` char(1) COLLATE utf8mb4_croatian_ci NOT NULL,
  `overall_grade_average` char(1) COLLATE utf8mb4_croatian_ci DEFAULT NULL,
  `notes` text COLLATE utf8mb4_croatian_ci,
  `teacher_id` bigint UNSIGNED NOT NULL,
  `class_teacher_signature` text COLLATE utf8mb4_croatian_ci,
  `session_id` bigint UNSIGNED NOT NULL,
  `guardian_name` text COLLATE utf8mb4_croatian_ci,
  `total_attendance_percentage` float DEFAULT '0',
  `headmaster_signature` text COLLATE utf8mb4_croatian_ci,
  `created_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  `marks` int DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_croatian_ci;

-- --------------------------------------------------------

--
-- Table structure for table `regions_states`
--

CREATE TABLE `regions_states` (
  `id` bigint UNSIGNED NOT NULL,
  `region_state_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `order_no` int NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `regions_states`
--

INSERT INTO `regions_states` (`id`, `region_state_name`, `order_no`, `created_at`, `updated_at`) VALUES
(3, 'ရန်ကုန်တိုင်း‌ဒေသကြီး', 13, '2025-06-16 01:42:08', '2025-06-16 01:42:08'),
(4, 'ပဲခူးတိုင်းဒေသကြီး', 7, '2025-06-16 01:42:08', NULL),
(5, 'မန္တလေးတိုင်း‌‌ဒေသကြီး', 9, '2025-06-16 01:42:08', NULL),
(6, 'ရှမ်းပြည်နယ် (တောင်ပိုင်း)', 12, '2025-06-16 01:42:08', '2026-01-12 05:31:38'),
(7, 'ဧရာဝတီတိုင်း‌ဒေသကြီး', 14, '2025-06-16 01:42:08', NULL),
(8, 'ကချင်ပြည်နယ်', 1, '2025-06-16 01:42:08', NULL),
(9, 'ချင်းပြည်နယ်', 4, '2025-11-26 12:56:07', NULL),
(10, 'ကယားပြည်နယ်', 2, '2025-11-26 12:56:48', NULL),
(11, 'ကရင်ပြည်နယ်', 3, '2025-11-26 12:56:46', NULL),
(12, 'မွန်ပြည်နယ်', 10, '2025-11-26 12:56:43', NULL),
(13, 'ရခိုင်ပြည်နယ်', 11, '2025-11-26 12:56:40', NULL),
(14, 'မကွေးတိုင်းဒေသကြီး', 8, '2025-11-26 12:56:37', NULL),
(15, 'နေပြည်တော် ပြည်ထောင်စုနယ်မြေ', 6, '2025-11-26 12:56:32', NULL),
(16, 'စစ်ကိုင်းတိုင်းဒေသကြီး', 5, '2025-11-26 12:56:26', NULL),
(18, 'ရှမ်းပြည်နယ် (မြောက်ပိုင်း)', 15, '2026-01-12 05:32:32', '2026-01-12 05:33:26'),
(19, 'တနင်္သာရီတိုင်းဒေသကြီး', 16, '2026-01-12 05:52:45', '2026-01-12 05:52:45');

-- --------------------------------------------------------

--
-- Table structure for table `roles`
--

CREATE TABLE `roles` (
  `id` bigint UNSIGNED NOT NULL,
  `name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `guard_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `roles`
--

INSERT INTO `roles` (`id`, `name`, `guard_name`, `created_at`, `updated_at`) VALUES
(1, 'Admin', 'Web', NULL, NULL),
(2, 'Student', 'Web', NULL, NULL),
(3, 'Teacher', 'Web', NULL, NULL),
(4, 'Staff', 'Web', NULL, NULL);

-- --------------------------------------------------------

--
-- Table structure for table `role_has_permissions`
--

CREATE TABLE `role_has_permissions` (
  `permission_id` bigint UNSIGNED NOT NULL,
  `role_id` bigint UNSIGNED NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `room_asset_header`
--

CREATE TABLE `room_asset_header` (
  `id` bigint UNSIGNED NOT NULL,
  `asset_header_name` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `class_id` bigint UNSIGNED DEFAULT NULL,
  `section_id` bigint UNSIGNED DEFAULT NULL,
  `voucher_image_path` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `remarks` text COLLATE utf8mb4_unicode_ci,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `room_asset_header`
--

INSERT INTO `room_asset_header` (`id`, `asset_header_name`, `class_id`, `section_id`, `voucher_image_path`, `remarks`, `created_at`, `updated_at`) VALUES
(8, 'G6 Assets', 6, 1, NULL, 'all assets that are related g6 class', '2025-07-10 01:16:24', '2025-07-14 01:42:32'),
(9, 'G7-Assets', 7, 1, NULL, 'assets for Grade-7', '2025-07-11 02:11:22', '2025-07-11 02:11:22'),
(10, 'Printer', NULL, 1, NULL, 'For Admin', '2025-08-11 23:52:37', '2025-08-11 23:52:37');

-- --------------------------------------------------------

--
-- Table structure for table `room_asset_items`
--

CREATE TABLE `room_asset_items` (
  `id` bigint UNSIGNED NOT NULL,
  `room_asset_header_id` bigint UNSIGNED NOT NULL,
  `asset_id` int NOT NULL,
  `number_of_count` int NOT NULL,
  `asset_cost` decimal(18,2) NOT NULL,
  `remarks` text COLLATE utf8mb4_unicode_ci,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL,
  `purchased_date` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `asset_status` text COLLATE utf8mb4_unicode_ci
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `room_asset_items`
--

INSERT INTO `room_asset_items` (`id`, `room_asset_header_id`, `asset_id`, `number_of_count`, `asset_cost`, `remarks`, `created_at`, `updated_at`, `purchased_date`, `asset_status`) VALUES
(15, 9, 5, 1, 5000.00, NULL, '2025-07-11 02:11:22', '2025-07-11 02:11:22', '2025-07-10 11:00:00', 'New'),
(16, 9, 15, 1, 50000.00, NULL, '2025-07-11 02:11:22', '2025-07-11 02:11:22', '2025-06-30 11:00:00', 'New'),
(17, 9, 17, 1, 5000.00, NULL, '2025-07-11 02:11:22', '2025-07-11 02:11:22', '2025-06-30 11:00:00', 'Used'),
(18, 8, 10, 3, 3000000.00, NULL, '2025-07-14 01:42:32', '2025-07-14 01:42:32', '2025-07-09 11:00:00', 'New'),
(19, 10, 8, 1, 1200000.00, 'For Admin Use', '2025-08-11 23:52:37', '2025-08-11 23:52:37', '2025-08-11 11:00:00', 'New');

-- --------------------------------------------------------

--
-- Table structure for table `routines`
--

CREATE TABLE `routines` (
  `id` bigint UNSIGNED NOT NULL,
  `start` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `end` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `weekday` int NOT NULL,
  `class_id` int UNSIGNED NOT NULL,
  `section_id` int UNSIGNED NOT NULL,
  `course_id` int UNSIGNED NOT NULL,
  `session_id` int UNSIGNED NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL,
  `teacher_id` int DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `routines`
--

INSERT INTO `routines` (`id`, `start`, `end`, `weekday`, `class_id`, `section_id`, `course_id`, `session_id`, `created_at`, `updated_at`, `teacher_id`) VALUES
(25, '09:00', '10:00', 1, 8, 1, 21, 1, '2025-08-13 22:09:09', '2025-08-13 22:09:09', 56),
(26, '10:00', '11:00', 2, 6, 1, 6, 1, '2025-08-13 22:10:33', '2025-08-13 22:10:33', 67),
(27, '09:00', '10:00', 1, 12, 1, 48, 1, '2025-08-29 17:19:05', '2025-08-29 17:19:05', 134),
(28, '09:54', '10:54', 1, 6, 1, 11, 1, '2025-09-09 13:54:24', '2025-09-09 13:54:24', 126);

-- --------------------------------------------------------

--
-- Table structure for table `school_assets`
--

CREATE TABLE `school_assets` (
  `id` bigint UNSIGNED NOT NULL,
  `asset_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `asset_type` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `school_assets`
--

INSERT INTO `school_assets` (`id`, `asset_name`, `asset_type`, `created_at`, `updated_at`) VALUES
(4, 'Chair', 'စာသင်ခန်းသုံး', '2025-06-18 21:52:38', '2025-07-07 16:12:45'),
(5, 'Wall-Clock', 'တိုင်ကပ်နာရီ', '2025-06-18 21:54:36', '2025-07-11 02:16:26'),
(6, 'Computer (Desktop)', 'Electronic', '2025-07-07 16:09:04', '2025-07-07 16:09:16'),
(7, 'Computer (Laptop)', 'Electronic', '2025-07-07 16:09:31', '2025-07-07 16:09:31'),
(8, 'Printer & Copier', 'Electronic', '2025-07-07 16:09:48', '2025-07-07 16:10:19'),
(9, 'Phone', 'Electronic', '2025-07-07 16:10:10', '2025-07-07 16:10:10'),
(10, 'Air-Con', 'Electronic', '2025-07-07 16:11:06', '2025-07-07 16:11:06'),
(11, 'Refrigerator', 'Electronic', '2025-07-07 16:11:54', '2025-07-07 16:11:54'),
(13, 'Table-Clock', 'စားပွဲတင်နာရီ', '2025-07-07 16:14:12', '2025-07-11 02:15:52'),
(14, 'Table (MEETING-ROOM USAGE)', 'အစည်းအဝေးခန်းသုံး', '2025-07-07 16:14:43', '2025-07-11 02:13:26'),
(15, 'Table (CLASS-ROOM USAGE)', 'စာသင်ခန်းသုံး', '2025-07-07 16:14:57', '2025-07-11 02:13:34'),
(16, 'Projector', 'Electronic', '2025-07-07 16:15:12', '2025-07-07 16:15:12'),
(17, 'White Board', 'စာသင်ခန်းသုံး', '2025-07-07 16:15:41', '2025-07-07 16:15:41');

-- --------------------------------------------------------

--
-- Table structure for table `school_classes`
--

CREATE TABLE `school_classes` (
  `id` bigint UNSIGNED NOT NULL,
  `class_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `session_id` int UNSIGNED NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL,
  `class_fees` decimal(18,2) DEFAULT '0.00',
  `class_fees_type` text COLLATE utf8mb4_unicode_ci,
  `class_fees_due_day` varchar(20) COLLATE utf8mb4_unicode_ci DEFAULT 'end_of_month'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `school_classes`
--

INSERT INTO `school_classes` (`id`, `class_name`, `session_id`, `created_at`, `updated_at`, `class_fees`, `class_fees_type`, `class_fees_due_day`) VALUES
(6, 'Grade-6', 1, '2025-06-30 19:13:56', '2025-08-13 14:54:59', 150000.00, 'Monthly', 'end_of_month'),
(7, 'Grade-7', 1, '2025-07-11 01:19:23', '2025-07-11 01:19:23', 120000.00, 'Monthly', 'end_of_month'),
(8, 'Grade-8', 1, '2025-07-11 01:39:12', '2025-07-11 01:39:12', 180000.00, 'Monthly', 'end_of_month'),
(9, 'Grade-9', 1, '2025-07-11 01:50:00', '2025-07-11 01:50:00', 180000.00, 'Monthly', 'end_of_month'),
(10, 'Grade-10', 1, '2025-07-11 01:47:00', '2025-07-11 01:47:00', 180000.00, 'Monthly', 'end_of_month'),
(11, 'Grade-11', 1, '2025-07-11 01:47:14', '2025-07-11 01:47:14', 180000.00, 'Monthly', 'end_of_month'),
(12, 'Grade-12', 1, '2025-07-11 01:17:17', '2025-08-13 00:17:51', 180000.00, 'Monthly', 'end_of_month');

-- --------------------------------------------------------

--
-- Table structure for table `school_fees_payments`
--

CREATE TABLE `school_fees_payments` (
  `id` bigint UNSIGNED NOT NULL,
  `student_id` bigint UNSIGNED NOT NULL,
  `amount` decimal(10,2) NOT NULL,
  `payment_date` date NOT NULL,
  `payment_method` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `reference_no` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `remarks` text COLLATE utf8mb4_unicode_ci,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL,
  `fees_status` text COLLATE utf8mb4_unicode_ci NOT NULL,
  `event_image_url` text COLLATE utf8mb4_unicode_ci,
  `section_id` bigint UNSIGNED NOT NULL,
  `class_id` bigint UNSIGNED NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `school_infos`
--

CREATE TABLE `school_infos` (
  `id` bigint NOT NULL,
  `school_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `school_level` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `contact_phone_no` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `contact_email` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `is_approved` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT '0',
  `city_id` bigint UNSIGNED DEFAULT NULL,
  `township_id` bigint UNSIGNED NOT NULL,
  `address_detail` text COLLATE utf8mb4_unicode_ci NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL,
  `regions_state_id` bigint NOT NULL,
  `school_organization` varchar(255) CHARACTER SET utf8mb3 COLLATE utf8mb3_general_ci NOT NULL,
  `distinct_id` bigint UNSIGNED NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `school_infos`
--

INSERT INTO `school_infos` (`id`, `school_name`, `school_level`, `contact_phone_no`, `contact_email`, `is_approved`, `city_id`, `township_id`, `address_detail`, `created_at`, `updated_at`, `regions_state_id`, `school_organization`, `distinct_id`) VALUES
(72, 'အထက(၁)မြဝတီ', NULL, NULL, NULL, '1', NULL, 74, '-', '2026-01-12 09:07:43', '2026-01-12 09:07:43', 11, 'ကိုယ်ထူကိုယ်ထ', 43),
(73, 'အထက(ခွဲ)ကော့ဝါလဲ', NULL, NULL, NULL, '1', NULL, 75, '-', '2026-01-12 09:08:44', '2026-01-12 09:08:44', 11, 'ကိုယ်ထူကိုယ်ထ', 44),
(74, 'အထက(၂)', NULL, NULL, NULL, '1', NULL, 76, '-', '2026-01-12 09:14:46', '2026-01-12 09:14:46', 9, 'တိုင်းဒေသကြီးအစိုးရ', 45),
(75, 'အထက(၂)', NULL, NULL, NULL, '1', NULL, 77, '-', '2026-01-12 09:26:48', '2026-01-20 01:47:52', 9, 'တိုင်းဒေသကြီးအစိုးရ', 70),
(76, 'အထက(ခွဲ)အလက(၆)', NULL, NULL, NULL, '1', NULL, 77, '-', '2026-01-12 09:27:44', '2026-01-20 01:47:38', 9, 'တိုင်းဒေသကြီးအစိုးရ', 70),
(77, 'အထက(ခွဲ)အလက(၆)', NULL, NULL, NULL, '1', NULL, 78, '-', '2026-01-14 05:35:14', '2026-01-14 05:35:14', 9, 'တိုင်းဒေသကြီးအစိုးရ', 70),
(78, 'အထက(ခွဲ)တီးတိန်', NULL, NULL, NULL, '1', NULL, 78, '-', '2026-01-14 05:35:46', '2026-01-14 05:35:46', 9, 'တိုင်းဒေသကြီးအစိုးရ', 70),
(79, 'မူလွန်(ကျွန်းရွာလမ်း)', NULL, NULL, NULL, '1', NULL, 79, '-', '2026-01-14 05:36:07', '2026-01-14 05:36:07', 12, 'ဦးစီးဌာန', 47),
(80, 'ပညာပါရမီတောရ  ပရိယတ္တိစာသင်တိုက်', NULL, NULL, NULL, '1', NULL, 80, '-', '2026-01-14 05:36:28', '2026-01-14 05:36:38', 12, 'ဦးစီးဌာန', 48),
(81, 'မူလွန်ရွာဦး', NULL, NULL, NULL, '1', NULL, 80, '-', '2026-01-14 05:37:07', '2026-01-20 00:12:55', 12, 'ကိုယ်ထူကိုယ်ထ', 48),
(82, 'နောင်မွန်', NULL, NULL, NULL, '1', NULL, 81, '-', '2026-01-14 05:37:32', '2026-01-14 05:37:32', 6, 'ကိုယ်ထူကိုယ်ထ', 49),
(83, 'ဖာလိုင် (မိုင်းပျဥ်း)', NULL, NULL, NULL, '1', NULL, 83, '-', '2026-01-14 05:37:58', '2026-01-14 05:37:58', 6, 'ကိုယ်ထူကိုယ်ထ', 49),
(84, 'နောင်တောင်း သီလရှင်ကျောင်း', NULL, NULL, NULL, '1', NULL, 83, '-', '2026-01-14 05:38:41', '2026-01-14 05:38:41', 6, 'ကိုယ်ထူကိုယ်ထ', 49),
(85, 'ထုန့်မောဝ်ပရဟိတ', NULL, NULL, NULL, '1', NULL, 84, '-', '2026-01-14 05:39:03', '2026-01-14 05:39:03', 18, 'ကိုယ်ထူကိုယ်ထ', 50),
(86, 'အထက(၂)', NULL, NULL, NULL, '1', NULL, 85, '-', '2026-01-14 05:39:27', '2026-01-14 05:39:27', 16, 'တိုင်းဒေသကြီးအစိုးရ', 51),
(87, 'အထက(၅)', NULL, NULL, NULL, '1', NULL, 85, '-', '2026-01-14 05:39:53', '2026-01-14 05:39:53', 16, 'တိုင်းဒေသကြီးအစိုးရ', 51),
(88, 'အထက(၈)', NULL, NULL, NULL, '1', NULL, 85, '-', '2026-01-14 05:40:14', '2026-01-14 05:40:14', 16, 'တိုင်းဒေသကြီးအစိုးရ', 51),
(89, 'အထက(၆)', NULL, NULL, NULL, '1', NULL, 85, '-', '2026-01-14 05:40:42', '2026-01-14 05:40:42', 16, 'တိုင်းဒေသကြီးအစိုးရ', 51),
(90, 'အလက(၃)', NULL, NULL, NULL, '1', NULL, 85, '-', '2026-01-14 05:41:16', '2026-01-14 05:41:16', 16, 'တိုင်းဒေသကြီးအစိုးရ', 51),
(91, 'အထက(ခွဲ)အလက(၆)', NULL, NULL, NULL, '1', NULL, 85, '-', '2026-01-14 05:41:38', '2026-01-14 05:41:38', 16, 'တိုင်းဒေသကြီးအစိုးရ', 51),
(92, 'မူလွန်(၁၀)', NULL, NULL, NULL, '1', NULL, 85, '-', '2026-01-14 05:42:03', '2026-01-14 05:42:03', 16, 'တိုင်းဒေသကြီးအစိုးရ', 51),
(93, 'အထက(ခွဲ)အလက(၅)', NULL, NULL, NULL, '1', NULL, 85, '-', '2026-01-14 05:42:25', '2026-01-14 05:42:25', 16, 'တိုင်းဒေသကြီးအစိုးရ', 51),
(94, 'အထက(၃)ရေဝန်းကျောင်း', NULL, NULL, NULL, '1', NULL, 86, '-', '2026-01-14 05:42:53', '2026-01-14 05:42:53', 16, 'တိုင်းဒေသကြီးအစိုးရ', 52),
(95, 'အထက(၁)စစ်ကိုင်း', NULL, NULL, NULL, '1', NULL, 87, '-', '2026-01-14 05:43:18', '2026-01-14 05:43:18', 16, 'တိုင်းဒေသကြီးအစိုးရ', 53),
(96, 'ရွှေဘို', NULL, NULL, NULL, '1', NULL, 88, '-', '2026-01-14 05:43:56', '2026-01-14 05:43:56', 16, 'တိုင်းဒေသကြီးအစိုးရ', 54),
(97, 'အထက(၁)မုံရွာ', NULL, NULL, NULL, '1', NULL, 89, '-', '2026-01-14 05:44:21', '2026-01-14 05:44:21', 16, 'တိုင်းဒေသကြီးအစိုးရ', 55),
(98, 'အထက(၁)အလုံ', NULL, NULL, NULL, '1', NULL, 89, '-', '2026-01-14 05:44:45', '2026-01-14 05:44:45', 16, 'တိုင်းဒေသကြီးအစိုးရ', 55),
(99, 'မိခင်နှင့်ကလေးစောင့်ရှောက်ရေးအသင်းပိုင်ရုံး', NULL, NULL, NULL, '1', NULL, 89, '-', '2026-01-14 05:45:13', '2026-01-20 00:18:48', 16, 'တိုင်းဒေသကြီးအစိုးရ', 55),
(100, 'အထက(ခွဲ)အလက(၆)', NULL, NULL, NULL, '1', NULL, 90, '-', '2026-01-14 05:45:44', '2026-01-14 05:45:44', 16, 'တိုင်းဒေသကြီးအစိုးရ', 56),
(101, 'အလက(၉)ဘုရားကိုင်', NULL, NULL, NULL, '1', NULL, 91, '-', '2026-01-14 05:46:12', '2026-01-14 05:46:12', 19, 'တိုင်းဒေသကြီးအစိုးရ', 57),
(102, 'အထက(၂)ထားဝယ်', NULL, NULL, NULL, '1', NULL, 92, '-', '2026-01-14 05:46:37', '2026-01-14 05:46:37', 19, 'တိုင်းဒေသကြီးအစိုးရ', 58),
(103, 'အထက(၃)ထားဝယ်', NULL, NULL, NULL, '1', NULL, 92, '-', '2026-01-14 05:47:06', '2026-01-14 05:47:06', 19, 'တိုင်းဒေသကြီးအစိုးရ', 58),
(104, 'ဘက. စင်္ကြန်တောင်', NULL, NULL, NULL, '1', NULL, 93, '-', '2026-01-14 05:48:06', '2026-01-20 00:19:22', 4, 'ကိုယ်ထူကိုယ်ထ', 59),
(105, 'အေးမြချမ်းသာဘုန်းကြီးကျောင်း', NULL, NULL, NULL, '1', NULL, 94, '-', '2026-01-14 05:58:03', '2026-01-20 00:57:30', 14, 'ဦးစီးဌာန', 60),
(106, 'ရွှေသိမ်တော်စခန်း (၁)', NULL, NULL, NULL, '1', NULL, 95, '-', '2026-01-14 05:58:30', '2026-01-14 05:58:30', 14, 'ဦးစီးဌာန', 60),
(107, 'ရွှေသိမ်တော်စခန်း (၂)', NULL, NULL, NULL, '1', NULL, 95, '-', '2026-01-14 05:59:09', '2026-01-14 05:59:09', 14, 'ဦးစီးဌာန', 60),
(108, 'မဟာဂန္ဓာရုံ', NULL, NULL, NULL, '1', NULL, 96, '-', '2026-01-14 05:59:53', '2026-01-14 05:59:53', 5, 'ကိုယ်ထူကိုယ်ထ', 61),
(109, 'ဘက(၁၅)', NULL, NULL, NULL, '1', NULL, 96, '-', '2026-01-14 06:00:24', '2026-01-14 06:00:24', 5, 'ကိုယ်ထူကိုယ်ထ', 61),
(110, 'အလက (၂၆)', NULL, NULL, NULL, '1', NULL, 96, '-', '2026-01-14 06:00:48', '2026-01-14 06:00:48', 5, 'ကိုယ်ထူကိုယ်ထ', 61),
(111, 'ဇေယျာသီရိသီလရှင်ကျောင်း', NULL, NULL, NULL, '1', NULL, 109, '-', '2026-01-14 06:01:21', '2026-01-20 01:44:01', 5, 'ဦးစီးဌာန', 72),
(112, 'မတ္တရာတိုက်သစ်', NULL, NULL, NULL, '1', NULL, 109, '-', '2026-01-14 06:01:48', '2026-01-20 01:37:33', 5, 'ကိုယ်ထူကိုယ်ထ', 72),
(113, 'သာမဏေကျော်တောရ', NULL, NULL, NULL, '1', NULL, 99, '-', '2026-01-14 06:02:19', '2026-01-20 01:23:50', 5, 'ကိုယ်ထူကိုယ်ထ', 72),
(114, 'အထက(၅)', NULL, NULL, NULL, '1', NULL, 100, '-', '2026-01-14 06:02:51', '2026-01-14 06:02:51', 3, 'ဦးစီးဌာန', 64),
(115, 'မူလွန်ဗဟိုစခန်း', NULL, NULL, NULL, '1', NULL, 101, '-', '2026-01-14 06:03:11', '2026-01-19 23:50:44', 3, 'ဦးစီးဌာန', 65),
(116, '၉၆၉(နှစ်ဖက်လှ)', NULL, NULL, NULL, '1', NULL, 102, '-', '2026-01-14 06:03:35', '2026-01-14 06:03:35', 3, 'ကိုယ်ထူကိုယ်ထ', 65),
(117, 'မဟာသုမနရာမ', NULL, NULL, NULL, '1', NULL, 103, '-', '2026-01-14 06:03:58', '2026-01-14 06:03:58', 3, 'ဦးစီးဌာန', 66),
(118, 'အမက(၃)', NULL, NULL, NULL, '1', NULL, 103, '-', '2026-01-14 06:04:20', '2026-01-14 06:04:20', 3, 'ဦးစီးဌာန', 66),
(119, 'ဇေတဝန်', NULL, NULL, NULL, '1', NULL, 105, '-', '2026-01-14 06:04:39', '2026-01-14 06:04:39', 3, 'ကိုယ်ထူကိုယ်ထ', 67),
(120, 'ဇေတဝန်၊ အလက(၄)', NULL, NULL, NULL, '1', NULL, 105, '-', '2026-01-14 06:04:58', '2026-01-14 06:04:58', 3, 'ကိုယ်ထူကိုယ်ထ', 67),
(121, 'ထခွဲအလက(၇)ဒဂုံတောင်', NULL, NULL, NULL, '1', NULL, 106, '-', '2026-01-14 06:05:22', '2026-01-14 06:05:22', 3, 'ကိုယ်ထူကိုယ်ထ', 68),
(122, 'ရေကြည်(ဘက)', NULL, NULL, NULL, '1', NULL, 107, '-', '2026-01-14 06:05:44', '2026-01-14 06:05:44', 7, 'ဦးစီးဌာန', 69),
(123, 'ဓမ္မဗိမာန်(ဘက)', NULL, NULL, NULL, '1', NULL, 107, '-', '2026-01-14 06:06:06', '2026-01-14 06:06:06', 7, 'ဦးစီးဌာန', 69),
(124, 'မြစ်ကွေ့(ဘက)', NULL, NULL, NULL, '1', NULL, 107, '-', '2026-01-14 06:06:34', '2026-01-14 06:06:34', 7, 'ဦးစီးဌာန', 69),
(125, 'အင်းမကျွန်းဦး(ဘက)', NULL, NULL, NULL, '1', NULL, 107, '-', '2026-01-14 06:06:59', '2026-01-14 06:06:59', 7, 'ဦးစီးဌာန', 69),
(126, 'ထ(ခွဲ)တီးတိန်', NULL, NULL, NULL, '1', NULL, 78, '-', '2026-01-19 10:14:57', '2026-01-19 10:14:57', 9, 'တိုင်းဒေသကြီးအစိုးရ', 71),
(127, 'မရှိ', NULL, NULL, NULL, '1', NULL, 88, '-', '2026-01-20 00:06:04', '2026-01-20 00:06:04', 16, 'တိုင်းဒေသကြီးအစိုးရ', 54),
(128, 'ထ-၈', NULL, NULL, NULL, '1', NULL, 85, '-', '2026-01-20 00:06:56', '2026-01-20 00:06:56', 16, 'တိုင်းဒေသကြီးအစိုးရ', 51),
(129, 'ဘက (၁၅)', NULL, NULL, NULL, '1', NULL, 96, '-', '2026-01-20 00:10:53', '2026-01-20 00:10:53', 5, 'ကိုယ်ထူကိုယ်ထ', 61),
(130, 'ထ(ခွဲ)ကော့ဝါလဲ', NULL, NULL, NULL, '1', NULL, 101, '-', '2026-01-20 00:46:46', '2026-01-20 00:46:46', 3, 'ကိုယ်ထူကိုယ်ထ', 65),
(131, 'အထက(ခွဲ)အလက(၆)', NULL, NULL, NULL, '1', NULL, 85, '-', '2026-01-20 01:04:29', '2026-01-20 01:04:29', 16, 'တိုင်းဒေသကြီးအစိုးရ', 51),
(132, 'အထက(ခွဲ)အလက(၆)', NULL, NULL, NULL, '1', NULL, 77, '-', '2026-01-20 01:05:00', '2026-01-20 01:05:00', 9, 'တိုင်းဒေသကြီးအစိုးရ', 70),
(133, 'အထက(ခွဲ)အလက(၆)', NULL, NULL, NULL, '1', NULL, 78, '-', '2026-01-20 01:05:38', '2026-01-20 01:05:38', 9, 'တိုင်းဒေသကြီးအစိုးရ', 71),
(134, 'အထက(၂)', NULL, NULL, NULL, '1', NULL, 76, '-', '2026-01-20 01:12:53', '2026-01-20 01:12:53', 9, 'တိုင်းဒေသကြီးအစိုးရ', 45);

-- --------------------------------------------------------

--
-- Table structure for table `school_sessions`
--

CREATE TABLE `school_sessions` (
  `id` bigint UNSIGNED NOT NULL,
  `session_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `school_sessions`
--

INSERT INTO `school_sessions` (`id`, `session_name`, `created_at`, `updated_at`) VALUES
(1, '2024-2025', '2025-06-12 03:46:00', '2025-06-12 03:46:00');

-- --------------------------------------------------------

--
-- Table structure for table `school_users`
--

CREATE TABLE `school_users` (
  `id` bigint NOT NULL,
  `school_info_id` bigint NOT NULL,
  `email` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `password` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `otp` char(6) COLLATE utf8mb4_unicode_ci NOT NULL,
  `expired_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL,
  `is_remember_me` tinyint DEFAULT '0',
  `signin_attempts` int DEFAULT '0',
  `is_locked` bit(1) DEFAULT b'0',
  `is_signin_active` bit(1) DEFAULT b'0'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `sections`
--

CREATE TABLE `sections` (
  `id` bigint UNSIGNED NOT NULL,
  `section_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `room_no` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `class_id` int UNSIGNED NOT NULL,
  `session_id` int UNSIGNED NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `sections`
--

INSERT INTO `sections` (`id`, `section_name`, `room_no`, `class_id`, `session_id`, `created_at`, `updated_at`) VALUES
(1, '-', '-', 6, 1, '2025-07-09 22:36:55', '2025-07-09 22:36:55'),
(8, '-', '-', 7, 1, '2025-07-11 01:54:42', '2025-07-11 01:54:42'),
(9, '-', '-', 8, 1, '2025-07-11 01:54:50', '2025-07-11 01:54:50'),
(10, '-', '-', 9, 1, '2025-07-11 01:55:25', '2025-07-11 01:55:25'),
(11, '-', '-', 10, 1, '2025-07-11 01:55:32', '2025-07-11 01:55:32'),
(12, '-', '-', 11, 1, '2025-07-11 01:55:38', '2025-07-11 01:55:38'),
(13, '-', '-', 12, 1, '2025-07-11 01:56:34', '2025-07-11 01:56:34');

-- --------------------------------------------------------

--
-- Table structure for table `semesters`
--

CREATE TABLE `semesters` (
  `id` bigint UNSIGNED NOT NULL,
  `semester_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `start_date` date NOT NULL,
  `end_date` date NOT NULL,
  `session_id` int UNSIGNED NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `semesters`
--

INSERT INTO `semesters` (`id`, `semester_name`, `start_date`, `end_date`, `session_id`, `created_at`, `updated_at`) VALUES
(1, '2025-2026 ပညာသင်နှစ်', '2025-06-01', '2025-08-31', 1, '2025-06-12 03:46:35', '2025-06-12 03:46:35');

-- --------------------------------------------------------

--
-- Table structure for table `sessions`
--

CREATE TABLE `sessions` (
  `id` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `user_id` bigint UNSIGNED DEFAULT NULL,
  `ip_address` varchar(45) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `user_agent` text COLLATE utf8mb4_unicode_ci,
  `payload` longtext COLLATE utf8mb4_unicode_ci NOT NULL,
  `last_activity` int NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `sessions`
--

INSERT INTO `sessions` (`id`, `user_id`, `ip_address`, `user_agent`, `payload`, `last_activity`) VALUES
('7uGSHEHKXLxTu3zVcoIcb385amLHsgOZRcHmAXPE', NULL, '127.0.0.1', 'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Herd/1.20.2 Chrome/120.0.6099.291 Electron/28.2.5 Safari/537.36', 'YTo0OntzOjY6Il90b2tlbiI7czo0MDoib3ZjcHVoTExWTWtSUGk0VWlNMEhHcll3Q2ozZTFSRFNLT1pYMkNpVyI7czo2OiJsb2NhbGUiO3M6MjoiZW4iO3M6OToiX3ByZXZpb3VzIjthOjE6e3M6MzoidXJsIjtzOjMwOiJodHRwOi8vc2ltcy50ZXN0Lz9oZXJkPXByZXZpZXciO31zOjY6Il9mbGFzaCI7YToyOntzOjM6Im9sZCI7YTowOnt9czozOiJuZXciO2E6MDp7fX19', 1763354552),
('xA9yr83kWJOvTNZmPEUltIjIQ3jJ0m5ZjaJl8naB', NULL, '127.0.0.1', 'Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/142.0.0.0 Safari/537.36', 'YTo1OntzOjY6Il90b2tlbiI7czo0MDoiSmJwTUpMdFVqaXo1NkwybGxMV2c4Rm9uYUZnbXhQbHVMOGlJNXd3NSI7czozOiJ1cmwiO2E6MTp7czo4OiJpbnRlbmRlZCI7czoyMToiaHR0cDovL3NpbXMudGVzdC9ob21lIjt9czo5OiJfcHJldmlvdXMiO2E6MTp7czozOiJ1cmwiO3M6MjI6Imh0dHA6Ly9zaW1zLnRlc3QvbG9naW4iO31zOjY6Il9mbGFzaCI7YToyOntzOjM6Im9sZCI7YTowOnt9czozOiJuZXciO2E6MDp7fX1zOjY6ImxvY2FsZSI7czoyOiJlbiI7fQ==', 1763354735);

-- --------------------------------------------------------

--
-- Table structure for table `students`
--

CREATE TABLE `students` (
  `id` bigint UNSIGNED NOT NULL,
  `student_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `photo` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `nrc` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `level` varchar(10) COLLATE utf8mb4_unicode_ci NOT NULL,
  `dob` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `gender` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `regions_state_id` bigint UNSIGNED NOT NULL,
  `distinct_id` bigint UNSIGNED NOT NULL,
  `township_id` bigint UNSIGNED NOT NULL,
  `school_info_id` bigint NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL,
  `last_attended_school_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `last_attended_school_township` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `last_attended_school_grade` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `last_attended_school_year` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `remark` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `students`
--

INSERT INTO `students` (`id`, `student_name`, `photo`, `nrc`, `level`, `dob`, `gender`, `regions_state_id`, `distinct_id`, `township_id`, `school_info_id`, `created_at`, `updated_at`, `last_attended_school_name`, `last_attended_school_township`, `last_attended_school_grade`, `last_attended_school_year`, `remark`) VALUES
(670, 'မောင်ရဲမာန်ဦး', NULL, '-', 'Level-1', '2013-04-24 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 5', '-', NULL),
(672, 'မောင်ထူးလျှံအောင်', NULL, '-', 'Level-1', '2012-12-08 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 5', '-', NULL),
(673, 'မောင်သော်ဇင်ထွန်း', NULL, '-', 'Level-1', '2011-10-28 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 5', '-', NULL),
(674, 'မောင်စိုးဦး', NULL, '-', 'Level-1', '2012-01-09 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 5', '-', NULL),
(675, 'မောင်အောင်ဆက်ပိုင်', NULL, '-', 'Level-1', '2012-04-01 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 5', '-', NULL),
(676, 'မောင်ကောင်းမြတ်', NULL, '-', 'Level-1', '2012-01-23 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 5', '-', NULL),
(677, 'မောင်အောင်မြင့်မြတ်', NULL, '-', 'Level-1', '2011-01-10 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 5', '-', NULL),
(678, 'မောင်ဇော်မျိုးဟိန်း', NULL, '-', 'Level-1', '2011-08-09 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 5', '-', NULL),
(679, 'မောင်ကောင်းလင်းဖြိုး', NULL, '-', 'Level-1', '2012-09-23 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 5', '-', NULL),
(680, 'မောင်ဟိန်းထက်အောင်', NULL, '-', 'Level-1', '2012-06-08 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 5', '-', NULL),
(681, 'မောင်သူဟန်ဖြိုး', NULL, '-', 'Level-1', '2011-09-02 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 5', '-', NULL),
(682, 'မောင်အောင်မင်းခန့်', NULL, '-', 'Level-1', '2013-04-21 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 5', '-', NULL),
(683, 'မောင်အံမင်းခန့်', NULL, '-', 'Level-1', '2013-04-28 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 5', '-', NULL),
(684, 'မကြယ်စင်လင်း', NULL, '-', 'Level-1', '2013-03-11 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 5', '-', NULL),
(685, 'မရတီလင်း', NULL, '-', 'Level-1', '2013-02-01 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 5', '-', NULL),
(686, 'မဒါဒါလင်း', NULL, '-', 'Level-1', '2012-05-21 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 5', '-', NULL),
(687, 'မသက်သက်လင်း', NULL, '-', 'Level-1', '2013-04-26 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 5', '-', NULL),
(688, 'မအန်ချောချောစံမား', NULL, '-', 'Level-1', '2012-12-28 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 5', '-', NULL),
(689, 'နော်ဖူးပွင့်ဖြူ', NULL, '-', 'Level-1', '2013-07-27 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 5', '-', NULL),
(690, 'နန့်ဇွန်လိုင်မိုး', NULL, '-', 'Level-1', '2013-06-11 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 5', '-', NULL),
(691, 'မအေးမြတ်မွန်', NULL, '-', 'Level-1', '2012-01-14 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 5', '-', NULL),
(692, 'မဟန်မီမီဦး', NULL, '-', 'Level-1', '2013-04-26 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 5', '-', NULL),
(693, 'မသက်ဖူးငုံ', NULL, '-', 'Level-1', '2012-09-22 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 5', '-', NULL),
(694, 'မောင်ပိုင်ထွန်းကျော်', NULL, '-', 'Level-1', '2010-06-06 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 5', '-', NULL),
(695, 'မဂူးဂူး', NULL, '-', 'Level-1', '2010-02-12 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 5', '-', NULL),
(696, 'မအိအိအောင်', NULL, '-', 'Level-1', '2010-01-05 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 5', '-', NULL),
(697, 'မောင်မင်းသူကျော်', NULL, '-', 'Level-1', '2011-02-10 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 6', '-', NULL),
(698, 'မောင်အောင်ချစ်မင်း', NULL, '-', 'Level-1', '2011-06-06 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 7', '-', NULL),
(699, 'မောင်ဖြိုးမင်းဇင်', NULL, '-', 'Level-1', '2010-11-13 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 8', '-', NULL),
(700, 'မောင်ဟိန်းထက်စိုး', NULL, '-', 'Level-1', '2011-03-18 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 9', '-', NULL),
(701, 'မအိသူသူစိုး', NULL, '-', 'Level-1', '2011-06-20 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 10', '-', NULL),
(702, 'မနှင်းမိုးဝေ', NULL, '-', 'Level-1', '2011-02-17 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 11', '-', NULL),
(703, 'မောင်အောင်သူလင်း', NULL, '-', 'Level-1', '2010-07-08 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 12', '-', NULL),
(704, 'မနန်းကလျာဝင်း', NULL, '-', 'Level-1', '2010-02-02 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 13', '-', NULL),
(705, 'မနန်းနန္ဒာဝင်း', NULL, '-', 'Level-1', '2009-07-04 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 14', '-', NULL),
(706, 'မောင်ခန့်ညားဇော်', NULL, '-', 'Level-2', '2011-04-04 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 6', '-', NULL),
(707, 'မောင်အောင်ချစ်မင်း', NULL, '-', 'Level-2', '2013-01-23 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 6', '-', NULL),
(708, 'မောင်ဖြိုးခန့်သာ', NULL, '-', 'Level-2', '2010-10-14 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 6', '-', NULL),
(709, 'မောင်ဇင်မျိုးအောင်', NULL, '-', 'Level-2', '2011-11-29 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 6', '-', NULL),
(710, 'မောင်ဒေးဒေးထူး', NULL, '-', 'Level-2', '2011-07-15 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 6', '-', NULL),
(711, 'မောင်နေဘုန်းသုတ', NULL, '-', 'Level-2', '2010-12-10 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 6', '-', NULL),
(712, 'မနန်းယွန်းသီရိဝင်း', NULL, '-', 'Level-2', '2012-07-11 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 6', '-', NULL),
(713, 'မဆုဝင်းရတီ', NULL, '-', 'Level-2', '2012-03-16 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 6', '-', NULL),
(714, 'မခင်ဘုန်းပြည့်', NULL, '-', 'Level-2', '2011-01-01 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 6', '-', NULL),
(715, 'မဇာဇာ', NULL, '-', 'Level-2', '2011-06-20 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 6', '-', NULL),
(716, 'မခိုင်ခိုင်မွန်', NULL, '-', 'Level-2', '2011-09-04 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 6', '-', NULL),
(717, 'မယမင်းသော်တာ', NULL, '-', 'Level-2', '2011-02-23 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 6', '-', NULL),
(718, 'မောင်လမင်းမောင်', NULL, '-', 'Level-2', '2009-06-15 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 6', '-', NULL),
(719, 'မောင်အောင်စစ်မင်း', NULL, '-', 'Level-2', '2010-02-21 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 09:53:02', '2026-01-19 09:53:02', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 6', '-', NULL),
(720, 'မကြည်ပြာမိုး', NULL, '-', 'Level-2', '2010-05-31 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 6', '-', NULL),
(721, 'မခင်သော်တာဝင်း', NULL, '-', 'Level-2', '2010-04-26 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 6', '-', NULL),
(722, 'မမေဖူးကြာ', NULL, '-', 'Level-2', '2008-10-25 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 6', '-', NULL),
(723, 'မဝိုင်းချစ်', NULL, '-', 'Level-2', '2010-01-08 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 6', '-', NULL),
(724, 'မဇာခြည်အောင်', NULL, '-', 'Level-2', '2009-06-30 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 6', '-', NULL),
(725, 'မောင်အောင်မျိုးဦး', NULL, '-', 'Level-2', '2011-03-27 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 6', '-', NULL),
(726, 'မအိဖြူခိုင်', NULL, '-', 'Level-2', '2011-05-17 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 6', '-', NULL),
(727, 'မမေဇင်ဦး', NULL, '-', 'Level-2', '2011-03-11 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 6', '-', NULL),
(728, 'မောင်ဖြိုးမြင့်မြတ်', NULL, '-', 'Level-3', '2009-10-17 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 7', '-', NULL),
(729, 'မောင်စောစိုးသူဟိန်း', NULL, '-', 'Level-3', '2010-04-08 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 7', '-', NULL),
(730, 'မောင်ဆန်းမင်းဦး', NULL, '-', 'Level-3', '2010-03-23 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 7', '-', NULL),
(731, 'မယုဝတီ', NULL, '-', 'Level-3', '2010-11-30 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 7', '-', NULL),
(732, 'မအိမ့်ပြည့်ပြည့်ဝင်း', NULL, '-', 'Level-3', '2010-12-26 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 7', '-', NULL),
(733, 'မအိမွန်မွန်', NULL, '-', 'Level-3', '2010-08-29 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 7', '-', NULL),
(734, 'မယွန်းဒီဒီစံ', NULL, '-', 'Level-3', '2010-10-20 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 8', '-', NULL),
(735, 'မအိရွှေဇင်', NULL, '-', 'Level-3', '2010-02-06 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 8', '-', NULL),
(736, 'မချမ်းမြေ့သူ', NULL, '-', 'Level-3', '2010-10-18 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 8', '-', NULL),
(737, 'မောင်မြတ်ဖုန်းခန့်', NULL, '-', 'Level-3', '2011-06-16 00:00:00', 'ကျား', 11, 43, 74, 72, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 7', '-', NULL),
(738, 'မနှင်းယမုံဦး', NULL, '-', 'Level-3', '2011-10-01 00:00:00', 'မ', 11, 43, 74, 72, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ချန်ပီယံရွှေ့ပြောင်း\nမြန်မာစာသင်ကျောင်း', 'မြဝတီ', 'Grade 8', '-', NULL),
(739, 'မောင်ပေါင်ခန့်မွမ်း', NULL, '-', 'Level-1', '2009-08-26 00:00:00', 'ကျား', 9, 71, 78, 126, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'အထက(၂)တီးတိန်', 'တီးတိန်', 'G-4(ဟောင်း)', '၂၀၁၉-၂၀၂၀', NULL),
(740, 'မောင်လန့်ရှန်းဇမ်း', NULL, '-', 'Level-1', '2010-04-21 00:00:00', 'ကျား', 9, 71, 78, 126, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'အထက-ဆိုင်းဇန်', 'တီးတိန်', 'G-5', '၂၀၂၂-၂၀၂၃', NULL),
(741, 'မထန်လမ့်ဝုန်', NULL, '-', 'Level-1', '2010-10-18 00:00:00', 'မ', 9, 71, 78, 126, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'အထက-ဆိုင်းဇန်', 'တီးတိန်', 'G-5', '၂၀၂၂-၂၀၂၃', NULL),
(742, 'မကျင်းခေါလ်ကိမ်း', NULL, '-', 'Level-2', '2008-04-02 00:00:00', 'မ', 9, 71, 78, 126, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'အထက(၁)တီးတိန်', 'တီးတိန်', 'G-6', '၂၀၁၉-၂၀၂၀', NULL),
(743, 'မကျိန်နွမ်းငိုင်', NULL, '-', 'Level-3', '2008-09-25 00:00:00', 'မ', 9, 71, 78, 126, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'အထက(၁)တီးတိန်', 'တီးတိန်', 'G-8', '၂၀၂၂-၂၀၂၃', NULL),
(744, 'မောင် စီမွန်ဗန်ဘိခ့်ကျုံး', NULL, '-', 'Level-1', '2011-11-16 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'စိန်ဂျွန်', 'ဟားခါး', 'G-5', '၂၀၂၄ - ၂၀၂၅', NULL),
(745, 'မောင် ဆွီးလျန်ဘွဲ', NULL, '-', 'Level-1', '2012-05-25 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'အမက ရဲကုန်း', 'ဟားခါး', 'G-5', '၂၀၂၄ - ၂၀၂၅', NULL),
(746, 'မောင် ဒေးနီယရ်နန်ဆောန်းလျန်', NULL, '-', 'Level-1', '2011-11-21 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'စိန်ဂျွန်', 'ဟားခါး', 'G-5', '၂၀၂၄ - ၂၀၂၅', NULL),
(747, 'မောင် ဗျက်ဗန်ထာ', NULL, '-', 'Level-1', '2012-05-12 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'အ.ထ.က (၄)', 'ဟားခါး', 'G-5', '၂၀၂၄ - ၂၀၂၅', NULL),
(748, 'မောင်မယ်လ်ခီဇဒဲက်လာလ်လျန်ပဲက်', NULL, '-', 'Level-1', '2011-10-29 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'စိန်ဂျွန်', 'ဟားခါး', 'G-5', '၂၀၂၄ - ၂၀၂၅', NULL),
(749, 'မောင် အာရွန်ဗျက်ထာထောင်း', NULL, '-', 'Level-1', '2012-02-01 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'စိန်ဂျွန်', 'ဟားခါး', 'G-5', '၂၀၂၄ - ၂၀၂၅', NULL),
(750, 'မောင် အာမော့စ်ဗန်အုပ်လျန်', NULL, '-', 'Level-1', '2012-05-26 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'စိန်ဂျွန်', 'ဟားခါး', 'G-5', '၂၀၂၄ - ၂၀၂၅', NULL),
(751, 'မောင် လိုင်ရမ်အုပ်', NULL, '-', 'Level-1', '2011-10-12 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'စိန်ဂျွန်', 'ဟားခါး', 'G-6', '၂၀၂၄ - ၂၀၂၅', NULL),
(752, 'မ ‌အေနီဇဗျက်နှဲမ်း', NULL, '-', 'Level-1', '2012-07-26 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'စိန်ဂျွန်', 'ဟားခါး', 'G-5', '၂၀၂၄ - ၂၀၂၅', NULL),
(753, 'မ ဗေသနိဗန်ဒေါသ့်ပါရ်', NULL, '-', 'Level-1', '2012-01-01 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'စိန်ဂျွန်', 'ဟားခါး', 'G-5', '၂၀၂၄ - ၂၀၂၅', NULL),
(754, 'မ မေရီဗန်ဗျက်ချင်းပါရ်', NULL, '-', 'Level-1', '2012-07-18 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'စိန်ဂျွန်', 'ဟားခါး', 'G-5', '၂၀၂၄ - ၂၀၂၅', NULL),
(755, 'မ ရွှေလဲန်တီာလ်', NULL, '-', 'Level-1', '2011-12-01 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'စိန်ဂျွန်', 'ဟားခါး', 'G-5', '၂၀၂၄ - ၂၀၂၅', NULL),
(756, 'မ အက်စတာငွန်ထာဘောရ်', NULL, '-', 'Level-1', '2012-05-08 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'စိန်ဂျွန်', 'ဟားခါး', 'G-5', '၂၀၂၄ - ၂၀၂၅', NULL),
(757, 'မ အိုမီဂါဒေါသ့်ထာလှေးပါရ်', NULL, '-', 'Level-1', '2012-08-06 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'စိန်ဂျွန်', 'ဟားခါး', 'G-5', '၂၀၂၄ - ၂၀၂၅', NULL),
(758, 'မ ဧလိဇဘတ်ဆုန်ဗန်ပါရ်', NULL, '-', 'Level-1', '2012-06-19 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'စိန်ဂျွန်', 'ဟားခါး', 'G-5', '၂၀၂၄ - ၂၀၂၅', NULL),
(759, 'မောင်ဆိုင်မွန်လျန်ကျုံးအွယ်ထန်း', NULL, '-', 'Level-1', '2013-05-22 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ထ(၁)', 'ဖလမ်း', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(760, 'မောင်ဗျက်ထောင်လျန်', NULL, '-', 'Level-1', '2011-03-29 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ထ(၂)', 'ဟားခါး', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(761, 'မောင်ဇဗျက်ထောင်း', NULL, '-', 'Level-1', '2009-05-05 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ထ(၂)', 'ဟားခါး', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(762, 'မောင်ဘွဲ့နယ်လျန်', NULL, '-', 'Level-1', '2011-10-09 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ထ(၃)', 'ဟားခါး', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(763, 'မောင်ဆိုင်မွန်ကျုံးလှေမန်', NULL, '-', 'Level-1', '2011-09-03 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ထ(၂)', 'ဟားခါး', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(764, 'မောင်ရမ်ထာထောင်း', NULL, '-', 'Level-1', '2012-03-04 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ထ(၂)', 'ဟားခါး', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(765, 'မောင်ဒေါသ့်သင်ကျဲအို', NULL, '-', 'Level-1', '2011-07-20 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ထ(၂)', 'ဟားခါး', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(766, 'မောင်ထောင်လျန်ဗခ့်', NULL, '-', 'Level-1', '2012-01-27 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ထ(၂)', 'ဟားခါး', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(767, 'မောင်ရိုဇဆန်', NULL, '-', 'Level-1', '2012-01-22 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ထ(၄)', 'ဟားခါး', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(769, 'မရေဗက္ကာကြွယ်လိုပါရ်', NULL, '-', 'Level-1', '2009-06-26 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:15:40', '2026-01-19 10:15:40', 'ထ(၂)', 'ဟားခါး', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(770, 'မရွှေနီခိုင်', NULL, '-', 'Level-1', '2012-02-26 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'ထ(၂)', 'ဟားခါး', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(771, 'မတင်ကြည်', NULL, '-', 'Level-1', '2010-04-12 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'ထ(၂)', 'ဟားခါး', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(772, 'မအီယန်ဘောပါရ်', NULL, '-', 'Level-1', '2011-11-04 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'ထ(၂)', 'ဟားခါး', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(773, 'မ‌ဒေါတ်ထနှီယန်း', NULL, '-', 'Level-1', '2011-05-08 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'ထ(၁)', 'ဟားခါး', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(774, 'မလာလ်ထန်ပါရ်', NULL, '-', 'Level-1', '2012-03-27 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'ထ(၁)', 'ဟားခါး', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(775, 'မဗန်ကျဲရ်ချင်း', NULL, '-', 'Level-1', '2011-04-04 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'ထ(၁)', 'ဟားခါး', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(776, 'မနောမီငွန်ထာနှီယာန်', NULL, '-', 'Level-1', '2011-02-10 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'ထ(၁)', 'ဟားခါး', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(777, 'မဘွဲ့တွန်မန်', NULL, '-', 'Level-1', '2011-09-17 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'ထ(၁)', 'ဟားခါး', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(778, 'မမေရီမြင့်', NULL, '-', 'Level-1', '2012-06-23 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'ထ(၂)', 'ဟားခါး', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(779, 'မစီးနီးမီး', NULL, '-', 'Level-1', '2012-06-30 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'ထ(၂)', 'ဟားခါး', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(780, 'မဒေါသ်ထာတီာလ်', NULL, '-', 'Level-1', '2012-03-30 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'ထ(၂)', 'ဟားခါး', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(781, 'မလှေပါရ်', NULL, '-', 'Level-1', '2012-03-26 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'ထ(၂)', 'ဟားခါး', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(782, 'မအက်စတာဗန်ဘွေနွန်', NULL, '-', 'Level-1', '2012-04-16 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'ထ(၂)', 'ဟားခါး', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(783, 'မလီလီပါရ်', NULL, '-', 'Level-1', '2012-12-28 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'ထ(၂)', 'ဟားခါး', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(784, 'မဖါရ်ကျဲန်နှဲမ်း', NULL, '-', 'Level-1', '2012-10-04 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'ဖိုင်(ကပက)', 'ဟားခါး', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(785, 'မလီဒီယာဒေါ့ထာဖမ်း', NULL, '-', 'Level-1', '2011-04-01 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အ.လ.က\nတလန်ဇာရ်', 'ဖလမ်း', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(786, 'မဒေါသ့်ဇလဲန်ဆုန်', NULL, '-', 'Level-1', '2011-05-28 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'ထ(၂)', 'ဟားခါး', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(787, 'မလင်းဝတီထွန်း', NULL, '-', 'Level-1', '2012-01-25 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အ.မ.က\nမုံပြာ', 'လွိုင်ကော်', 'G-5', '၂၀၂၄-၂၀၂၅', NULL),
(788, 'မောင်ဝီလီယမ်ဟတ်လားလ်ဆန်လွယ်', NULL, '-', 'Level-2', '2011-03-24 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'စိန်ဂျွန်', 'ဟားခါး', 'G-6', '၂၀၂၄ - ၂၀၂၅', NULL),
(789, 'မောင် ဂါဘရီအဲလ်ဇိုဘွေးဆန်း', NULL, '-', 'Level-2', '2011-03-25 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'စိန်ဂျွန်', 'ဟားခါး', 'G-6', '၂၀၂၄ - ၂၀၂၅', NULL),
(790, 'မောင် စတာလင်တလွန်နှင်းထန်', NULL, '-', 'Level-2', '2010-11-28 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'စိန်ဂျွန်', 'ဟားခါး', 'G-6', '၂၀၂၄ - ၂၀၂၅', NULL),
(791, 'မောင် ဘွေဟုပ်လျန်', NULL, '-', 'Level-2', '2011-08-31 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အ.ထ.က (၂)', 'ဟားခါး', 'G-6', '၂၀၂၄ - ၂၀၂၅', NULL),
(792, 'မောင် မိုင်ကယ်ဗျက်ထောင်လျန်', NULL, '-', 'Level-2', '2011-03-03 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'စိန်ဂျွန်', 'ဟားခါး', 'G-6', '၂၀၂၄ - ၂၀၂၅', NULL),
(793, 'မောင် ဇဖက်ဗျက်တလိန်', NULL, '-', 'Level-2', '2011-03-29 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'ဧဒင်ဂါဒန်', 'ဟားခါး', 'G-6', '၂၀၂၄ - ၂၀၂၅', NULL),
(794, 'မောင် ငွန်ကျုံကျဲအို', NULL, '-', 'Level-2', '2011-03-11 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'စိန်ဂျွန်', 'ဟားခါး', 'G-6', '၂၀၂၄ - ၂၀၂၅', NULL),
(795, 'မ ရှီဘာဗန်ထာရွှေ', NULL, '-', 'Level-2', '2010-11-20 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'စိန်ဂျွန်', 'ဟားခါး', 'G-6', '၂၀၂၄ - ၂၀၂၅', NULL),
(796, 'မ ဂျူဝဲလ်လာလ်သျှမ်းလဲင်မွှေး', NULL, '-', 'Level-2', '2011-02-06 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'စိန်ဂျွန်', 'ဟားခါး', 'G-6', '၂၀၂၄ - ၂၀၂၅', NULL),
(797, 'မ ဖါရ်လဲင်ဆုန်', NULL, '-', 'Level-2', '2011-05-15 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'ရွှေလင်းယုန်', 'ဟားခါး', 'G-6', '၂၀၂၄ - ၂၀၂၅', NULL),
(798, 'မ မော်နီကာရှန်ချင်းပါရ်', NULL, '-', 'Level-2', '2011-06-24 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'စိန်ဂျွန်', 'ဟားခါး', 'G-6', '၂၀၂၄ - ၂၀၂၅', NULL),
(799, 'မ အေမလီငွန်ထလွဲဇီး', NULL, '-', 'Level-2', '2010-09-06 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'စိန်ဂျွန်', 'ဟားခါး', 'G-6', '၂၀၂၄ - ၂၀၂၅', NULL),
(800, 'မ ခရစ္စတီနာ', NULL, '-', 'Level-2', '2010-12-21 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'စိန်ဂျွန်', 'ဟားခါး', 'G-6', '၂၀၂၄ - ၂၀၂၅', NULL),
(801, 'မ ဒိုင်မွန်ဟွေလဲင်တီာလ်', NULL, '-', 'Level-2', '2011-07-31 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အ.ထ.က (၂)', 'ဟားခါး', 'G-6', '၂၀၂၄ - ၂၀၂၅', NULL),
(802, 'မောင်ရွာလ်လှယ်ကပ်', NULL, '-', 'Level-2', '2011-11-14 00:00:00', 'ကျား', 16, 51, 85, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'Success(ကပက)', 'ကလေးမြို့', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(803, 'မောင်ဗန်ဆွီးလျန်', NULL, '-', 'Level-2', '2010-05-29 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၄)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(804, '‌မောင်ကျင်ရှင်းမတ်ထန်', NULL, '-', 'Level-2', '2010-03-05 00:00:00', 'ကျား', 16, 51, 85, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၃)', 'ကလေးမြို့', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(805, 'မောင်စိုင်းပန်ဖ', NULL, '-', 'Level-2', '2011-05-04 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၁)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(806, 'မောင်မားလ်ဆောမ်တလွန်း', NULL, '-', 'Level-2', '2010-08-17 00:00:00', 'ကျား', 9, 70, 77, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၃)', 'ဖလမ်း', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(807, 'မောင်ဗန်ထာဘိခ့်', NULL, '-', 'Level-2', '2010-08-12 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၂)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(808, 'မောင်ဖ‌ရေဒီဘွေဒေါသ့်ဆန်', NULL, '-', 'Level-2', '2010-05-05 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၂)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(809, 'မောင်နွမ်အုပ်ကျဲအို', NULL, '-', 'Level-2', '2010-09-12 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၂)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(810, 'မောင်ချန်ကျုံဘိခ့်', NULL, '-', 'Level-2', '2010-09-10 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၂)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(811, 'မောင်ကျုံလျန်အုပ်', NULL, '-', 'Level-2', '2010-10-14 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၂)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(812, 'မောင်တွန်ဒုကျဲမ်', NULL, '-', 'Level-2', '2011-04-15 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၂)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(813, 'မောင်ဗစ်ထာဗန်ထာမှုန်', NULL, '-', 'Level-2', '2010-11-13 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၂)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(814, 'မောင်ဒေါ့ရမ်ထန်', NULL, '-', 'Level-2', '2010-05-21 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၂)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(815, 'မောင်တလွန်ရမ်ကျဲအို', NULL, '-', 'Level-2', '2010-08-20 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၂)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(816, 'မောင်လျန်ဇဟုပ်', NULL, '-', 'Level-2', '2010-12-26 00:00:00', 'ကျား', 9, 70, 77, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'မူလွန်(၃)', 'ဖလမ်း', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(817, 'မောင်ဧလိဆာ', NULL, '-', 'Level-2', '2010-12-26 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၂)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(818, 'မောင်လာလ်ဘဲလ်မွမ်း', NULL, '-', 'Level-2', '2010-06-14 00:00:00', 'ကျား', 9, 70, 77, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၂)', 'ဖလမ်း', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(819, 'မောင်ဗျက်ထာကမ်း', NULL, '-', 'Level-2', '2010-01-29 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၄)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(820, 'မောင်ဘွေနှိုက်ကျုံး', NULL, '-', 'Level-2', '2010-07-18 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၁)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(821, 'မောင်လာလ်ရိုတလွန်', NULL, '-', 'Level-2', '2011-10-04 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၁)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(822, 'မောင်ဒေဗစ်ဇလန်းထန်း', NULL, '-', 'Level-2', '2011-07-29 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၁)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(823, 'မောင်အားမော့စ်ထွန်းလင်း', NULL, '-', 'Level-2', '2011-01-01 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၁)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(824, 'မဘွေနှဲမ်းတီာလ်', NULL, '-', 'Level-2', '2010-07-15 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'Vakak(ကပက)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(825, 'မဂျယ်နီသော့ဒ်နိုင်သျှမ်း', NULL, '-', 'Level-2', '2011-08-28 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၁)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(826, 'မဗန်ထရမ်းနှဲမ်', NULL, '-', 'Level-2', '2011-06-10 00:00:00', 'မ', 9, 70, 77, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၄)', 'ဖလမ်း', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(827, 'မနှီယာန်းထစင်ပါရ်', NULL, '-', 'Level-2', '2011-07-06 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'Lai Lun(ကပက)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(828, 'မဖီဒီဗန်နိုက်ရွှေ', NULL, '-', 'Level-2', '2010-11-07 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'မူလွန်(၃)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(829, 'မဟက်ပီးဗျက်လှေမွေး', NULL, '-', 'Level-2', '2010-06-14 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၂)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(830, 'မဟင်နရီရွှေ', NULL, '-', 'Level-2', '2011-03-13 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၂)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(831, 'မသျှန်းထာလှေမွေး', NULL, '-', 'Level-2', '2010-10-27 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၁)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(832, 'မဖရဲစီလာဗျက်လှေခွန်', NULL, '-', 'Level-2', '2010-12-02 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၁)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(833, 'မဖါရ်ထာပါရ်', NULL, '-', 'Level-2', '2011-05-28 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၁)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(834, 'မဂရေစီဆွေနယ်မွေး', NULL, '-', 'Level-2', '2011-02-18 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၁)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(835, 'မငွန်ရင့်ဆွေး', NULL, '-', 'Level-2', '2010-07-27 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၁)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(836, 'မဘွဲ့နယ်ဇိန်း', NULL, '-', 'Level-2', '2010-10-04 00:00:00', 'မ', 9, 70, 77, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၃)', 'ဖလမ်း', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(837, 'မလာလ်ရွက်ဖဲလ်', NULL, '-', 'Level-2', '2011-02-03 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၁)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(838, 'မလှလှအေး', NULL, '-', 'Level-2', '2010-05-01 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၁)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(839, 'မဆွီထာပါရ်', NULL, '-', 'Level-2', '2011-08-21 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၁)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(840, 'မဆုနှဲမ်းကိမ်', NULL, '-', 'Level-2', '2011-10-05 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၁)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(841, 'မနှီယာန်ထာချင်း', NULL, '-', 'Level-2', '2011-02-01 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၂)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(842, 'မတလွန်ဇာပါရ်', NULL, '-', 'Level-2', '2010-06-28 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၁)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(843, 'မထာသင်နှဲမ်း', NULL, '-', 'Level-2', '2010-04-18 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၁)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(844, 'မအက်စတာရွန်ရဲမ်မွေး', NULL, '-', 'Level-2', '2010-02-13 00:00:00', 'မ', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၄)', 'ဟားခါး', 'G-6', '၂၀၂၃-၂၀၂၄', NULL),
(845, 'မောင် လာလ်ကျုံးထန်', NULL, '-', 'Level-3', '2009-08-24 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'ဟာရ်မွန်း', 'ဟားခါး', 'Grade 7', '၂၀၂၄ - ၂၀၂၅', NULL),
(846, 'မောင် ဗန်နယ်တလွန်း', NULL, '-', 'Level-3', '2010-01-26 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အ.ထ.က (၄)', 'ဟားခါး', 'Grade 7', '၂၀၂၄ - ၂၀၂၅', NULL),
(847, 'မောင် အဲန်ဒရူးဘွဲ့ထာထောင်း', NULL, '-', 'Level-3', '2010-06-04 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'စိန်ဂျွန်', 'ဟားခါး', 'Grade 7', '၂၀၂၄ - ၂၀၂၅', NULL),
(848, 'မောင် ဒေးဗစ်ဗန်ထာကျုံး', NULL, '-', 'Level-3', '2009-07-01 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အ.ထ.က (၃)', 'ဟားခါး', 'Grade 7', '၂၀၂၄ - ၂၀၂၅', NULL),
(849, 'မောင်နွံထာဘိခ်', NULL, '-', 'Level-3', '2008-06-08 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၁)', 'ဟားခါး', 'Grade 7', '၂၀၂၄ - ၂၀၂၅', NULL),
(850, 'မောင်ကောလ်ဇမွောင်း', NULL, '-', 'Level-3', '2009-08-08 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၁)', 'ဟားခါး', 'Grade 7', '၂၀၂၄ - ၂၀၂၅', NULL),
(851, 'မောင်ဗန်နယ်မန်း', NULL, '-', 'Level-3', '2010-03-21 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၁)', 'ဟားခါး', 'Grade 7', '၂၀၂၄ - ၂၀၂၅', NULL),
(852, 'မောင်သန်းစိုး', NULL, '-', 'Level-3', '2009-03-28 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၁)', 'ဟားခါး', 'Grade 7', '၂၀၂၄ - ၂၀၂၅', NULL),
(853, 'မောင်သူလင်းထာ', NULL, '-', 'Level-3', '2010-06-06 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၁)', 'ဟားခါး', 'Grade 7', '၂၀၂၄ - ၂၀၂၅', NULL),
(854, 'မောင်ယောရှု', NULL, '-', 'Level-3', '2009-10-17 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၁)', 'ဟားခါး', 'Grade 7', '၂၀၂၄ - ၂၀၂၅', NULL),
(855, 'မောင်ဗန်ထာထန်', NULL, '-', 'Level-3', '2008-03-02 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၁)', 'ဟားခါး', 'Grade 7', '၂၀၂၄ - ၂၀၂၅', NULL),
(856, 'မောင်ရင့်ထာထောင်း', NULL, '-', 'Level-3', '2010-06-01 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၁)', 'ဟားခါး', 'Grade 7', '၂၀၂၄ - ၂၀၂၅', NULL),
(857, 'မောင်ဘွေထာကျဲမ်း', NULL, '-', 'Level-3', '2010-06-14 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၁)', 'ဟားခါး', 'Grade 7', '၂၀၂၄ - ၂၀၂၅', NULL),
(858, 'မောင်စီးဟရဲဆန်', NULL, '-', 'Level-3', '2010-08-27 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၂)', 'ဟားခါး', 'Grade 7', '၂၀၂၄ - ၂၀၂၅', NULL),
(859, 'မောင်ထန်ကျုံးနှင်း', NULL, '-', 'Level-3', '2009-05-08 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၂)', 'ဟားခါး', 'Grade 7', '၂၀၂၄ - ၂၀၂၅', NULL),
(860, 'မောင်ဘွေဒေါသ့်လျန်း', NULL, '-', 'Level-3', '2008-03-15 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၂)', 'ဟားခါး', 'Grade 7', '၂၀၂၄ - ၂၀၂၅', NULL),
(861, 'မောင်ချစ်သူဝေ', NULL, '-', 'Level-3', '2009-04-25 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၂)', 'ဟားခါး', 'Grade 7', '၂၀၂၄ - ၂၀၂၅', NULL),
(862, 'မောင်ရဲမ်ဘွဲလျန်', NULL, '-', 'Level-3', '2009-05-04 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၂)', 'ဟားခါး', 'Grade 7', '၂၀၂၄ - ၂၀၂၅', NULL),
(863, 'မောင်ထောင်စိုးလင်း', NULL, '-', 'Level-3', '2010-04-10 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၂)', 'ဟားခါး', 'Grade 7', '၂၀၂၄ - ၂၀၂၅', NULL),
(864, 'မောင်စံအောင်ကျော်', NULL, '-', 'Level-3', '2008-04-20 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၂)', 'ဟားခါး', 'Grade 7', '၂၀၂၄ - ၂၀၂၅', NULL),
(865, 'မောင်လျန်ဘွေ့ဆန်း', NULL, '-', 'Level-3', '2010-08-02 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၂)', 'ဟားခါး', 'Grade 7', '၂၀၂၄ - ၂၀၂၅', NULL),
(866, 'မောင်ဒုဘိခ်ကျဲမ်းထန်', NULL, '-', 'Level-3', '2008-02-21 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၂)', 'ဟားခါး', 'Grade 7', '၂၀၂၄ - ၂၀၂၅', NULL),
(867, 'မောင်ယောဟန်ဘွေလျန်ထောင်', NULL, '-', 'Level-3', '2010-02-07 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၂)', 'ဟားခါး', 'Grade 7', '၂၀၂၄ - ၂၀၂၅', NULL),
(868, 'မောင်ဗန်ဒုလျန်', NULL, '-', 'Level-3', '2009-07-15 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'အထက(၂)', 'ဟားခါး', 'Grade 7', '၂၀၂၄ - ၂၀၂၅', NULL),
(869, 'မောင်ဗန်စာလောမ်', NULL, '-', 'Level-3', '2009-08-14 00:00:00', 'ကျား', 9, 45, 76, 74, '2026-01-19 10:35:05', '2026-01-19 10:35:05', 'ချင်းကလက်ဆီ', 'ဟားခါး', 'Grade 7', '၂၀၂၄-၂၀၂၅', NULL),
(870, 'မခိုင်ယဉ်ဖြူ', NULL, '-', 'Level-1', '2009-12-07 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:07', '2026-01-20 01:55:07', 'လ(ခွဲ)ကြာပိုင်', 'မုံရွာ', 'Grade-5', '၂၀၁၉-၂၀၂၀', NULL),
(871, 'မနန်းနေခြည်ဦး', NULL, '-', 'Level-1', '2009-09-26 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:07', '2026-01-20 01:55:07', 'လ(ခွဲ)ကြာပိုင်', 'မုံရွာ', 'Grade-5', '၂၀၁၉-၂၀၂၀', NULL),
(872, 'မခိုင်ဇင်သက်', NULL, '-', 'Level-1', '2010-02-01 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:07', '2026-01-20 01:55:07', 'မူလွန်-ရတနာပုံ၂', 'မုံရွာ', 'Grade-5', '၂၀၁၉-၂၀၂၀', NULL),
(873, 'မအိချိုဇင်', NULL, '-', 'Level-1', '2009-12-21 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:07', '2026-01-20 01:55:07', 'ထ-လယ်ဇင်', 'မုံရွာ', 'Grade-5', '၂၀၁၉-၂၀၂၀', NULL),
(874, 'မစုပြည့်ဖြိုး', NULL, '-', 'Level-1', '2010-06-21 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:07', '2026-01-20 01:55:07', 'မူလွန်-ရတနာပုံ၂', 'မုံရွာ', 'Grade-5', '၂၀၁၉-၂၀၂၀', NULL),
(875, 'မသော်တာချမ်းမြေ့', NULL, '-', 'Level-1', '2011-12-11 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:07', '2026-01-20 01:55:07', 'မူလွန်-ရတနာပုံ၂', 'မုံရွာ', 'Grade-5', '၂၀၁၉-၂၀၂၀', NULL),
(876, 'မရွှန်းလဲ့ဝေ', NULL, '-', 'Level-1', '2009-12-23 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:07', '2026-01-20 01:55:07', 'မူလွန်-အင်တိုင်းသာ', 'မုံရွာ', 'Grade-5', '၂၀၁၉-၂၀၂၀', NULL),
(877, 'မဇုန်ဇုန်မိုးဦး', NULL, '-', 'Level-1', '2010-05-30 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:07', '2026-01-20 01:55:07', 'ထ(ခွဲ)အုမ္မ', 'ကနီ', 'Grade-5', '၂၀၁၉-၂၀၂၀', NULL),
(878, 'မဆုရွှန်းဝေ', NULL, '-', 'Level-1', '2010-05-29 00:00:00', 'မ', 16, 55, 89, 98, '2026-01-20 01:55:07', '2026-01-20 01:55:07', 'အမကသစ်ဆိမ့်ပင်', 'မုံရွာ', 'G-5', '၂၀၁၉-၂၀', NULL),
(879, 'မအေးအေးမွန်', NULL, '-', 'Level-1', '2009-08-23 00:00:00', 'မ', 16, 55, 89, 98, '2026-01-20 01:55:07', '2026-01-20 01:55:07', 'အမကကန်ကြီး', 'မုံရွာ', 'G-5', '၂၀၁၉-၂၀', NULL),
(880, 'မဇာနည်နွယ်', NULL, '-', 'Level-1', '2010-02-03 00:00:00', 'မ', 16, 55, 89, 98, '2026-01-20 01:55:07', '2026-01-20 01:55:07', 'အမကကန်ကြီး', 'မုံရွာ', 'G-5', '၂၀၁၉-၂၀', NULL),
(881, 'မအိသန္တာကျော်', NULL, '-', 'Level-1', '2009-12-20 00:00:00', 'မ', 16, 55, 89, 98, '2026-01-20 01:55:07', '2026-01-20 01:55:07', 'မ-နန်းတော်ဈေး', 'မုံရွာ', 'G-5', '၂၀၁၉-၂၀၂၀', NULL),
(882, 'မနန်းခမ်းစိုး', NULL, '-', 'Level-1', '2010-03-25 00:00:00', 'မ', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်ဘိုးသာပုံကိုင်း', 'မုံရွာ', 'G-5', '၂၀၁၉-၂၀၂၀', NULL),
(883, 'မကျိုင်းစင်မြဝါ', NULL, '-', 'Level-1', '2010-12-13 00:00:00', 'မ', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်ဘိုးသာပုံကိုင်း', 'မုံရွာ', 'G-5', '၂၀၁၉-၂၀၂၀', NULL),
(884, 'မနန်းနေခြည်ထက်', NULL, '-', 'Level-1', '2010-07-23 00:00:00', 'မ', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်ဘိုးသာပုံကိုင်း', 'မုံရွာ', 'G-5', '၂၀၁၉-၂၀၂၀', NULL),
(885, 'မသက်ထားမွန်', NULL, '-', 'Level-1', '2009-12-06 00:00:00', 'မ', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မ-ကင်းချောင်း', 'မုံရွာ', 'G-5', '၂၀၁၉-၂၀၂၀', NULL),
(886, 'မယွန်းဝတီသန့်', NULL, '-', 'Level-1', '2010-08-01 00:00:00', 'မ', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'လ(ခွဲ)ကန်ချောင်', 'ယင်းမာပင်', 'G-5', '၂၀၁၉-၂၀၂၀', NULL),
(887, 'မအေးသီရိစံ', NULL, '-', 'Level-1', '2009-12-10 00:00:00', 'မ', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မ-စစ်ပင်', 'မုံရွာ', 'G-5', '၂၀၁၉-၂၀၂၀', NULL),
(888, 'မစုမြတ်မြတ်ထွန်း', NULL, '-', 'Level-1', '2009-07-21 00:00:00', 'မ', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မ-စစ်ပင်', 'မုံရွာ', 'G-5', '၂၀၁၉-၂၀၂၀', NULL),
(889, 'မရတနာဦး', NULL, '-', 'Level-1', '2010-06-01 00:00:00', 'မ', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မ-သစ်ဆိမ့်ပင်', 'မုံရွာ', 'G-5', '၂၀၁၉-၂၀၂၀', NULL),
(890, 'မငြိမ်းငြိမ်းဌေး', NULL, '-', 'Level-1', '2009-08-26 00:00:00', 'မ', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မ-သစ်ဆိမ့်ပင်', 'မုံရွာ', 'G-5', '၂၀၁၉-၂၀၂၀', NULL),
(891, 'မသရဖီဇော်', NULL, '-', 'Level-1', '2009-11-09 00:00:00', 'မ', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မ-သစ်ဆိမ့်ပင်', 'မုံရွာ', 'G-5', '၂၀၁၉-၂၀၂၀', NULL),
(892, 'မအိသဲဖြူ', NULL, '-', 'Level-1', '2009-08-10 00:00:00', 'မ', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မ-သစ်ဆိမ့်ပင်', 'မုံရွာ', 'G-5', '၂၀၁၉-၂၀၂၀', NULL),
(893, 'မဝေဖူးသွယ်', NULL, '-', 'Level-1', '2010-07-21 00:00:00', 'မ', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မ-သစ်ဆိမ့်ပင်', 'မုံရွာ', 'G-5', '၂၀၁၉-၂၀၂၀', NULL),
(894, 'မငြိမ်းနွဲ့ဝင်း', NULL, '-', 'Level-1', '2009-08-25 00:00:00', 'မ', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မ-သစ်ဆိမ့်ပင်', 'မုံရွာ', 'G-5', '၂၀၁၉-၂၀၂၀', NULL),
(895, 'မပန်းသဲဝါ', NULL, '-', 'Level-1', '2009-03-05 00:00:00', 'မ', 16, 55, 89, 99, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက(ခွဲ) -\nငွေတွင်း', 'အရာတော်', 'Grade-6', '၂၀၁၉-၂၀', NULL),
(896, 'မောင်စန်းလင်းမောင်', NULL, '-', 'Level-2', '2008-05-29 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ(ခွဲ)နန္ဒဝန်', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(897, 'မောင်ဖိုးသောကြာ', NULL, '-', 'Level-2', '2008-05-30 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက-၁', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(898, 'မောင်ထူးအယ်လင်း', NULL, '-', 'Level-2', '2009-05-30 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက-၅', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(899, 'မောင်နော့နော်ရှိုင်း', NULL, '-', 'Level-2', '2009-12-12 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အလက-ထန်းပု', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(900, 'မောင်လင်းလျှံခန့်', NULL, '-', 'Level-2', '2008-10-29 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ(ခွဲ)ထနောင်းဝင်း', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(901, 'မောင်ဇွဲနောင်ထွန်း', NULL, '-', 'Level-2', '2009-04-27 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက-၅', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(902, 'မောင်ကောင်းမြတ်ကြယ်စင်ဟိန်း', NULL, '-', 'Level-2', '2008-12-01 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက-၄', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(903, 'မောင်သာထွန်းဇံ', NULL, '-', 'Level-2', '2009-02-13 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက-ချောင်းဦး', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(904, 'မောင်သူရကိုကို', NULL, '-', 'Level-2', '2008-07-25 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက-၂', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(905, 'မောင်ဉာဏ်လင်းထွန်း', NULL, '-', 'Level-2', '2009-02-17 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အလက-ဘုန်းစိုး', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(906, 'မောင်ချစ်သောမောင်', NULL, '-', 'Level-2', '2008-05-02 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်ဘိုးသာပုံကိုင်း', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(907, 'မောင်ဇော်စံသာ', NULL, '-', 'Level-2', '2008-12-02 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ၁အလုံ', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(908, 'မောင်မိုးထက်လွန်', NULL, '-', 'Level-2', '2007-08-03 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်-ဘိုးသာပုံကိုင်း', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(909, 'မောင်ကောင်းမြတ်ဇော်', NULL, '-', 'Level-2', '2007-08-03 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်-ဘိုးသာပုံကိုင်း', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(910, 'မောင်ကျော်ဇင်ရှိန်း', NULL, '-', 'Level-2', '2009-03-16 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်-ဘိုးသာပုံကိုင်း', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(911, 'မောင်ထက်အောင်', NULL, '-', 'Level-2', '2007-09-15 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'လ(ခွဲ)ကန်ချောင်', 'ယင်းမာပင်', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(912, 'မောင်အောင်ကေျော်ဖြိုး', NULL, '-', 'Level-2', '2008-06-29 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်-ကျီစု', 'ဘုတလင်', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(913, 'မောင်အောင်မျိုးမြင့်', NULL, '-', 'Level-2', '2008-06-29 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်-သမန္တာ', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(914, 'မောင်ရဲမင်းထက်', NULL, '-', 'Level-2', '2009-05-27 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်-သမန္တာ', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(915, 'မောင်ဝေယံထက်', NULL, '-', 'Level-2', '2008-03-09 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ၁အလုံ', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(916, 'မမေသဇင်ဝင်း', NULL, '-', 'Level-2', '2009-04-02 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ(ခွဲ)နန္ဒဝန်', 'မုံရွာ', 'Grade-6', '၂၀၁၈-၂၀၁၉', NULL),
(917, 'မမေမွန်မွန်ဦး', NULL, '-', 'Level-2', '2009-03-08 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက-၃', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(918, 'မရည်မွန်အောင်', NULL, '-', 'Level-2', '2008-11-02 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက-၃', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(919, 'မပြည့်ဖြိုးဝေ', NULL, '-', 'Level-2', '2009-04-16 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အလက-လေ့ကျင့်ရေး', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(920, 'မဇင်ဇင်ထိုက်', NULL, '-', 'Level-2', '2009-05-26 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'လ(ခွဲ)တောင်ပုလူ', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(921, 'မဆုရွှန်းလဲ့', NULL, '-', 'Level-2', '2008-07-18 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'လ(ခွဲ)ဘုန်းစိုး', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(922, 'မသွဏ်းရတီနွယ်', NULL, '-', 'Level-2', '2009-03-07 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက-၁', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(923, 'မဇွန်လေးသန့်', NULL, '-', 'Level-2', '2009-05-19 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ဝေဇယန္တာဘက', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(924, 'မခင်ဘုန်းမြတ်', NULL, '-', 'Level-2', '2008-04-23 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ဝေဇယန္တာဘက', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(925, 'မရွှေကြာ', NULL, '-', 'Level-2', '2008-06-09 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက-၄', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL);
INSERT INTO `students` (`id`, `student_name`, `photo`, `nrc`, `level`, `dob`, `gender`, `regions_state_id`, `distinct_id`, `township_id`, `school_info_id`, `created_at`, `updated_at`, `last_attended_school_name`, `last_attended_school_township`, `last_attended_school_grade`, `last_attended_school_year`, `remark`) VALUES
(926, 'မမီမီကျော်', NULL, '-', 'Level-2', '2009-01-22 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အလက-လေ့ကျင့်ရေး', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(927, 'မမိုးသန္တာ', NULL, '-', 'Level-2', '2009-02-06 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'လ(ခွဲ)ဘုန်းစိုး', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(928, 'မရွှေဇင်ခန့်', NULL, '-', 'Level-2', '2009-02-04 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အလက-ဇီးတော', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(929, 'မနန္ဒာဝင်းသန့်', NULL, '-', 'Level-2', '2009-05-09 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက မြို့ပေါ်', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(930, 'မဝင့်ဝါကျော်', NULL, '-', 'Level-2', '2009-04-08 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ(ခွဲ)ရွာတုံ', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(931, 'မရွှေရည်ဝင်းကျော်', NULL, '-', 'Level-2', '2008-11-01 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်-ကျောက်ကုန်း', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(932, 'မအိမွန်ဖြိုး', NULL, '-', 'Level-2', '2008-08-31 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အလက-ဘူးကိုင်း', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(933, 'မစိုးယုမော်', NULL, '-', 'Level-2', '2009-05-27 00:00:00', 'ကျား', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်-ရွာထောင်', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(934, 'မဇင်ဇင်အေး', NULL, '-', 'Level-2', '2008-04-03 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်-သမန္တာ', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(935, 'မဖြိုးအိမ်စည်', NULL, '-', 'Level-2', '2009-01-01 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်-ကောရပြ', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(936, 'မကြယ်စင်မိုး', NULL, '-', 'Level-2', '2008-12-10 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်ဘိုးသာပုံကိုင်း', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(937, 'မချိုဇင်ဝင်း', NULL, '-', 'Level-2', '2008-07-06 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်ဘိုးသာပုံကိုင်း', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(938, 'မပန်းအိစံ', NULL, '-', 'Level-2', '2008-07-06 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်ဘိုးသာပုံကိုင်း', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(939, 'မအိစန္ဒာ', NULL, '-', 'Level-2', '2008-10-05 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်ဘိုးသာပုံကိုင်း', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(940, 'မစုစုဝေ', NULL, '-', 'Level-2', '2008-06-25 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်ဘိုးသာပုံကိုင်း', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(941, 'မမေသဇင်လှိုင်', NULL, '-', 'Level-2', '2008-06-08 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်ဘိုးသာပုံကိုင်း', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(942, 'မခိုင််နှင်းဆီ', NULL, '-', 'Level-2', '2008-08-12 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်ဘိုးသာပုံကိုင်း', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(943, 'မအေးစုမွန်', NULL, '-', 'Level-2', '2008-09-23 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'လ(ခွဲ)ကန်ချောင်', 'ယင်းမာပင်', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(944, 'မစုစုနိုင်', NULL, '-', 'Level-2', '2008-11-18 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'လ(ခွဲ)ကန်ချောင်', 'ယင်းမာပင်', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(945, 'မဇင်ဇင်အောင်', NULL, '-', 'Level-2', '2008-04-03 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်-သမန္တာ', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(946, 'မချမ်းမြေ့ခိုင်', NULL, '-', 'Level-2', '2008-04-15 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်-သမန္တာ', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(947, 'မအေးမြမွန်', NULL, '-', 'Level-2', '2009-05-06 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ၂အလုံ-လယ်ဇင်', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(948, 'မထက်စုဝေ', NULL, '-', 'Level-2', '2009-02-18 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ၁အလုံ', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(949, 'မသီရိစိုး', NULL, '-', 'Level-2', '2009-04-24 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'လ-ဇီးရင်း', 'ပုလဲ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(950, 'မစုလင်းလင်းထက်', NULL, '-', 'Level-2', '2008-10-18 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ၁အလုံ', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(951, 'မခိုင်ဇင်နွယ်', NULL, '-', 'Level-2', '2009-01-16 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ-ထန်းတောကြီး', 'ယင်းမာပင်', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(952, 'မအိမ့်ခြူးသော်', NULL, '-', 'Level-2', '2008-07-09 00:00:00', 'ကျား', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ(ခွဲ)ကျွဲရဲ', 'မုံရွာ', 'Grade-6', '၂၀၁၉-၂၀၂၀', NULL),
(953, 'မစုသန္တာအောင်', NULL, '-', 'Level-2', '2008-02-26 00:00:00', 'ကျား', 16, 55, 89, 99, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက(ခွဲ) -\nဟံလင်း', 'ဝက်လက်', 'Grade-7- ဆဌမတန်း သင်ရိုးဟောင်း', '၂၀၁၉-၂၀', NULL),
(954, 'မယွန်းအိဖြိုး', NULL, '-', 'Level-2', '2008-07-03 00:00:00', 'ကျား', 16, 55, 89, 99, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက(ခွဲ) -\nငွေတွင်း', 'အရာတော်', 'Grade-7- ဆဌမတန်း သင်ရိုးဟောင်း', '၂၀၁၉-၂၀', NULL),
(955, 'မောင်ဇွဲဝေယံထက်', NULL, '-', 'Level-3', '2007-10-30 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက-၁', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(956, 'မောင်ဝိုင်းယံမြတ်အောင်', NULL, '-', 'Level-3', '2008-05-15 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ(ခွဲ) မဲဒင်', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(957, 'မောင်ဝိုင်တီမြတ်အောင်', NULL, '-', 'Level-3', '2008-05-15 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ(ခွဲ) မဲဒင်', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(958, 'မောင်မင်းခန့်နိုင်', NULL, '-', 'Level-3', '2007-08-16 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက(၇) မုံရွာ', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(960, 'မောင်အောင်သီဟကို', NULL, '-', 'Level-3', '2008-12-15 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက-ကျောက္ကာ', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(961, 'မောင်မင်းသန့်အောင်', NULL, '-', 'Level-3', '2007-09-14 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက-၂', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(962, 'မောင်သန့်ဟန်စိုး', NULL, '-', 'Level-3', '2008-03-28 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ-လယ်ဇင်', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(963, 'မောင်သူရအောင်', NULL, '-', 'Level-3', '2008-07-20 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ဝေဇယန္တာဘက', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(965, 'မောင်မြင့်မြတ်ဇော်', NULL, '-', 'Level-3', '2009-01-15 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်-ထန်းတော', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(966, 'မောင်သိင်္ဂါအောင်', NULL, '-', 'Level-3', '2008-05-17 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'TOP -ကပက', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(967, 'မောင်ဝေယံထက်', NULL, '-', 'Level-3', '2008-10-06 00:00:00', 'မ', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ၁အလုံ', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(968, 'မမေသဇင်ကျော်', NULL, '-', 'Level-3', '2008-07-11 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ(ခွဲ)နန္ဒဝန်', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(969, 'မအိသိင်္ဂီမောင်', NULL, '-', 'Level-3', '2008-06-15 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'လ(ခွဲ)ကျွန်းဖျား', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(970, 'မအေးချမ်းမိုး', NULL, '-', 'Level-3', '2007-11-18 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'လ(ခွဲ)လိန်လှ', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(971, 'မသဇင်ဖူး', NULL, '-', 'Level-3', '2008-01-25 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အလက-လေ့ကျင့်ရေး', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(972, 'မဇင်မာအောင်', NULL, '-', 'Level-3', '2007-09-18 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက-၁ မုံရွာ', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(973, 'မနိုဘယ်ကျော်', NULL, '-', 'Level-3', '2008-06-21 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက-၁ မုံရွာ', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(974, 'မသီတာဆွေ', NULL, '-', 'Level-3', '2007-11-29 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက-၁ မုံရွာ', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(975, 'မသင်းစုခိုင်', NULL, '-', 'Level-3', '2007-09-21 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက-၇', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(976, 'မဇာခြည်လင်း', NULL, '-', 'Level-3', '2010-02-09 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက-၁ကောလင်း', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(977, 'မယွန်းနန္ဒီအောင်', NULL, '-', 'Level-3', '2008-04-16 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထက-၂ မုံရွာ', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(978, 'မရတနာဖြိုး', NULL, '-', 'Level-3', '2008-06-19 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ-ညောင်ပင်စောက်', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(979, 'မအိအိဇော်', NULL, '-', 'Level-3', '2007-11-19 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ-ညောင်ပင်စောက်', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(980, 'မလင်းလင်းသိန်း', NULL, '-', 'Level-3', '2007-10-13 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ-ညောင်ပင်စောက်', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(981, 'မရွှန်းလဲ့အိ', NULL, '-', 'Level-3', '2008-06-11 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်-ရတနာပုံ၂', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(982, 'မမာလာဝင်း', NULL, '-', 'Level-3', '2009-01-26 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်-ရတနာပုံ၂', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(983, 'မပြည့်ဖူးခိုင်', NULL, '-', 'Level-3', '2008-06-09 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်-ရတနာပုံ၂', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(984, 'မယွန်းနဒီစိုး', NULL, '-', 'Level-3', '2008-09-05 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်-ရတနာပုံ၂', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(985, 'မခြူးခြူးငယ်', NULL, '-', 'Level-3', '2007-07-02 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'လ-သက္ကယ်ကျင်း', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(986, 'မပြည့်ဖူးလှိုင်', NULL, '-', 'Level-3', '2009-02-22 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်_ရတနာပုံ၂', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(987, 'မငြိမ်းအေးသော်', NULL, '-', 'Level-3', '2007-11-29 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်_ရတနာပုံ၂', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(988, 'မဆွေဇင်သက်', NULL, '-', 'Level-3', '2008-06-21 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ-လယ်ဇင်', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(989, 'မအိသဇင်', NULL, '-', 'Level-3', '2007-12-21 00:00:00', 'မ', 16, 55, 89, 97, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ(ခွဲ)စက်မှုဇုန်', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(990, 'မထက်ထက်အောင်', NULL, '-', 'Level-3', '2007-11-13 00:00:00', 'မ', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'လ-ဇီးရင်း', 'ပုလဲ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(991, 'မမြတ်နိုးဝေ', NULL, '-', 'Level-3', '2008-05-15 00:00:00', 'မ', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်-ဘိုးသာပုံကိုင်း', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(992, 'မစုနန္ဒာသိန်း', NULL, '-', 'Level-3', '2007-11-07 00:00:00', 'မ', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်-ဘိုးသာပုံကိုင်း', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(993, 'မနှင်းယုနိုင်', NULL, '-', 'Level-3', '2008-01-23 00:00:00', 'မ', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်-ဘိုးသာပုံကိုင်း', 'မုံရွာ', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(994, 'မအိသဉ္ဇာကျော်', NULL, '-', 'Level-3', '2008-01-02 00:00:00', 'မ', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'လ-မြရွှေစည်ရွာ', 'ယင်းမာပင်', 'Grade-8', '၂၀၁၉-၂၀၂၀', NULL),
(995, 'မနေခြည်ဝင်း', NULL, '-', 'Level-3', '2008-03-07 00:00:00', 'မ', 16, 55, 89, 98, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'လ-မြရွှေစည်ရွာ', 'ယင်းမာပင်', 'Grade-7', '၂၀၁၉-၂၀၂၀', NULL),
(996, 'မစုစုနိုင်', NULL, '-', 'Level-3', '2008-04-30 00:00:00', 'မ', 16, 55, 89, 99, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန် -(၂)', 'အရာတော်', 'Grade-8', '၂၀၁၉-၂၀၂၀', NULL),
(997, 'မနန်းရွှေစင်', NULL, '-', 'Level-3', '2008-06-12 00:00:00', 'မ', 16, 55, 89, 99, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မဟာသန္တိသုခ၊\nဘက-ဝမ်ကမ်ရွာ', 'မိုင်းရှူး', 'Grade-8', '၂၀၁၉-၂၀၂၀', NULL),
(998, 'မောင်ရိုရှမ်းပွီး', NULL, '-', 'Level-1', '2009-08-13 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အလက-ခွန်လီ', 'ကလေး', 'G-4 (ဟောင်း)', '2019-2020', NULL),
(999, 'မောင်လွန်ဒိတ်စန်း', NULL, '-', 'Level-1', '2009-08-09 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အလက-ကျီကုန်း', 'ကလေး', 'G-5', '2019-2020', NULL),
(1000, 'မောင်ထန်ခန့်ကိမ်', NULL, '-', 'Level-1', '2009-06-16 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'လ(ခွဲ)မ(၈)ကလေး', 'ကလေး', 'G-4 (ဟောင်း)', '2019-2020', NULL),
(1001, 'မောင်ဒိုဒိတ်တုန်း', NULL, '-', 'Level-1', '2009-03-22 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'လ(ခွဲ)မ(၈)ကလေး', 'ကလေး', 'G-5', '2019-2020', NULL),
(1002, 'မောင်ထိန်ဒိတ်ပြောင်', NULL, '-', 'Level-1', '2009-10-10 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ဘက/အင်ဒိုင်းကုန်း', 'ကလေး', 'G-5', '2019-2020', NULL),
(1003, 'မောင်မျိုးထက်နိုင်', NULL, '-', 'Level-1', '2011-06-18 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ဘက/အင်ဒိုင်းကုန်း', 'ကလေး', 'G-5', '2019-2020', NULL),
(1004, 'မောင်ဖြိုးထက်ဇော်', NULL, '-', 'Level-1', '2010-12-18 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ(ခွဲ)အဲမွန်ပီး', 'ကလေး', 'G-4 (ဟောင်း)', '2019-2020', NULL),
(1005, 'မောင်ဒမ်ခေါလျန်', NULL, '-', 'Level-1', '2009-11-07 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အလက-ဒုမန်း', 'ကလေး', 'G-4 (ဟောင်း)', '2019-2020', NULL),
(1006, 'မောင်ဟွမ်ဘွဲ့ထန်း', NULL, '-', 'Level-1', '2010-05-14 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အလက-ဒုမန်း', 'ကလေး', 'G-4 (ဟောင်း)', '2019-2020', NULL),
(1007, 'မဗန်ရှန့်နယ်မော်', NULL, '-', 'Level-1', '2009-01-19 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ဘက/အောင်ရွာ', 'ကလေး', 'G-4 (ဟောင်း)', '2019-2020', NULL),
(1008, 'မောင်ကမ်ဒိတ်‌ပြောင်', NULL, '-', 'Level-1', '2010-05-20 00:00:00', 'မ', 16, 51, 85, 87, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ ခွဲ ‌ညောင်ကုန်း', 'ကလေး', 'G-5', '2019-2020', NULL),
(1009, 'မောင် ဒေး ဗစ် ‌စောနွန် မန်း', NULL, '-', 'Level-1', '2010-05-07 00:00:00', 'မ', 16, 51, 85, 87, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'လ ခွဲ နန်း‌ေ ချာင်း', 'ကလေး', 'G-5', '2019-2020', NULL),
(1010, 'မောင် ဖွန် ဇလျံ', NULL, '-', 'Level-1', '2009-05-12 00:00:00', 'မ', 16, 51, 85, 87, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ပျဉ်း ခုံ ကြီး', 'ကလေး', 'G-5', '2019-2020', NULL),
(1011, 'မောင် ဘမ်ဇမင်', NULL, '-', 'Level-1', '2011-01-28 00:00:00', 'မ', 16, 51, 85, 87, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ ၅', 'ကလေး', 'G-5', '2019-2020', NULL),
(1012, 'မောင် ကျုံး ပဲ က် ထန်း', NULL, '-', 'Level-1', '2011-09-07 00:00:00', 'မ', 16, 51, 85, 87, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'SUN ကပက', 'ကလေး', 'G-5', '2019-2020', NULL),
(1013, 'မောင် ရိုး ဇ ခိုင်', NULL, '-', 'Level-1', '2009-06-18 00:00:00', 'မ', 16, 51, 85, 87, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ ခွဲ မွန်း လိုင်', 'ကလေး', 'G-4 (ဟောင်း)', '2019-2020', NULL),
(1014, 'မောင် ကျင့်ကိမ်ခိုင်', NULL, '-', 'Level-1', '2010-02-05 00:00:00', 'မ', 16, 51, 85, 87, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ ခွဲ လ ၁ က‌ေ လး', 'ကလေး', 'G-4 (ဟောင်း)', '2019-2020', NULL),
(1015, 'မောင် ပေါင် ဆော မ်းကပ်ထန်', NULL, '-', 'Level-1', '2008-08-05 00:00:00', 'မ', 16, 51, 85, 87, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'လ ၁ မိုင်နွဲ', 'ကလေး', 'G-4 (ဟောင်း)', '2019-2020', NULL),
(1016, 'မောင် စီ လားမွန်‌အောက်မာ', NULL, '-', 'Level-1', '2009-03-14 00:00:00', 'မ', 16, 51, 85, 87, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အ ထ က ‌ေ ကျာင်းတိုက်', 'ကလေး', 'G-4 (ဟောင်း)', '2019-2020', NULL),
(1017, 'မောင်လားချန်ကိမ်းမာ', NULL, '-', 'Level-1', '2011-01-27 00:00:00', 'မ', 16, 51, 85, 87, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထခွဲပြည်‌ေ တာ်သာ', 'ကလေး', 'G-5', '2019-2020', NULL),
(1018, 'မောင် ဂျိုး ဇက်နွန် ပြန်', NULL, '-', 'Level-1', '2011-01-07 00:00:00', 'မ', 16, 51, 85, 87, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'MC ကပက', 'ကလေး', 'G-5', '2019-2020', NULL),
(1019, 'မောင််ခန့်', NULL, '-', 'Level-1', '2011-07-04 00:00:00', 'မ', 16, 51, 85, 87, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ-၇', 'က လေး', 'G-5', '2019-2020', NULL),
(1020, 'မောင်လားရိုဒင့်ပွီးယာ', NULL, '-', 'Level-1', '2010-09-17 00:00:00', 'မ', 16, 51, 85, 88, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်-၅၆မိုင်', 'က လေး', 'G-5', '2019-2020', NULL),
(1021, 'မောင်လားတွက်ဆိုက်အာ', NULL, '-', 'Level-1', '2010-06-13 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူလွန်-၅၆မိုင်', 'က လေး', 'G-5', '2019-2020', NULL),
(1022, 'မောင်ဗန်လားခေါ်ငိုက်အာ', NULL, '-', 'Level-1', '2010-07-30 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အမက-ဒိုးဝိုင်း‌ေ ချာင်း', 'က လေး', 'G-5', '2019-2020', NULL),
(1023, 'မောင်‌အေစပ်လားဇင်းရာ', NULL, '-', 'Level-1', '2010-10-10 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အမက-ဒိုးဝိုင်း‌ေ ချာင်း', 'က လေး', 'G-5', '2019-2020', NULL),
(1024, 'မောင် ဗန်လာလ်ရှာမ်', NULL, '-', 'Level-1', '2010-06-10 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ(ပြည်တော်သာ)', 'ကလေး', 'G - 5', '2019-2020', NULL),
(1025, 'မောင် မားဆော်ထန်း', NULL, '-', 'Level-1', '2010-04-02 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူ(လွန်)၊လှိုင်သာယာ', 'ကလေး', 'G - 5', '2019-2020', NULL),
(1026, 'မောင် ကောင်းဝေစိုး', NULL, '-', 'Level-1', '2012-06-24 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မူ(လွန်)၊မှန်တော', 'ကလေး', 'G - 5', '2019-2020', NULL),
(1027, 'မောင် ဇင်မင်းဦး', NULL, '-', 'Level-1', '2012-09-18 00:00:00', 'မ', 9, 70, 85, 128, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ(ရာဇဂြိုလ်)', 'ကလေး', 'G - 5', '2019-2020', NULL),
(1028, 'မောင် နေလင်းထက်', NULL, '-', 'Level-1', '2011-01-29 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ(ရာဇဂြိုလ်)', 'ကလေး', 'G - 5', '2019-2020', NULL),
(1029, 'မောင် မှားငိုက်ဆန်းငါ', NULL, '-', 'Level-1', '2011-11-22 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ(ရာဇဂြိုလ်)', 'ကလေး', 'G - 5', '2019-2020', NULL),
(1030, 'မောင် မင်းထက်ကို', NULL, '-', 'Level-1', '2010-12-17 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ(ရာဇဂြိုလ်)', 'ကလေး', 'G - 5', '2019-2020', NULL),
(1031, 'မောင် ညီညီမင်းခန့်', NULL, '-', 'Level-1', '2007-12-17 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ(ပြည်တော်သာ)', 'ကလေး', 'G - 5', '2019-2020', NULL),
(1032, 'မောင် ဗန်ဘွေဆန်း', NULL, '-', 'Level-1', '2010-10-25 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ(ပြည်တော်သာ)', 'ကလေး', 'G - 5', '2019-2020', NULL),
(1033, 'မောင်အောင်ဝေယံဦး', NULL, '-', 'Level-1', '2009-08-26 00:00:00', 'မ', 16, 51, 85, 89, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက(၆)ကလေး', 'ကလေး', 'G-5', '2019-2020', NULL),
(1034, 'မောင်စိုးလင်းဦး', NULL, '-', 'Level-1', '2011-05-11 00:00:00', 'မ', 16, 51, 85, 90, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အလက(ခွဲ)ဇင်းကလင်း', 'ကလေး', 'G-5', '2019-2020', NULL),
(1035, 'မောင်ဝင်းဖုန်းမာန်', NULL, '-', 'Level-1', '2009-09-09 00:00:00', 'ကျား', 16, 51, 85, 76, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက(ခွဲ)အလက(၆)', 'က လေး', 'Grade-5', '2019-2020', NULL),
(1036, 'မောင်ဇမ်းသွင်းကိမ်စန်', NULL, '-', 'Level-1', '2009-07-04 00:00:00', 'ကျား', 9, 70, 77, 76, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အမက-ဝေါ့လော့', 'က လေး', 'Grade-5', '2019-2020', NULL),
(1037, 'မောင်ပေါင်ရှင်းလင်းကိပ်', NULL, '-', 'Level-1', '2010-03-04 00:00:00', 'ကျား', 16, 51, 85, 76, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက-စော်ဘွားရေရှင်', 'က လေး', 'Grade-5', '2019-2020', NULL),
(1038, 'မောင်နန်တုန်းတွောင်', NULL, '-', 'Level-1', '2011-06-02 00:00:00', 'ကျား', 16, 51, 85, 76, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အထက-စော်ဘွားရေရှင်', 'က လေး', 'Grade-5', '2019-2020', NULL),
(1039, 'မောင်ရှိုင်းတေဇ', NULL, '-', 'Level-1', '2010-03-01 00:00:00', 'ကျား', 16, 51, 85, 92, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အ.လ.က(ခွဲ)မြောက်စည်း(သစ်)', 'က လေး', 'G-4 (ဟောင်း)', '2019-2020', NULL),
(1040, 'မောင်ညီညီအောင်', NULL, '-', 'Level-1', '2009-10-04 00:00:00', 'ကျား', 16, 51, 85, 92, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အ.လ.က မြို့ကြီးကုန်း', 'ကလေး', 'G-4 (ဟောင်း)', '2019-2020', NULL),
(1041, 'မောင်စိုးဉာဏ်ဘုန်း', NULL, '-', 'Level-1', '2011-09-19 00:00:00', 'ကျား', 16, 51, 85, 92, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အ.လ.က မြို့ကြီးကုန်း', 'ကလေး', 'G-4 (ဟောင်း)', '2019-2020', NULL),
(1042, 'မောင်စိုးမင်းခန့်', NULL, '-', 'Level-1', '2010-02-25 00:00:00', 'ကျား', 16, 51, 85, 92, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အ.လ.က မြို့ကြီးကုန်း', 'ကလေး', 'G-4 (ဟောင်း)', '2019-2020', NULL),
(1043, 'မရာခေလ', NULL, '-', 'Level-1', '2008-05-10 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အလက-ကြံသာရွာ', 'ကလေး', 'G-5', '2018-2019', NULL),
(1044, 'မလားဒင့်သလွှားငီး', NULL, '-', 'Level-1', '2009-02-13 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'လ(ခွဲ)အင်ဒိုင်းကုန်း', 'ကလေး', 'G-5', '2019-2020', NULL),
(1045, 'မဗန်ခေါမွှေး', NULL, '-', 'Level-1', '2010-01-07 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'လ(ခွဲ)မြောင်းလှ', 'ကလေး', 'G-5', '2019-2020', NULL),
(1046, 'မေဒေါ့ကူး', NULL, '-', 'Level-1', '2008-04-06 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ဘက/အင်ဒိုင်းကုန်း', 'ကလေး', 'G-5', '2019-2020', NULL),
(1047, 'မဇင်ဇင်ဝင်း', NULL, '-', 'Level-1', '2010-01-28 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ဘက/အင်ဒိုင်းကုန်း', 'က လေး', 'G-5', '2019-2020', NULL),
(1048, 'မထျန်းနွန်မွှေး', NULL, '-', 'Level-1', '2010-10-09 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ဘက/အင်ဒိုင်းကုန်း', 'က လေး', 'G-5', '2019-2020', NULL),
(1049, 'မဟာနီရမ်းလှိမ်အောင်', NULL, '-', 'Level-1', '2008-12-31 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ဘက/အောင်ရွာ', 'ကလေး', 'G-4 (ဟောင်း)', '2019-2020', NULL),
(1050, 'မထျန်ဒင်ပါရ်', NULL, '-', 'Level-1', '2011-03-16 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အလက-ဒုမန်း', 'ကလေး', 'G-4 (ဟောင်း)', '2019-2020', NULL),
(1051, 'မပိုပိုချစ်', NULL, '-', 'Level-1', '2010-02-05 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ(ခွဲ)သာစည်', 'ကလေး', 'G-4 (ဟောင်း)', '2019-2020', NULL),
(1052, 'မယွန်းရတီနှင်း', NULL, '-', 'Level-1', '2011-01-26 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အလက-ကမ္မကြီး', 'ကလေး', 'G-5', '2019-2020', NULL),
(1053, 'မငိုဇောမ်ကျော်', NULL, '-', 'Level-1', '2009-04-01 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'မွန်ထာ', 'ကလေး', 'G-5', '2019-2020', NULL),
(1054, 'မ ‌မေသူလွင်', NULL, '-', 'Level-1', '2009-10-05 00:00:00', 'မ', 16, 51, 85, 87, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'လ ခွဲ ‌မောက်လင်း', 'ကလေး', 'G-4 (ဟောင်း)', '2019-2020', NULL),
(1055, 'မ စီ လား ဗျက် အယ်ငီး', NULL, '-', 'Level-1', '2009-05-11 00:00:00', 'မ', 16, 51, 85, 87, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အ ထ က ‌ေ ကျာင်းတိုက်', 'ကလေး', 'G-4 (ဟောင်း)', '2019-2020', NULL),
(1056, 'မ ဗျက် နှဲ မ် အဲ န်း', NULL, '-', 'Level-1', '2011-06-19 00:00:00', 'မ', 16, 51, 85, 87, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'SUN ကပက', 'ကလေး', 'G-5', '2019-2020', NULL),
(1057, 'မ တစ္စ တာ လားနွန်သလွန်း', NULL, '-', 'Level-1', '2009-06-14 00:00:00', 'မ', 16, 51, 85, 87, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'စက္ကန့်', 'ကလေး', 'G-4 (ဟောင်း)', '2019-2020', NULL),
(1058, 'မချစ် နှင်း ဝေ', NULL, '-', 'Level-1', '2009-11-04 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အလက-ခွဲ အင်ဒိုင်ကုန်း', 'က လေး', 'G-4 (ဟောင်း)', '2019-2020', NULL),
(1059, 'မအမ် ဂျာ ဘောက်', NULL, '-', 'Level-1', '2011-09-27 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အလက-ခွဲ အင်ဒိုင်ကုန်း', 'က လေး', 'G-5', '2019-2020', NULL),
(1060, 'မသဲစုနိုင်', NULL, '-', 'Level-1', '2010-12-31 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အလက-ခွဲ အင်ဒိုင်ကုန်း', 'ကလေး', 'G-5', '2019-2020', NULL),
(1061, 'မ‌ခေါင်ရှမ်းဟွဲ', NULL, '-', 'Level-1', '2010-04-20 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ-ခွဲ ပြည်‌ေ တာ်သာ', 'ကလေး', 'G-5', '2019-2020', NULL),
(1062, 'မ‌အေးမြတ်သူ', NULL, '-', 'Level-1', '2010-08-07 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ-ခွဲ ကြို ့သုံးပင်', 'ကလေး', 'G-5', '2019-2020', NULL),
(1063, 'မယွန်းမီမီလှိုင်', NULL, '-', 'Level-1', '2011-04-02 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ-၈', 'ကလေး', 'G-5', '2019-2020', NULL),
(1064, 'မအောင်ထက်ဟေမာန်', NULL, '-', 'Level-1', '2012-04-08 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ-၈', 'ကလေး', 'G-5', '2019-2020', NULL),
(1065, 'မဖြူစင်မော်', NULL, '-', 'Level-1', '2012-12-30 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ-၈', 'ကလေး', 'G-5', '2019-2020', NULL),
(1066, 'မလားလ်နိုင်ဒေါင်း', NULL, '-', 'Level-1', '2011-09-14 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'အမက-၈', 'ကလေး', 'G-5', '2019-2020', NULL),
(1067, 'မမား‌ဆော်ကီးမီး', NULL, '-', 'Level-1', '2011-04-04 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'လခွဲ ပျဉ်းခုံလေး', 'ကလေး', 'G-5', '2019-2020', NULL),
(1068, 'မ လှိန်နိတ်ထဲမ်း', NULL, '-', 'Level-1', '2010-09-27 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ(ထောက်ကြန့်)', 'ကလေး', 'G - 5', '2019-2020', NULL),
(1069, 'မ တင့်နိတ်ထဲမ်း', NULL, '-', 'Level-1', '2010-06-25 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:08', '2026-01-20 01:55:08', 'ထ(ထောက်ကြန့်)', 'ကလေး', 'G - 5', '2019-2020', NULL),
(1070, 'မ အယ်နာဗန်နွမ်ခိမ်း', NULL, '-', 'Level-1', '2011-09-27 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'လ(ခွဲ)၊ကြာအင်း', 'ကလေး', 'G - 5', '2019-2020', NULL),
(1071, 'မ ဗျက်နွန်းကိမ်', NULL, '-', 'Level-1', '2013-09-04 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ခွဲ)၊ကြို့သုံးပင်', 'ကလေး', 'G - 5', '2019-2020', NULL),
(1072, 'မ အက်စတာဆန်ထပါရ်', NULL, '-', 'Level-1', '2012-04-29 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ရာဇဂြိုလ်)', 'ကလေး', 'G - 5', '2019-2020', NULL),
(1073, 'မ ဗျက်ဇာမွေး', NULL, '-', 'Level-1', '2012-03-18 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ပြည်တော်သာ)', 'ကလေး', 'G - 5', '2019-2020', NULL),
(1074, 'မ ဟတ်ခိုနိတ်လမ်း', NULL, '-', 'Level-1', '2010-09-12 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ခွဲ)၊ကြို့သုံးပင်', 'ကလေး', 'G - 5', '2019-2020', NULL),
(1075, 'မ မျိုးပပကျော်', NULL, '-', 'Level-1', '2011-11-11 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'လ(ဆည်ကြီး)', 'ကလေး', 'G - 5', '2019-2020', NULL),
(1076, 'မဖူးမြတ်ရွှေစင်', NULL, '-', 'Level-1', '2011-12-01 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(တောင်ဖီလာ)', 'ကလေး', 'G-5', '2019-2020', NULL),
(1077, 'မမေဇင်ဦး', NULL, '-', 'Level-1', '2014-07-23 00:00:00', 'မ', 16, 51, 85, 89, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အထက(ခွဲ)သာစည်', 'ကလေး', 'G-5', '2019-2020', NULL),
(1078, 'မသင်းရနံ့လင်း', NULL, '-', 'Level-1', '2010-03-19 00:00:00', 'မ', 16, 51, 85, 89, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အထက(ခွဲ)သာစည်', 'ကလေး', 'G-5', '2019-2020', NULL),
(1079, 'မသဲအိလှိုင်', NULL, '-', 'Level-1', '2009-10-02 00:00:00', 'မ', 16, 51, 85, 89, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အမက-သာစည်', 'ကလေး', 'G-5', '2019-2020', NULL),
(1080, 'မရွှန်းလဲ့ခင်', NULL, '-', 'Level-1', '2009-05-12 00:00:00', 'မ', 16, 51, 85, 89, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အမက-သာစည်', 'ကလေး', 'G-5', '2019-2020', NULL),
(1081, 'မတိမ်လွှာမိုး', NULL, '-', 'Level-1', '2009-09-03 00:00:00', 'မ', 16, 51, 85, 89, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အထက(ခွဲ)သာစည်', 'ကလေး', 'G-5', '2019-2020', NULL),
(1082, 'မဂေးရူပါမိုး', NULL, '-', 'Level-1', '2010-02-02 00:00:00', 'မ', 16, 51, 85, 89, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အထက(ခွဲ)ဒိုးနွယ်', 'ကလေး', 'G-5', '2019-2020', NULL),
(1083, 'မသဲစုမိုး', NULL, '-', 'Level-1', '2009-09-09 00:00:00', 'မ', 16, 51, 85, 89, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အထက-ထိုမာ', 'ကလေး', 'G-5', '2019-2020', NULL),
(1084, 'မအိမွန်ထွေး', NULL, '-', 'Level-1', '2010-03-02 00:00:00', 'မ', 16, 51, 85, 90, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အလက-ခုံတိုးမြို့သာ', 'ကလေး', 'စတုတ္ထတန်း(ဟောင်း)', '2019-2020', NULL),
(1085, 'မမေဟန်ရွှန်းလဲ့', NULL, '-', 'Level-1', '2011-06-17 00:00:00', 'မ', 16, 51, 85, 90, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အထက(ခွဲ)ကံကြီး', 'ကလေး', 'G-5', '2019-2020', NULL),
(1086, 'မစုရတနာအောင်', NULL, '-', 'Level-1', '2011-10-31 00:00:00', 'မ', 16, 51, 85, 93, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ရန်မျိုးအောင်', 'ကလေး', 'G-5', '2019-2020', NULL),
(1087, 'မခင်မြတ်နိုးထွဋ်', NULL, '-', 'Level-1', '2009-12-28 00:00:00', 'မ', 16, 51, 85, 93, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အလက(ခွဲ)အမက(၅)', 'ကလေး', 'စတုတ္ထတန်း(ဟ)', '2019-2020', NULL),
(1088, 'မဒါကေလင်း', NULL, '-', 'Level-1', '2010-10-20 00:00:00', 'မ', 16, 51, 85, 93, '2026-01-20 01:55:45', '2026-01-20 01:55:45', '(၅၆)မိုင်', 'ကလေး', 'G-5', '2019-2020', NULL),
(1089, 'မယုဟေသီ', NULL, '-', 'Level-1', '2010-05-22 00:00:00', 'မ', 16, 51, 85, 93, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အထကပျဉ်းခုံကြီး', 'ကလေး', 'စတုတ္ထတန်း(ဟ)', '2019-2020', NULL),
(1090, 'မအာလာသီး', NULL, '-', 'Level-1', '2011-01-15 00:00:00', 'မ', 16, 51, 85, 76, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အထက(ခွဲ)အလက(၆)', 'ကလေး', 'Grade-5', '2019-2020', NULL),
(1091, 'မလျန်ဇဝုန်', NULL, '-', 'Level-1', '2009-11-17 00:00:00', 'မ', 16, 51, 85, 76, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အထက-စော်ဘွားရေရှင်', 'ကလေး', 'Grade-5', '2019-2020', NULL),
(1092, 'မယုယုဝေ', NULL, '-', 'Level-1', '2011-11-16 00:00:00', 'မ', 16, 51, 85, 76, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အထက-စခန်းကြီး', 'ကလေး', 'Grade-5', '2019-2020', NULL),
(1093, 'မချစ်စုဝေ', NULL, '-', 'Level-1', '2013-01-23 00:00:00', 'မ', 16, 51, 85, 76, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အထက-စခန်းကြီး', 'ကလေး', 'Grade-5', '2019-2020', NULL),
(1094, 'မသင်းရနံ့လှိုင်', NULL, '-', 'Level-1', '2013-02-01 00:00:00', 'မ', 16, 51, 85, 76, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အထက-စခန်းကြီး', 'ကလေး', 'Grade-5', '2019-2020', NULL),
(1095, 'မပြည့်ပြည့်ဝင်း', NULL, '-', 'Level-1', '2011-05-22 00:00:00', 'မ', 16, 51, 85, 76, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အထက-စခန်းကြီး', 'ကလေး', 'Grade-5', '2019-2020', NULL),
(1096, 'မမေမြတ်ဖြိုးလွင်', NULL, '-', 'Level-1', '2010-11-08 00:00:00', 'မ', 16, 51, 85, 92, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အ.မ.က သာယာဝတီ', 'ကလေး', 'G-4 (ဟောင်း)', '2019-2020', NULL),
(1097, 'မရှင်းသန့်သူ', NULL, '-', 'Level-1', '2010-07-05 00:00:00', 'မ', 16, 51, 85, 92, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အ.လ.က(၃)', 'ကလေး', 'G-4 (ဟောင်း)', '2019-2020', NULL),
(1098, 'မနဒီလင်း', NULL, '-', 'Level-1', '2010-01-02 00:00:00', 'မ', 16, 51, 85, 92, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အ.လ.က(ခွဲ)နဂါးပွတ်', 'ကလေး', 'G-4 (ဟောင်း)', '2019-2020', NULL),
(1099, 'မအိရွှေစင်ဖြိုး', NULL, '-', 'Level-1', '2011-11-12 00:00:00', 'မ', 16, 51, 85, 92, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အ.လ.က(ခွဲ)နဂါးပွတ်', 'ကလေး', 'G-4 (ဟောင်း)', '2019-2020', NULL),
(1100, 'မဆုရွှေရည်လင်း', NULL, '-', 'Level-1', '2010-01-08 00:00:00', 'မ', 16, 51, 85, 92, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အ.ထ.က(ခွဲ)တမာပင်ခွ', 'ကလေး', 'G-4 (ဟောင်း)', '2019-2020', NULL),
(1101, 'မောင်ဒေါလ်ဇွန်ဆန်း', NULL, '-', 'Level-2', '2007-04-24 00:00:00', 'ကျား', 16, 51, 85, 74, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အထက(ခွဲ)အင်မွန်ပီး၊ဖလမ်း', '', 'G-6', '2019-2020', NULL),
(1102, 'မောင်ထျဲန်းဗျာကိမ်း', NULL, '-', 'Level-2', '2008-01-09 00:00:00', 'ကျား', 16, 51, 85, 74, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'လ-ငါမွှာလ်', 'ချင်းပြည်နယ်', 'G-6', '2019-2020', NULL),
(1103, 'မောင်လာလ်ဟဲ', NULL, '-', 'Level-2', '2009-05-13 00:00:00', 'ကျား', 16, 51, 85, 74, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ခွဲ)စီးစံ', 'က လေး', 'G-6', '2019-2020', NULL),
(1104, 'မောင်လျန်ငိုက်စန်း', NULL, '-', 'Level-2', '2007-06-20 00:00:00', 'ကျား', 16, 51, 85, 74, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'လ(ခွဲ)ချမ်းသာကြီး', 'က လေး', 'G-6', '2019-2020', NULL),
(1105, 'မောင်စွမ်းကိမ်းခိုင်', NULL, '-', 'Level-2', '2008-08-21 00:00:00', 'ကျား', 16, 51, 85, 74, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ယု-ပညာ(ကပက)', 'က လေး', 'G-6', '2019-2020', NULL),
(1106, 'မောင်ဟယ်လဲင် ့ဆာလ်ဖွန်', NULL, '-', 'Level-2', '2009-09-08 00:00:00', 'ကျား', 16, 51, 85, 87, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အိုင်းစတိုင်း (ကပက)', 'က လေး', 'G-6', '2019-2020', NULL),
(1107, 'မောင် ‌ေအာင်မျိုးထွန်း', NULL, '-', 'Level-2', '2007-09-02 00:00:00', 'ကျား', 16, 51, 85, 87, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'လခွဲ မြောင်းလှ', 'ကလေး', 'G-6', '2019-2020', NULL),
(1108, 'မောင်လားကျုံးမန်', NULL, '-', 'Level-2', '2009-04-02 00:00:00', 'ကျား', 16, 51, 85, 87, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ၈', 'ကလေး', 'G-6', '2019-2020', NULL),
(1109, 'မောင် ကျင်  ့ရှင်းငိုက်ပေါင်', NULL, '-', 'Level-2', '2011-05-10 00:00:00', 'ကျား', 16, 51, 85, 87, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ ခိုင်ကမ်း', 'ချင်းပြည်နယ်', 'G-6', '2019-2020', NULL),
(1110, 'မောင် အောင် ဟိန်း မင်း', NULL, '-', 'Level-2', '2011-07-04 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ ခိုင်ကမ်း', 'က လေး', 'G-6', '2019-2020', NULL),
(1111, 'မောင် မြဲခိုင်ထွန်း', NULL, '-', 'Level-2', '2011-06-25 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ ခိုင်ကမ်း', 'က လေး', 'G-6', '2019-2020', NULL),
(1112, 'မောင် ဖြိုးဝေအောင်', NULL, '-', 'Level-2', '2010-06-06 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ရာဇဂြိုလ်)', 'က လေး', 'G - 6', '2019-2020', NULL),
(1113, 'မောင် ဟောက်ရှမ်ခတ်မုန်', NULL, '-', 'Level-2', '2010-03-10 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'မူ(လွန်)၊တောင်ဖီလာ', 'က လေး', 'G - 6', '2019-2020', NULL),
(1114, 'မောင် လွင်မင့်လာလ်', NULL, '-', 'Level-2', '2007-12-04 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'လ(ချမ်းသာကြီး)', 'က လေး', 'G - 6', '2019-2020', NULL),
(1115, 'မောင် ဂျော်စိုင်းရဗန်ရိုထန်း', NULL, '-', 'Level-2', '2011-07-08 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ကြာအင်း', 'က လေး', 'G - 6', '2019-2020', NULL),
(1116, 'မောင် ဇမ်ရှန်းခွေ', NULL, '-', 'Level-2', '2011-09-22 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'လ(သာယာကုန်း)', 'က လေး', 'G - 6', '2019-2020', NULL),
(1117, 'မောင် မန်စောမ်တုန်', NULL, '-', 'Level-2', '2011-07-22 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(စော်ဘွားရေရှင်)', 'က လေး', 'G - 6', '2019-2020', NULL),
(1118, 'မောင် ပြန်ခေါထန်', NULL, '-', 'Level-2', '2010-01-01 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'မူ(လွန်)၊လေးအိမ်စု', 'က လေး', 'G - 6', '2019-2020', NULL),
(1119, 'မောင်လားရွက်ဖဲလား', NULL, '-', 'Level-2', '2009-09-13 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အ မ က-၈', 'က လေး', 'G-6', '2019-2020', NULL),
(1120, 'မောင်ထက်နိုင်ဝင်း', NULL, '-', 'Level-2', '2008-08-12 00:00:00', 'ကျား', 16, 51, 85, 89, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အထက(၆)ကလေး', 'က လေး', 'G-6', '2019-2020', NULL),
(1121, 'မောင်ထွဋ်ဘုန်းလှိုင်', NULL, '-', 'Level-2', '2009-12-19 00:00:00', 'ကျား', 16, 51, 85, 90, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ကံသာယာ(ဘက)', 'က လေး', 'G-6', '2019-2020', NULL),
(1122, 'မောင်ဂျဲမ်ဗန်ကျုံးလျံဘွဲ', NULL, '-', 'Level-2', '2010-10-28 00:00:00', 'ကျား', 16, 51, 85, 90, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အလက(ခွဲ)စံပြ', 'က လေး', 'G-6', '2019-2020', NULL),
(1123, 'မောင်ဇွဲဝေယံထက်', NULL, '-', 'Level-2', '2011-07-16 00:00:00', 'ကျား', 16, 51, 85, 90, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အလက(ခွဲ)စံပြ', 'က လေး', 'G-6', '2019-2020', NULL),
(1124, 'မောင်အောင်ခန့်ဘို', NULL, '-', 'Level-2', '2009-11-01 00:00:00', 'ကျား', 16, 51, 85, 93, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အထကပျဉ်းခုံကြီး', 'က လေး', 'G-6', '2019-2020', NULL),
(1125, 'မောင်လင်းမြတ်', NULL, '-', 'Level-2', '2012-02-22 00:00:00', 'ကျား', 16, 51, 85, 93, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အထကပျဉ်းခုံကြီး', 'က လေး', 'G-6', '2019-2020', NULL),
(1126, 'မောင်ရှင်းခန့်ဦး', NULL, '-', 'Level-2', '2011-06-15 00:00:00', 'ကျား', 16, 51, 85, 76, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'LCEC(ကပက)', 'က လေး', 'Grade-6', '2019-2020', NULL),
(1127, 'မောင်ဘုန်းဝေယံ', NULL, '-', 'Level-2', '2009-02-07 00:00:00', 'ကျား', 16, 51, 85, 76, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အလက-ရှားတော(ကု)', 'က လေး', 'Grade-6', '2019-2020', NULL),
(1128, 'မောင်နန်တုန်းတွောင်', NULL, '-', 'Level-2', '2011-06-02 00:00:00', 'ကျား', 9, 71, 78, 76, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'မူလွန်-မွိုင်ဘင်', 'က လေး', 'Grade-6', '2019-2020', NULL),
(1129, 'မောင်ခိုင်ရှင်းမွင်း', NULL, '-', 'Level-2', '2008-11-18 00:00:00', 'ကျား', 16, 51, 85, 76, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'မူလွန်-ဖက်ယားရေရှင်', 'က လေး', 'Grade-6', '2019-2020', NULL),
(1130, 'မောင်မုန်ခန့်လျန်း', NULL, '-', 'Level-2', '2009-06-02 00:00:00', 'ကျား', 16, 51, 85, 76, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'FLEC(ကပက)', 'က လေး', 'Grade-6', '2019-2020', NULL),
(1131, 'မောင်ရှိုင်းထက်အောင်', NULL, '-', 'Level-2', '2011-11-07 00:00:00', 'ကျား', 16, 51, 85, 76, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'CEC(ကပက)', 'က လေး', 'Grade-6', '2019-2020', NULL),
(1132, 'မောင်နိုင်မင်းဟိန်း', NULL, '-', 'Level-2', '2008-03-02 00:00:00', 'ကျား', 16, 51, 85, 92, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အ.ထ.က(ခွဲ)တော်ဗျင်း', 'ကလေး', 'G-6', '2019-2020', NULL),
(1133, 'မောင်စစ်နိုင်ဇော်', NULL, '-', 'Level-2', '2009-02-09 00:00:00', 'ကျား', 16, 51, 85, 92, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အ.ထ.က(ခွဲ)သာစည်', 'ကလေး', 'G-6', '2019-2020', NULL),
(1134, 'မဗန်နိုင်ထီးယမ်း', NULL, '-', 'Level-2', '2009-07-10 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(၃)ဖလမ်း', 'ကလေး', 'G-6', '2019-2020', NULL),
(1135, 'မမျိုးပပခိုင်', NULL, '-', 'Level-2', '2009-04-13 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အလက-နတ်ကြီးကုန်း', 'ကလေး', 'G-6', '2019-2020', NULL),
(1136, 'မညောင်ချန်ဟွဲ', NULL, '-', 'Level-2', '2008-05-28 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'မူလွန်-ဒိုးဝိုင်းချောင်း', 'ကလေး', 'G-6', '2019-2020', NULL),
(1137, 'မ ချယ်ရီ ကျုံး နယ်ကိမ်', NULL, '-', 'Level-2', '2009-10-05 00:00:00', 'မ', 16, 51, 85, 87, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ ၅', 'ကလေး', 'G-6', '2019-2020', NULL),
(1138, 'မ သျှန်းရဲမ်ကိမ်', NULL, '-', 'Level-2', '2008-11-30 00:00:00', 'မ', 16, 51, 85, 87, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'လ ခွဲ အင်ကြင်း ခုံ', 'ကလေး', 'G-6', '2019-2020', NULL),
(1139, 'မကျင်နီနှင်း ဝေသင်း', NULL, '-', 'Level-2', '2009-03-04 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'လ ခွဲ အင်ကြင်း ခုံ', 'ကလေး', 'G-6', '2019-2020', NULL),
(1140, 'မ‌ဇော်ဒပ်ထန်ငီး', NULL, '-', 'Level-2', '2009-06-01 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အ မ က-၈', 'ကလေး', 'G-6', '2019-2020', NULL),
(1141, 'မ လွန်ခေါလ်ကိမ်', NULL, '-', 'Level-2', '2010-11-30 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'မူ(လွန်)၊လှိုင်သာယာ', 'ကလေး', 'G - 6', '2019-2020', NULL),
(1142, 'မ မြတ်ပုလဲဖြူ', NULL, '-', 'Level-2', '2011-04-21 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'မူ(လွန်)၊လှိုင်သာယာ', 'ကလေး', 'G - 6', '2019-2020', NULL),
(1143, 'မ ဂျဲရ်စီဇိုးနွံပွီးယီး', NULL, '-', 'Level-2', '2009-05-03 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ထောက်ကြန့်)', 'ကလေး', 'G - 6', '2019-2020', NULL),
(1144, 'မ ဗျက်အုပ်ပါရ်', NULL, '-', 'Level-2', '2010-11-17 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ခွဲ)၊ကြို့သုံးပင်', 'ကလေး', 'G - 6', '2019-2020', NULL),
(1145, 'မ ကျိန်ရှန်းနွမ်း', NULL, '-', 'Level-2', '2009-02-23 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ခွဲ)၊ကြို့သုံးပင်', 'ကလေး', 'G - 6', '2019-2020', NULL),
(1146, 'မ ထျန်းဟမ်ပါရ်', NULL, '-', 'Level-2', '2012-01-16 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ခွဲ)၊ကြို့သုံးပင်', 'ကလေး', 'G - 6', '2019-2020', NULL),
(1147, 'မ ပဒုမ္မာ', NULL, '-', 'Level-2', '2010-01-17 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ကြာအင်း', 'ကလေး', 'G - 6', '2019-2020', NULL),
(1148, 'မ သင်းသဇင်မိုး', NULL, '-', 'Level-2', '2010-03-18 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'မူ(လွန်)၊မွန်ထာ', 'ကလေး', 'G - 6', '2019-2020', NULL),
(1149, 'မ ချယ်ရီအောင်', NULL, '-', 'Level-2', '2010-01-12 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'မူ(လွန်)၊မွန်ထာ', 'ကလေး', 'G - 6', '2019-2020', NULL),
(1150, 'မ အာလ်ခွန်ဒိမ်', NULL, '-', 'Level-2', '2010-07-06 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ရာဇဂြိုလ်)', 'ကလေး', 'G - 6', '2019-2020', NULL),
(1151, 'မ အာလ်ခွန်မိုင်', NULL, '-', 'Level-2', '2010-07-06 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ရာဇဂြိုလ်)', 'ကလေး', 'G - 6', '2019-2020', NULL),
(1152, 'မ မန်လင့်ကျိန်', NULL, '-', 'Level-2', '2010-02-26 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ကြို့သုံးပင်)', 'ကလေး', 'G - 6', '2019-2020', NULL),
(1153, 'မ လင်ဒါဗန်လာဒင်ပွီးရီး', NULL, '-', 'Level-2', '2010-02-09 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'မူ(လွန်)၊ဆည်ကြီး', 'ကလေး', 'G - 6', '2019-2020', NULL),
(1154, 'မ ဘွဲ့ထာဒိမ်', NULL, '-', 'Level-2', '2010-06-02 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ခွဲ)၊တောင်ဖီလာ', 'ကလေး', 'G - 6', '2019-2020', NULL),
(1155, 'မ ရာချဲလ်ရွှေလွန်ပါရ်', NULL, '-', 'Level-2', '2010-08-09 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'လ(ခွဲ)၊ကြာအင်း', 'ကလေး', 'G - 6', '2019-2020', NULL),
(1156, 'မ ဗျက်ထာခွန်', NULL, '-', 'Level-2', '2010-12-14 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'လ(ခွဲ)၊ကြာအင်း', 'ကလေး', 'G - 6', '2019-2020', NULL),
(1157, 'မ နဲမ်ဒိတ်ကျိန်', NULL, '-', 'Level-2', '2010-07-29 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ခွဲ)၊တောင်ဖီလာ', 'ကလေး', 'G - 6', '2019-2020', NULL),
(1158, 'မ လမ်းခန့်ထဲမ်း', NULL, '-', 'Level-2', '2010-07-03 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ရာဇဂြိုလ်)', 'ကလေး', 'G - 6', '2019-2020', NULL),
(1159, 'မ ကြည်ရွှန်းလဲ့အောင်', NULL, '-', 'Level-2', '2010-03-02 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ရာဇဂြိုလ်)', 'ကလေး', 'G - 6', '2019-2020', NULL),
(1160, 'မ ဖီဘီမွိုင်း', NULL, '-', 'Level-2', '2009-01-31 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ခွဲ)၊သာယာကုန်း', 'ကလေး', 'G - 6', '2019-2020', NULL),
(1161, 'မ ပြောင်ရှန်းမွန်း', NULL, '-', 'Level-2', '2007-08-08 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ခွဲ)၊ညောင်ကုန်း', 'ကလေး', 'G - 6', '2019-2020', NULL),
(1162, 'မ နီလဲင်ကီးလ်', NULL, '-', 'Level-2', '2010-11-24 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ခွဲ)၊တောင်ဖီလာ', 'ကလေး', 'G - 6', '2019-2020', NULL),
(1163, 'မ ချန်ထနယ်', NULL, '-', 'Level-2', '2009-10-31 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'လ(ခွဲ)၊ စီးစံ', 'ကလေး', 'G - 6', '2019-2020', NULL),
(1164, 'မဆုလင်းလက်', NULL, '-', 'Level-2', '2010-04-03 00:00:00', 'မ', 16, 51, 85, 89, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အမက(၆)မုံရွာ', 'ကလေး', 'G-6', '2019-2020', NULL),
(1165, 'မနွေးနွေးလှိုင်', NULL, '-', 'Level-2', '2008-08-02 00:00:00', 'မ', 16, 51, 85, 89, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အထက(ခွဲ)သာစည်', 'ကလေး', 'G-6', '2019-2020', NULL),
(1167, 'မသင်းသင်းမြတ်', NULL, '-', 'Level-2', '2011-06-23 00:00:00', 'မ', 16, 51, 85, 90, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'မူလွန်-ချင်းဆိုင်', 'ကလေး', 'G-6 အောင်', '2019-2020', NULL),
(1168, 'မကြည်ဖြူရှင်းသန့်', NULL, '-', 'Level-2', '2011-07-18 00:00:00', 'မ', 16, 51, 85, 90, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'မူလွန်-ချင်းဆိုင်', 'ကလေး', 'G-6 အောင်', '2019-2020', NULL),
(1169, 'မပြည့်ဖူးစံ', NULL, '-', 'Level-2', '2010-11-15 00:00:00', 'မ', 16, 51, 85, 90, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အလက(ခွဲ)စံပြ', 'ကလေး', 'G-6 အောင်', '2019-2020', NULL),
(1170, 'မမိုးမြင့်စန္ဒီ', NULL, '-', 'Level-2', '2012-06-05 00:00:00', 'မ', 16, 51, 85, 90, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အလက(ခွဲ)စံပြ', 'ကလေး', 'G-6 အောင်', '2019-2020', NULL),
(1171, 'မစိုးကလျာဝင်း', NULL, '-', 'Level-2', '2011-09-20 00:00:00', 'မ', 16, 51, 85, 90, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အလက(ခွဲ)စံပြ', 'ကလေး', 'G-6 အောင်', '2019-2020', NULL),
(1172, 'မအိရွှေစင်ထွန်း', NULL, '-', 'Level-2', '2012-04-15 00:00:00', 'မ', 16, 51, 85, 90, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'LCEC(ကပက)ကလေး', 'ကလေး', 'G-6 အောင်', '2019-2020', NULL),
(1173, 'မဟန်နီဇော်', NULL, '-', 'Level-2', '2011-08-16 00:00:00', 'မ', 16, 51, 85, 90, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အောင်ရွာ(ဘက)', 'ကလေး', 'G-6 အောင်', '2019-2020', NULL),
(1174, 'မမျိုးမျိုးမြင့်စံ', NULL, '-', 'Level-2', '2011-02-06 00:00:00', 'မ', 16, 51, 85, 90, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အောင်ရွာ(ဘက)', 'ကလေး', 'G-6 အောင်', '2019-2020', NULL),
(1175, 'မဆောင်းနှင်းဖြူ', NULL, '-', 'Level-2', '2008-10-11 00:00:00', 'မ', 16, 51, 85, 90, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အထက(၁)ကလေး', 'ကလေး', 'G-6 အောင်', '2019-2020', NULL),
(1176, 'မဆုပြည့်ပြည့်ထွန်း', NULL, '-', 'Level-2', '2011-06-17 00:00:00', 'မ', 16, 51, 85, 90, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အထက-စခန်းကြီး', 'ကလေး', 'G-6 အောင်', '2019-2020', NULL),
(1177, 'မဧပရယ်ဏီငြိမ်း', NULL, '-', 'Level-2', '2009-02-04 00:00:00', 'မ', 16, 51, 85, 93, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အထကပျဉ်းခုံကြီး', 'ကလေး', 'G-6', '2019-2020', NULL),
(1178, 'မရှင်းကဗျာဦး', NULL, '-', 'Level-2', '2009-02-04 00:00:00', 'မ', 16, 51, 85, 93, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အထကပျဉ်းခုံကြီး', 'ကလေး', 'G-6', '2019-2020', NULL),
(1179, 'မစိုစန္ဒာလင်း', NULL, '-', 'Level-2', '2008-10-29 00:00:00', 'မ', 16, 51, 85, 76, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ပညာရွှေနန်းတော်\n(ကပက)', 'ကလေး', 'Grade-6', '2019-2020', NULL),
(1180, 'မကျင်နွမ်းညောင်', NULL, '-', 'Level-2', '2008-05-12 00:00:00', 'မ', 16, 56, 90, 76, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အထက-ခမ်းပါတ်', 'ကလေး', 'Grade-6', '2019-2020', NULL),
(1181, 'မလွန်ကောမ်းမွောင်', NULL, '-', 'Level-2', '2011-06-02 00:00:00', 'မ', 16, 56, 90, 76, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'SBC(ကပက)', 'ကလေး', 'Grade-6', '2019-2020', NULL),
(1182, 'မဒိမ်လင့်ဟွဲ', NULL, '-', 'Level-2', '2012-03-23 00:00:00', 'မ', 16, 56, 90, 76, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'SBC(ကပက)', 'ကလေး', 'Grade-6', '2019-2020', NULL),
(1183, 'မဇင်ဇင်ဝင်း', NULL, '-', 'Level-2', '2008-12-01 00:00:00', 'မ', 16, 51, 85, 76, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အလက-ဥယျာဉ်', 'ကလေး', 'Grade-6', '2019-2020', NULL),
(1184, 'မအေးချမ်းမိုး', NULL, '-', 'Level-2', '2011-05-22 00:00:00', 'မ', 16, 51, 85, 76, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အထက-စခန်းကြီး', 'ကလေး', 'Grade-6', '2019-2020', NULL);
INSERT INTO `students` (`id`, `student_name`, `photo`, `nrc`, `level`, `dob`, `gender`, `regions_state_id`, `distinct_id`, `township_id`, `school_info_id`, `created_at`, `updated_at`, `last_attended_school_name`, `last_attended_school_township`, `last_attended_school_grade`, `last_attended_school_year`, `remark`) VALUES
(1185, 'မချိုမာဌေး', NULL, '-', 'Level-2', '2008-07-20 00:00:00', 'မ', 16, 51, 85, 92, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'မူလွန်-မြို့သာ', 'ကလေး', 'G-6', '2019-2020', NULL),
(1186, 'မယုယုမြတ်', NULL, '-', 'Level-2', '2010-01-04 00:00:00', 'မ', 16, 51, 85, 92, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အ.ထ.က(ခွဲ)ကြာအင်း', 'ကလေး', 'G-6', '2019-2020', NULL),
(1187, 'မရဲမ်ဇဒိမ်', NULL, '-', 'Level-2', '2007-12-31 00:00:00', 'မ', 16, 51, 85, 92, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အ.ထ.မ(ခွဲ)သံဖို', 'ကလေး', 'G-6', '2019-2020', NULL),
(1188, 'မသဲအိဖြူ', NULL, '-', 'Level-2', '2008-03-14 00:00:00', 'မ', 16, 51, 85, 92, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အ.ထ.က(ခွဲ)တမာပင်ခွ', 'ကလေး', 'G-6', '2019-2020', NULL),
(1189, 'မမေသူကျော်', NULL, '-', 'Level-2', '2008-09-04 00:00:00', 'မ', 16, 51, 85, 92, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အ.ထ.က(ခွဲ)တမာပင်ခွ', 'ကလေး', 'G-6', '2019-2020', NULL),
(1190, 'မောင်ဗျက်နိုင်လျန်', NULL, '-', 'Level-3', '2008-03-16 00:00:00', 'ကျား', 16, 51, 85, 74, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(၂)ဖလမ်း', 'ကလေး', 'G-7', '2019-2020', NULL),
(1191, 'မောင်ထျန်အုပ်ထန်း', NULL, '-', 'Level-3', '2008-05-13 00:00:00', 'ကျား', 16, 51, 85, 74, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အလက-ဒုမန်း', 'ကလေး', 'G-7', '2019-2020', NULL),
(1192, 'မောင်ဟွမ်လျန်ဆန်း', NULL, '-', 'Level-3', '2008-08-29 00:00:00', 'ကျား', 16, 51, 85, 74, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ခွဲ)အဲန်မွန်ပီး', 'ကလေး', 'G-7', '2019-2020', NULL),
(1193, 'မောင်ဝေယံငြိမ်း', NULL, '-', 'Level-3', '2010-05-21 00:00:00', 'ကျား', 16, 51, 85, 74, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'Grace-ကပက', 'ကလေး', 'G-7', '2019-2020', NULL),
(1194, 'မောင်ဟွေလွန်ထန်း', NULL, '-', 'Level-3', '2008-11-19 00:00:00', 'ကျား', 16, 51, 85, 74, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အလကငါမှာလ်', 'ကလေး', 'G-7', '2019-2020', NULL),
(1195, 'မောင်ဇအုပ်ဇမွေး', NULL, '-', 'Level-3', '2009-02-26 00:00:00', 'ကျား', 16, 51, 85, 74, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အလကငါမှာလ်', 'က လေး', 'G-7', '2019-2020', NULL),
(1196, 'မောင်ဆုလျန်ပြန်း', NULL, '-', 'Level-3', '2009-01-01 00:00:00', 'ကျား', 16, 51, 85, 74, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အလကငါမှာလ်', 'က လေး', 'G-7', '2019-2020', NULL),
(1197, 'မောင်ဗန်လားဆောင်း‌ဒေါင်းကိမ်', NULL, '-', 'Level-3', '2008-08-10 00:00:00', 'ကျား', 16, 51, 85, 87, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အထက လက်ပံ‌ချောင်း', 'က လေး', 'G-7', '2019-2020', NULL),
(1198, 'မောင်လားလျံဟဲ', NULL, '-', 'Level-3', '2008-09-18 00:00:00', 'ကျား', 16, 51, 85, 87, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ပျဉ်း ခုံ ကြီး', 'က လေး', 'G-7', '2019-2020', NULL),
(1199, 'မောင်မား‌ဆော်‌ဒေါင်းဆန်းငါ', NULL, '-', 'Level-3', '2009-11-07 00:00:00', 'ကျား', 16, 51, 85, 87, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အ မက ၁၂', 'ကလေး', 'G-7', '2019-2020', NULL),
(1200, 'မောင်ဗန်လျံ ‌ထောမ်း', NULL, '-', 'Level-3', '2009-10-04 00:00:00', 'ကျား', 16, 51, 85, 87, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အထက လက်ပံ‌ချောင်း', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1201, 'မောင် လားချန်ဟီးမာ', NULL, '-', 'Level-3', '2008-04-23 00:00:00', 'ကျား', 16, 51, 85, 87, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အ ထက ၅', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1202, 'မောင်ထက်နိုင်‌ကျော်', NULL, '-', 'Level-3', '2009-12-19 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ-ရာဇဂြို', 'က လေး', 'G - 8', '2019-2020', NULL),
(1203, 'မောင် ဟိန်း ခန် ကျော်', NULL, '-', 'Level-3', '2010-05-04 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'အားမာန်(ကပက)', 'က လေး', 'G - 7', '2019-2020', NULL),
(1204, 'မောင် ‌ကောင်းထက်အောင်', NULL, '-', 'Level-3', '2015-08-03 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'တက္ကသိုလ်မုခ်ဦး', 'က လေး', 'G - 7', '2019-2020', NULL),
(1205, 'မောင် ‌တွောင်းရှန်း မုန်', NULL, '-', 'Level-3', '2008-10-23 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'မူ(လွန်)၊လှိုင်သာယာ', 'က လေး', 'G - 7', '2019-2020', NULL),
(1206, 'မောင် မိုးထက်စံ', NULL, '-', 'Level-3', '2010-06-03 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'မူ(လွန်)၊လှိုင်သာယာ', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1207, 'မောင် ထန်ခန့်ခွါလ်', NULL, '-', 'Level-3', '2010-09-20 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ခွဲ)၊ကြို့သုံးပင်', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1208, 'မောင် ကမ်းရှန်းအောင်', NULL, '-', 'Level-3', '2009-08-12 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'မူ(လွန်)၊ဒိုးနွယ်', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1209, 'မောင် ဖြိုးသန့်ထိုက်', NULL, '-', 'Level-3', '2009-12-12 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'မူ(လွန်)၊ဒိုးနွယ်', 'က လေး', 'G - 7', '2019-2020', NULL),
(1210, 'မောင် မျိုးသန့်ထိုက်', NULL, '-', 'Level-3', '2009-12-12 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ညောင်ကုန်း)', 'က လေး', 'G - 7', '2019-2020', NULL),
(1211, 'မောင် ကျုံးလျန်ဘွဲ့', NULL, '-', 'Level-3', '2010-06-23 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'လ(သာယာကုန်း)', 'က လေး', 'G - 7', '2019-2020', NULL),
(1212, 'မောင် နိတ်လျန်ခိမ်း', NULL, '-', 'Level-3', '2010-10-17 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ခွဲ)၊ကြို့သုံးပင်', 'က လေး', 'G - 7', '2019-2020', NULL),
(1213, '‌မောင် ကပ်ဒိတ်လျန်း', NULL, '-', 'Level-3', '2011-12-29 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ပြည်တော်သာ)', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1214, 'မောင် မန်ဒို့ပေါင်', NULL, '-', 'Level-3', '2012-02-05 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ညောင်ကုန်း)', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1215, 'မောင် ထန်ရှင်းမုန်', NULL, '-', 'Level-3', '2009-07-08 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ခွဲ)၊ကြို့သုံးပင်', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1216, 'မောင် ကျင့်ရှင်းတွောင်', NULL, '-', 'Level-3', '2010-04-08 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ခွဲ)၊မွန်းလိုင်', 'က လေး', 'G - 8', '2019-2020', NULL),
(1217, 'မောင် မန်ခေါလ်မုန်', NULL, '-', 'Level-3', '2007-09-09 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'မူ(လွန်)၊တောင်ဖီလာ', 'က လေး', 'G - 8', '2019-2020', NULL),
(1218, 'မောင် လာလ်ချန်ဒမ်', NULL, '-', 'Level-3', '2009-07-14 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ထိုမာ)', 'က လေး', 'G - 8', '2019-2020', NULL),
(1219, 'မောင် ဖြိုးပြည့်ကျော်', NULL, '-', 'Level-3', '2009-10-08 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(သာစည်)', 'က လေး', 'G - 8', '2019-2020', NULL),
(1220, 'မောင် လျန်းမွင်းတွောင်', NULL, '-', 'Level-3', '2008-08-11 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(သာစည်)', 'ကလေး', 'G - 8', '2019-2020', NULL),
(1221, 'မောင် လင်းထူးစံ', NULL, '-', 'Level-3', '2006-08-29 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(သာစည်)', 'ကလေး', 'G - 8', '2019-2020', NULL),
(1222, 'မောင် ဧလိရှဲလားရင့်လှူး', NULL, '-', 'Level-3', '2006-06-21 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(ခွဲ)၊ မွန်းလိုင်', 'ကလေး', 'G - 8', '2019-2020', NULL),
(1223, 'မောင် ဆန်ရှန်းထန်', NULL, '-', 'Level-3', '2009-08-29 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:45', '2026-01-20 01:55:45', 'ထ(သာစည်)', 'က လေး', 'G - 8', '2019-2020', NULL),
(1224, 'မောင်ဂိုဆွမ်းပြောင်', NULL, '-', 'Level-3', '2006-10-05 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'ထ(ခွဲ)၊ ကြို့သုံးပင်', 'က လေး', 'G - 8', '2019-2020', NULL),
(1225, 'မောင် လန့်ခန့်ဟောက်', NULL, '-', 'Level-3', '2008-02-16 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'လ(ကြာအင်း)', 'က လေး', 'G-8', '2019-2020', NULL),
(1226, 'မောင် စမူအဲလ်', NULL, '-', 'Level-3', '2008-06-30 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'လ(ကြာအင်း)', 'က လေး', 'G-8', '2019-2020', NULL),
(1227, 'မောင် ကျုံးဘိခ်လျန်', NULL, '-', 'Level-3', '2008-11-13 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'လ(ကြာအင်း)', 'ကလေး', 'G-8', '2019-2020', NULL),
(1228, 'မောင် ထန်ဖောန့်လျန်း', NULL, '-', 'Level-3', '2008-01-19 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'မူ(လွန်)၊လှိုင်သာယာ', 'ကလေး', 'G -8', '2019-2020', NULL),
(1229, 'မောင် လိန်းဂေ', NULL, '-', 'Level-3', '2009-04-28 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'ထ(ပြည်တော်သာ)', 'ကလေး', 'G-8', '2019-2020', NULL),
(1230, 'င်စောလမွန်သျှန်းခန်ဆန်း', NULL, '-', 'Level-3', '2009-01-01 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'ထ(ကြို့သုံးပင်)', 'က လေး', 'G-8', '2019-2020', NULL),
(1231, 'မောင်ချမ်းမြေ့အောင်', NULL, '-', 'Level-3', '2011-01-01 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'ထ(ရာဇဂြိုလ်)', 'က လေး', 'G-8', '2019-2020', NULL),
(1232, 'မောင်ပြည့်ဖြိုးကျော်', NULL, '-', 'Level-3', '2008-09-22 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'ထ(ရာဇဂြိုလ်)', 'က လေး', 'G-8', '2019-2020', NULL),
(1233, 'မောင်ရှိုင်းခန့်', NULL, '-', 'Level-3', '2008-06-15 00:00:00', 'ကျား', 16, 51, 85, 128, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'ထ(ရာဇဂြိုလ်)', 'က လေး', 'G-8', '2019-2020', NULL),
(1234, 'မောင်ဟိန်းခန့်ကျော်', NULL, '-', 'Level-3', '2010-05-04 00:00:00', 'ကျား', 16, 51, 85, 89, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'အားမာန်(ကပက)ကလေး', 'ကလေး', 'G-7', '2019-2020', NULL),
(1235, 'မောင်ဟိန်းထက်အောင်', NULL, '-', 'Level-3', '2007-11-25 00:00:00', 'ကျား', 16, 51, 85, 90, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'အထက(၆)ကလေး', 'ကလေး', 'G-7', '2019-2020', NULL),
(1236, 'မောင်ထူးဝေအောင်', NULL, '-', 'Level-3', '2007-08-26 00:00:00', 'ကျား', 16, 51, 85, 90, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'အထက(၆)ကလေး', 'ကလေး', 'G-7', '2019-2020', NULL),
(1237, 'မောင်ဇော်ဝင်းထက်', NULL, '-', 'Level-3', '2007-08-22 00:00:00', 'ကျား', 16, 51, 85, 90, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'အထက(၆)ကလေး', 'က လေး', 'G-7', '2019-2020', NULL),
(1238, 'မောင်မြတ်ကျော်', NULL, '-', 'Level-3', '2007-10-10 00:00:00', 'ကျား', 16, 51, 85, 90, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'အထက(၆)ကလေး', 'က လေး', 'G-7', '2019-2020', NULL),
(1239, 'မောင်မင်းမော်ခန့်', NULL, '-', 'Level-3', '2007-10-21 00:00:00', 'ကျား', 16, 51, 85, 90, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'အထက(၆)ကလေး', 'က လေး', 'G-7', '2019-2020', NULL),
(1240, 'မောင်လွှမ်းမြင့်မိုရ်', NULL, '-', 'Level-3', '2009-03-02 00:00:00', 'ကျား', 16, 51, 85, 90, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'အထက-လက်ပံချောင်း', 'က လေး', 'G-6 ဟောင်း', '2019-2020', NULL),
(1241, 'မောင်လရောဝင်း', NULL, '-', 'Level-3', '2008-03-06 00:00:00', 'ကျား', 16, 51, 85, 90, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'အထက(၁)ကလေး', 'ကလေး', 'G-6 ဟောင်း', '2019-2020', NULL),
(1242, 'မောင်ကပ်ရှင်းခိုင်', NULL, '-', 'Level-3', '2007-08-20 00:00:00', 'ကျား', 16, 51, 85, 90, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'အမက(၁၄)ကလေး', 'ကလေး', 'G-6 ဟောင်း', '2019-2020', NULL),
(1243, 'မောင်ဝိုင်းလျှံခ', NULL, '-', 'Level-3', '2010-07-07 00:00:00', 'ကျား', 16, 51, 85, 93, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'အထက-စည်လွောင်', 'ကလေး', 'Grade-7', '2019-2020', NULL),
(1244, 'မောင်ညီညီမင်းထွဋ်', NULL, '-', 'Level-3', '2007-10-06 00:00:00', 'ကျား', 16, 51, 85, 93, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'အထက(ခွဲ)အလက(၆)', 'က လေး', 'Grade-8', '2019-2020', NULL),
(1245, 'မောင်ဆိုင်းလတ်ဗန်ဘွေဒေါ့', NULL, '-', 'Level-3', '2009-04-02 00:00:00', 'ကျား', 16, 51, 85, 93, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'အထက-လက်ပံချောင်း', 'က လေး', 'Grade-7', '2019-2020', NULL),
(1247, 'မောင်ရဲမာန်ကျော်', NULL, '-', 'Level-3', '2008-03-05 00:00:00', 'ကျား', 16, 51, 85, 76, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'အလက-ကိုင်း', 'က လေး', 'Grade-7', '2019-2020', NULL),
(1248, 'မောင်ဝေဖြိုးသန့်', NULL, '-', 'Level-3', '2009-05-13 00:00:00', 'ကျား', 16, 51, 85, 76, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'အထက-ထိုမာ', 'က လေး', 'Grade-7', '2019-2020', NULL),
(1249, 'မောင်ကောင်းခန့်ဇော်', NULL, '-', 'Level-3', '2011-01-10 00:00:00', 'ကျား', 16, 51, 85, 92, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'LCEC', 'ကလေး', 'G-7', '2019-2020', NULL),
(1250, 'မောင်မြတ်သော်တာကျော်', NULL, '-', 'Level-3', '2009-10-06 00:00:00', 'ကျား', 16, 51, 85, 92, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'Excellent ကပက', 'ကလေး', 'G-7', '2019-2020', NULL),
(1251, 'မောင်ဇေယျာမင်းထက်', NULL, '-', 'Level-3', '2009-06-10 00:00:00', 'ကျား', 16, 51, 85, 92, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'အ.လ.ကဒိုးနွယ်', 'ကလေး', 'G-7', '2019-2020', NULL),
(1252, 'မောင်ဖြိုးသန့်ဇင်', NULL, '-', 'Level-3', '2009-05-19 00:00:00', 'ကျား', 16, 51, 85, 92, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'အ.လ.ကဒိုးနွယ်', 'ကလေး', 'G-7', '2019-2020', NULL),
(1253, 'မောင်ဇွဲအောင်ဆက်', NULL, '-', 'Level-3', '2009-03-30 00:00:00', 'ကျား', 16, 51, 85, 92, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'ရွှေလမင်း', 'ကလေး', 'G-7', '2019-2020', NULL),
(1254, 'မောင်လပြည့်တင်ဝင်း', NULL, '-', 'Level-3', '2010-01-07 00:00:00', 'ကျား', 16, 51, 85, 92, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'အ.ထ.က (၁)', 'ကလေး', 'G-7', '2019-2020', NULL),
(1255, 'မောင်ဇွဲခန့်ထည်', NULL, '-', 'Level-3', '2009-05-10 00:00:00', 'ကျား', 16, 51, 85, 92, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'အ.လ.က(၃)', 'ကလေး', 'G-7', '2019-2020', NULL),
(1256, 'မောင်ဖြိုးသုတအောင်', NULL, '-', 'Level-3', '2010-08-19 00:00:00', 'ကျား', 16, 51, 85, 92, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'အ.လ.က(၃)', 'ကလေး', 'G-7', '2019-2020', NULL),
(1257, 'မမော်နီကာလွန်ရှန်းရှာမ်', NULL, '-', 'Level-3', '2010-02-18 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'စာပန်းအိမ်(ကပက)', 'ကလေး', 'G-7', '2019-2020', NULL),
(1258, 'မလာလ်မွာန်ပါးရ်အီး', NULL, '-', 'Level-3', '2007-11-17 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'ထ(ခွဲ)အဲန်မွန်ပီး', 'ကလေး', 'G-7', '2019-2020', NULL),
(1259, 'မရှန်းဒင်မွယ်', NULL, '-', 'Level-3', '2010-03-11 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'Grace-ကပက', 'ကလေး', 'G-7', '2019-2020', NULL),
(1260, 'မလျန်ဒိတ်ဆုန်', NULL, '-', 'Level-3', '2007-09-07 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'အလက(ခွဲ)အမက(၈)ကလေး', 'ကလေး', 'G-7', '2019-2020', NULL),
(1261, 'မကိမ်းနိုင်ထျန်း', NULL, '-', 'Level-3', '2009-01-24 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'အလက-ငါမှာလ်', 'ကလေး', 'G-7', '2019-2020', NULL),
(1262, 'မယွန်းရတီနွယ်', NULL, '-', 'Level-3', '2008-11-19 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'အထက-ထောက်ကြန့်', 'ကလေး', 'G-7', '2019-2020', NULL),
(1263, 'မဆွေဇင်ဝင်း', NULL, '-', 'Level-3', '2008-02-13 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'လ(ခွဲ)မြောင်းလှ', 'ကလေး', 'G-7', '2019-2020', NULL),
(1264, 'မဇင့််ဒိတ်ဆန်း', NULL, '-', 'Level-3', '2009-09-08 00:00:00', 'မ', 16, 51, 85, 74, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'အလက-မွန်းလိုင်', 'ကလေး', 'G-7', '2019-2020', NULL),
(1265, 'မ ‌ညောင်လော့ကျိန်', NULL, '-', 'Level-3', '2009-10-06 00:00:00', 'မ', 16, 51, 85, 87, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'ထ ၅', 'ကလေး', 'G-7', '2019-2020', NULL),
(1266, 'မ လား မွန် ပွီး ရီး', NULL, '-', 'Level-3', '2009-03-28 00:00:00', 'မ', 16, 51, 85, 87, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'ထ ၅', 'ကလေး', 'G-7', '2019-2020', NULL),
(1267, 'မ လား ကျဲ ရ် အီ ယန်း', NULL, '-', 'Level-3', '2008-12-15 00:00:00', 'မ', 16, 51, 85, 87, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'ထ ၅', 'ကလေး', 'G-7', '2019-2020', NULL),
(1268, 'မ လဲမ်ဒိကိမ်', NULL, '-', 'Level-3', '2008-09-30 00:00:00', 'မ', 16, 51, 85, 87, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'အ ထ က လက်ပံ‌‌ချောင်း', 'ကလေး', 'G-7', '2019-2020', NULL),
(1269, 'မ ‌ဟောက်ဟူဟွဲ', NULL, '-', 'Level-3', '2010-08-28 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:55:46', '2026-01-20 01:55:46', 'ထ ၄', 'ကလေး', 'G-7', '2019-2020', NULL),
(1270, 'မ ဒိမ် စန်း နှဲမ်း', NULL, '-', 'Level-3', '2010-01-26 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:08', '2026-01-20 01:56:08', 'အိုင်းစတိုင်း ကပတ', 'ကလေး', 'G-7', '2019-2020', NULL),
(1271, 'မ ဗန် လာလ် မွှာက်', NULL, '-', 'Level-3', '2009-06-27 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:08', '2026-01-20 01:56:08', 'ထခွဲ-လ-၁', 'ကလေး', 'G-7', '2019-2020', NULL),
(1272, 'မကျိန် ဟောက်မန်း', NULL, '-', 'Level-3', '2008-03-12 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:08', '2026-01-20 01:56:08', 'အိုင်းစတိုင်း ကပတ', 'ကလေး', 'G-7', '2019-2020', NULL),
(1273, 'မလင်းလဲ ့‌ေ ဖွး', NULL, '-', 'Level-3', '2009-03-02 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:08', '2026-01-20 01:56:08', 'ကံသာ ယာ (ဘက)', 'က လေး', 'G-7', '2019-2020', NULL),
(1274, 'မ ယမင်း လှိုင်', NULL, '-', 'Level-3', '2009-02-28 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:08', '2026-01-20 01:56:08', 'ကံသာ ယာ (ဘက)', 'က လေး', 'G-7', '2019-2020', NULL),
(1275, 'မ မန်းဟောက်ဟုန်', NULL, '-', 'Level-3', '2010-11-23 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:08', '2026-01-20 01:56:08', 'မူ(လွန်)၊လှိုင်သာယာ', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1276, 'မ လားနွန်မွေး', NULL, '-', 'Level-3', '2010-03-02 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:08', '2026-01-20 01:56:08', 'မူ(လွန်)၊လှိုင်သာယာ', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1277, 'မ ဇိုဒစ်ခရစ်နွန်အီယန်း', NULL, '-', 'Level-3', '2008-08-10 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:08', '2026-01-20 01:56:08', 'ထ(ထောက်ကြန့်)', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1278, 'မ မန်အစ်နွမ်း', NULL, '-', 'Level-3', '2008-09-27 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:08', '2026-01-20 01:56:08', 'လ(မြစိမ်း)', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1279, 'မ ဆွေးနှဲမ်သီယံ', NULL, '-', 'Level-3', '2009-05-04 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:08', '2026-01-20 01:56:08', 'မူ(လွန်)၊လှိုင်သာယာ', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1280, 'မ ငွန်နိုင်ကျဲရ်', NULL, '-', 'Level-3', '2010-10-01 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:08', '2026-01-20 01:56:08', 'လ(ခွဲ)၊ချောင်းခွ', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1281, 'မ ယုယုဖြိုး', NULL, '-', 'Level-3', '2009-04-28 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(နတ်ချောင်း)', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1282, 'မ သျှန်းနွမ်တီလ်', NULL, '-', 'Level-3', '2010-01-11 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'လ(ခွဲ)၊ချောင်းခွ', 'က လေး', 'G - 7', '2019-2020', NULL),
(1283, 'မ ဇိုးရှင်းဟွဲ', NULL, '-', 'Level-3', '2010-02-16 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ခွဲ)၊ စောဘွားရေရှင်', 'က လေး', 'G - 7', '2019-2020', NULL),
(1284, 'မ ကြောင်ရှန်းဟွဲ့', NULL, '-', 'Level-3', '2010-04-27 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ခွဲ)၊ စောဘွားရေရှင်', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1285, 'မ မန်းရှန်းဟွေ့မွောင်', NULL, '-', 'Level-3', '2010-05-20 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ခွဲ)၊ စောဘွားရေရှင်', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1286, 'မ မေရေလားလ်ရင့်ပါရ်', NULL, '-', 'Level-3', '2007-11-18 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(လက်ပံချောင်း)', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1287, 'မ နဲမ်ရှန်းဒိတ်', NULL, '-', 'Level-3', '2010-11-05 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'မူ(လွန်)၊တောင်ဖီလာ', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1288, 'မ ဒွန်ရှန်ရှမ်', NULL, '-', 'Level-3', '2010-09-20 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ရာဇဂြိုလ်)', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1289, 'မ ညောင်ကျိန်ဟွဲနဲမ်း', NULL, '-', 'Level-3', '2009-04-22 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'မူ(လွန်)၊ပြည်တော်သာ', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1290, 'မ လျန်းရှန်းခေါမ်း', NULL, '-', 'Level-3', '2010-03-29 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ခွဲ)၊ မွန်းလိုင်', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1291, 'မ ဝိုင်းစုငယ်', NULL, '-', 'Level-3', '2009-03-01 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ရာဇဂြိုလ်)', 'က လေး', 'G - 7', '2019-2020', NULL),
(1292, 'မ ကျိန်ရှင်းဟွဲ', NULL, '-', 'Level-3', '2009-03-22 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ခွဲ)၊ ကြို့သုံးပင်', 'က လေး', 'G - 7', '2019-2020', NULL),
(1293, 'မ ကျိန်စန်းခွေ', NULL, '-', 'Level-3', '2008-09-30 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ထောက်ကြန့်)', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1294, 'မ စောနိုင်ရဲမ်', NULL, '-', 'Level-3', '2009-04-24 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'လ(ခွဲ)၊ချောင်းခွ', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1295, 'မ မန်းငိုက်ဟောက်', NULL, '-', 'Level-3', '2010-03-12 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(သာစည်)', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1296, 'မ လာလ်နယ်ကိမ်း', NULL, '-', 'Level-3', '2011-11-03 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'မူ(လွန်)၊တောင်ဖီလာ', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1297, 'မ ယွန်းစန်းပန်း', NULL, '-', 'Level-3', '2011-05-02 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'လ(ခွဲ)၊ချောင်းခွ', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1298, 'မ မန်လမ့်ကျောင်', NULL, '-', 'Level-3', '2011-09-01 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ပြည်တော်သာ)', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1299, 'မ မာဂရက်စ်ဆွေးထလဲင်တီလ်', NULL, '-', 'Level-3', '2011-05-20 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'မူ(လွန်)၊ရှားတော', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1300, 'မ ရဲမ်းလှယ်ခိမ်', NULL, '-', 'Level-3', '2011-06-27 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'မူ(လွန်)၊ရှားတော', 'က လေး', 'G - 7', '2019-2020', NULL),
(1301, 'မ ဗျက်လဲင်ဆုန်', NULL, '-', 'Level-3', '2010-11-07 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'မူ(လွန်)၊ရှားတော', 'က လေး', 'G - 7', '2019-2020', NULL),
(1302, 'မ အွဲဒိတ်ရှာမ်', NULL, '-', 'Level-3', '2010-11-08 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ခွဲ)၊ပြည်တော်သာ', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1303, 'မ ဗန်လားခုပ်သီးအီး', NULL, '-', 'Level-3', '2009-07-16 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ရာဇဂြိုလ်)', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1304, 'မ ဟွေ့ဆန်ကိမ်း', NULL, '-', 'Level-3', '2008-11-03 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'လ(နဟာနွဲ)', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1305, 'မ ကိမ်ခန့်နွမ်း', NULL, '-', 'Level-3', '2008-07-10 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ခွဲ)၊ ကြို့သုံးပင်', 'ကလေး', 'G - 7', '2019-2020', NULL),
(1306, 'မ ကျိန်နွမ်းဝုန်', NULL, '-', 'Level-3', '2010-12-13 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'မူ(လွန်)၊လှိုင်သာယာ', 'ကလေး', 'G - 8', '2019-2020', NULL),
(1307, 'မ ဗန်လားလှိမ်ပွီးရီး', NULL, '-', 'Level-3', '2009-05-01 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'မူ(လွန်)၊လှိုင်သာယာ', 'ကလေး', 'G - 8', '2019-2020', NULL),
(1308, 'မ ညောင်ရှန်းနွမ်း', NULL, '-', 'Level-3', '2009-01-31 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(သံဖို)', 'ကလေး', 'G - 8', '2019-2020', NULL),
(1309, 'မ ဒုလျံသိန်း', NULL, '-', 'Level-3', '2010-03-27 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ခွဲ)၊ကြို့သုံးပင်', 'က လေး', 'G - 8', '2019-2020', NULL),
(1310, 'မ ဒုလှယ်ဆုန်း', NULL, '-', 'Level-3', '2009-03-02 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'လ(ဟားခါးလေး)', 'က လေး', 'G - 8', '2019-2020', NULL),
(1311, 'မ ဒိမ်ဒိတ်ကိမ်း', NULL, '-', 'Level-3', '2008-01-16 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'လ(သာယာကုန်း)', 'ကလေး', 'G - 8', '2019-2020', NULL),
(1312, 'မ ဒွန်လျန်နွမ်', NULL, '-', 'Level-3', '2010-08-16 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ခွဲ)၊ မွန်းလိုင်', 'ကလေး', 'G - 8', '2019-2020', NULL),
(1313, 'မ ဂရေစ့်ဗန်နွမ်းမွေး', NULL, '-', 'Level-3', '2009-01-07 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'လ(ခွဲ)၊ကြာအင်း', 'ကလေး', 'G - 8', '2019-2020', NULL),
(1314, 'မ ဟောက်လော့ကျိန်', NULL, '-', 'Level-3', '2006-12-11 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ညောင်ကုန်း)', 'ကလေး', 'G - 8', '2019-2020', NULL),
(1315, 'မ ဝုန်စန်းကျိန်', NULL, '-', 'Level-3', '2006-06-01 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ခွဲ)၊ မွန်းလိုင်', 'ကလေး', 'G - 8', '2019-2020', NULL),
(1316, 'မ နိန်ဆန်းလွန်', NULL, '-', 'Level-3', '2006-08-12 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ထောက်ကြန့်)', 'ကလေး', 'G - 8', '2019-2020', NULL),
(1317, 'မ ပေါင်လွန်းနိန်', NULL, '-', 'Level-3', '2008-06-15 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ခွဲ)၊ ကြို့သုံးပင်', 'ကလေး', 'G - 8', '2019-2020', NULL),
(1318, 'မ ဟယ်လင်ဇုန်ကိပ်တီာလ်', NULL, '-', 'Level-3', '2009-03-11 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ခွဲ)၊ ကြို့သုံးပင်', 'က လေး', 'G - 8', '2019-2020', NULL),
(1319, 'မ ထန်ဆော့ကျိန်', NULL, '-', 'Level-3', '2007-05-13 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(လက်ပံချောင်း)', 'က လေး', 'G - 8', '2019-2020', NULL),
(1320, 'မ ဒိမ်ရှန်းသွယ်ဆန်', NULL, '-', 'Level-3', '2007-12-19 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(လက်ပံချောင်း)', 'ကလေး', 'G - 8', '2019-2020', NULL),
(1321, 'မ ဒိမ်ဇကျိန်', NULL, '-', 'Level-3', '2008-02-08 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(သာစည်)', 'ကလေး', 'G - 8', '2019-2020', NULL),
(1322, 'မ ထန်သွဲဟွဲ', NULL, '-', 'Level-3', '2009-02-08 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(လက်ပံချောင်း)', 'ကလေး', 'G - 8', '2019-2020', NULL),
(1323, 'မ ဝုန်ရှန်းဟွိုင်း', NULL, '-', 'Level-3', '2008-12-15 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ပြည်တော်သာ)', 'ကလေး', 'G - 8', '2019-2020', NULL),
(1324, 'မ ဒိမ်ဟောမ်သိုင်', NULL, '-', 'Level-3', '2008-10-04 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ခွဲ)၊ ကြို့သုံးပင်', 'ကလေး', 'G - 8', '2019-2020', NULL),
(1325, 'မ ကိမ်ခေါလ်ဟွဲ', NULL, '-', 'Level-3', '2009-07-23 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ခွဲ)၊ ကြို့သုံးပင်', 'ကလေး', 'G - 8', '2019-2020', NULL),
(1326, 'မ ဆွီလဲင်ပါရ်', NULL, '-', 'Level-3', '2008-12-26 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(လက်ပံချောင်း)', 'ကလေး', 'G - 8', '2019-2020', NULL),
(1327, 'မ ဆောင်းနှင်းဆီ', NULL, '-', 'Level-3', '2009-12-14 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ပြည်တော်သာ)', 'က လေး', 'G - 8', '2019-2020', NULL),
(1328, 'မ ဝုန်ရှန်းကျင်း', NULL, '-', 'Level-3', '2008-03-11 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ပြည်တော်သာ)', 'က လေး', 'G - 8', '2019-2020', NULL),
(1329, 'မ မာန်ခေါလ်းဆန်', NULL, '-', 'Level-3', '2007-07-18 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ပြည်တော်သာ)', 'ကလေး', 'G - 8', '2019-2020', NULL),
(1330, 'မ ကျိန်ဒိမ်းခိုင်', NULL, '-', 'Level-3', '2009-01-01 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(သံဖို)', 'ကလေး', 'G - 8', '2019-2020', NULL),
(1331, 'မ ကျိန်ငိုက်လျန်း', NULL, '-', 'Level-3', '2007-03-08 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ထောက်ကြန့်)', 'ကလေး', 'G - 8', '2019-2020', NULL),
(1332, 'မ ပေါင်ရှမ်းဟွဲ', NULL, '-', 'Level-3', '2007-10-01 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(သာစည်)', 'ကလေး', 'G - 8', '2019-2020', NULL),
(1333, 'မယွန်းလပြည့်အောင်', NULL, '-', 'Level-3', '2010-06-26 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ရာဇဂြိုလ်)', 'ကလေး', 'G-7', '2019-2020', NULL),
(1334, 'မအိနိုင်နွယ်', NULL, '-', 'Level-3', '2011-05-11 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'လ(ခွဲ)၊ ချောင်းခွ', 'ကလေး', 'G-7', '2019-2020', NULL),
(1335, 'မရွှေထာပါးရ်', NULL, '-', 'Level-3', '2011-09-06 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ရာဇဂြိုလ်)', 'ကလေး', 'G-7', '2019-2020', NULL),
(1336, 'မအိအိမိုး', NULL, '-', 'Level-3', '2011-03-27 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ရာဇဂြိုလ်)', 'က လေး', 'G-7', '2019-2020', NULL),
(1337, 'မချိုချိုလွင်', NULL, '-', 'Level-3', '2010-05-29 00:00:00', 'မ', 16, 51, 85, 128, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'ထ(ရာဇဂြိုလ်)', 'က လေး', 'G-8', '2019-2020', NULL),
(1338, 'မမေလမင်းခင်', NULL, '-', 'Level-3', '2010-10-14 00:00:00', 'မ', 16, 51, 85, 89, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'LCEC(ကပက)ကလေး', 'ကလေး', 'G-7', '2019-2020', NULL),
(1339, 'မမိုးပြည့်ပြည့်ဝင်း', NULL, '-', 'Level-3', '2008-02-21 00:00:00', 'မ', 16, 51, 85, 89, '2026-01-20 01:56:09', '2026-01-20 01:56:09', 'နဂါးပွတ်', 'ကလေး', 'G-7', '2019-2020', NULL),
(1340, 'မဆုမြတ်မွန်မွန်', NULL, '-', 'Level-3', '2008-06-08 00:00:00', 'မ', 16, 51, 85, 89, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အလက-ခုံသာ(ရှေ့)', 'ကလေး', 'G-7', '2019-2020', NULL),
(1341, 'မလင်းလက်သူ', NULL, '-', 'Level-3', '2011-03-09 00:00:00', 'မ', 16, 51, 85, 89, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'LCEC(ကပက)ကလေး', 'ကလေး', 'G-7', '2019-2020', NULL),
(1342, 'မဆုမြတ်မာလာဝေ', NULL, '-', 'Level-3', '2008-06-22 00:00:00', 'မ', 16, 51, 85, 90, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အလက-ခုံသာ(ရှေ့)', 'ကလေး', 'G-7', '2019-2020', NULL),
(1343, 'မမြဖူးနိုင်', NULL, '-', 'Level-3', '2009-10-29 00:00:00', 'မ', 16, 51, 85, 90, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အထက-လက်ပံချောင်း', 'ကလေး', 'G-7', '2019-2020', NULL),
(1344, 'မသဲနေဇင်', NULL, '-', 'Level-3', '2007-09-29 00:00:00', 'မ', 16, 51, 85, 93, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အထက(ခွဲ)အလက(၅)', 'ကလေး', 'Grade-7', '2019-2020', NULL),
(1345, 'မအိအိခိုင်', NULL, '-', 'Level-3', '2009-09-16 00:00:00', 'မ', 16, 51, 85, 93, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အထက(ခွဲ)အရှေ့စည်း', 'က လေး', 'Grade-7', '2019-2020', NULL),
(1346, 'မခြူးဇွန်ဇွန်လှိုင်း', NULL, '-', 'Level-3', '2009-06-12 00:00:00', 'မ', 16, 51, 85, 76, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အထက(ခွဲ)ဒိုးနွယ်', 'က လေး', 'Grade-7', '2019-2020', NULL),
(1347, 'မစိုးပြည့်ပြည့်ဝင်း', NULL, '-', 'Level-3', '2008-11-15 00:00:00', 'မ', 16, 51, 85, 92, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အ.လ.က(ခွဲ)ကံပုလဲ', 'ကလေး', 'G-7', '2019-2020', NULL),
(1348, 'မရှုမဝနိုင်', NULL, '-', 'Level-3', '2010-01-13 00:00:00', 'မ', 16, 51, 85, 92, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အ.လ.က(ခွဲ)ကံပုလဲ', 'ကလေး', 'G-7', '2019-2020', NULL),
(1349, 'မသဇင်ပြုံး', NULL, '-', 'Level-3', '2009-02-19 00:00:00', 'မ', 16, 51, 85, 92, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အ.လ.က ငါးဖား', 'ကလေး', 'G-7', '2019-2020', NULL),
(1350, 'မမို့မို့လွင်', NULL, '-', 'Level-3', '2009-05-21 00:00:00', 'မ', 16, 51, 85, 92, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အ.လ.က ငါးဖား', 'ကလေး', 'G-7', '2019-2020', NULL),
(1351, 'မမေဇင်လင်း', NULL, '-', 'Level-3', '2009-06-23 00:00:00', 'မ', 16, 51, 85, 92, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အ.လ.က ငါးဖား', 'ကလေး', 'G-7', '2019-2020', NULL),
(1352, 'မယွန်းမိုးအိမ်', NULL, '-', 'Level-3', '2009-02-14 00:00:00', 'မ', 16, 51, 85, 92, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အ.ထ.က (၆)', 'ကလေး', 'G-7', '2019-2020', NULL),
(1353, 'မရွှေရည်မိုး', NULL, '-', 'Level-3', '2010-01-13 00:00:00', 'မ', 16, 51, 85, 92, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အ.လ.က ငါးဖား', 'ကလေး', 'G-7', '2019-2020', NULL),
(1354, 'မဇွန်မိုးလွင်', NULL, '-', 'Level-3', '2009-02-19 00:00:00', 'မ', 16, 51, 85, 92, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အ.လ.က ငါးဖား', 'ကလေး', 'G-7', '2019-2020', NULL),
(1355, 'မောင်ကျော်ဇောလင်း', NULL, '-', 'Level-1', '2009-10-06 00:00:00', 'ကျား', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အထက(၂)မြိတ်', 'မြိတ်မြို့နယ်', 'Grade-5', '၂၀၂၅-၂၀၂၆', NULL),
(1356, 'စောဒါးနေစေး', NULL, '-', 'Level-1', '2009-02-25 00:00:00', 'ကျား', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အမက-ကင်းနီကျွန်း', 'တနင်္သာရီ', 'Grade-5', '၂၀၂၅-၂၀၂၆', NULL),
(1357, 'မောင်အောင်ကိုဦး', NULL, '-', 'Level-1', '2010-06-13 00:00:00', 'ကျား', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အထက(ခွဲ)သာရဘွင်', 'တနင်္သာရီ', 'Grade-5', '၂၀၂၅-၂၀၂၆', NULL),
(1358, 'မောင်ဝိုင်နိုင်းနိုင်', NULL, '-', 'Level-1', '2010-10-27 00:00:00', 'ကျား', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အထက(ခွဲ)ရေပေါ်', 'တနင်္သာရီ', 'Grade-5', '၂၀၂၅-၂၀၂၆', NULL),
(1359, 'မောင်ငြိမ်းအေး', NULL, '-', 'Level-1', '2010-09-28 00:00:00', 'ကျား', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အထက(ခွဲ)ရေပေါ်', 'တနင်္သာရီ', 'Grade-5', '၂၀၂၅-၂၀၂၆', NULL),
(1360, 'မနှင်းရတနာ', NULL, '-', 'Level-1', '2009-09-27 00:00:00', 'မ', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အလက(ခွဲ)လမိုင်းကော့', 'တနင်္သာရီ', 'Grade-5', '၂၀၂၅-၂၀၂၆', NULL),
(1361, 'မသူသဇင်စိုး', NULL, '-', 'Level-1', '2009-11-27 00:00:00', 'မ', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အလက(ခွဲ)ရွှေဒူး', 'မြိတ်', 'Grade-5', '၂၀၂၅-၂၀၂၆', NULL),
(1362, 'နော်သောသောမူး', NULL, '-', 'Level-1', '2009-09-20 00:00:00', 'မ', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အမက-တပ်မှူး', 'တနင်္သာရီ', 'Grade-5', '၂၀၂၅-၂၀၂၆', NULL),
(1363, 'နော်ဧပရယ်ဖော', NULL, '-', 'Level-1', '2010-04-05 00:00:00', 'မ', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အမက-သင်္ဘောဦး', 'တနင်္သာရီ', 'Grade-5', '၂၀၂၅-၂၀၂၆', NULL),
(1364, 'မဆောင်းလဲ့ဝေ', NULL, '-', 'Level-1', '2009-12-23 00:00:00', 'မ', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အထက(ခွဲ)သာရဘွင်', 'တနင်္သာရီ', 'Grade-5', '၂၀၂၅-၂၀၂၆', NULL),
(1365, 'မနှင်းအိလှိုင်', NULL, '-', 'Level-1', '2010-09-30 00:00:00', 'မ', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အထက(ခွဲ)ဝမ်းနာ', 'တနင်္သာရီ', 'Grade-5', '၂၀၂၅-၂၀၂၆', NULL),
(1366, 'မသင်းထိုက်စံ', NULL, '-', 'Level-1', '2010-02-19 00:00:00', 'မ', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အထက (ခွဲ) မင်းခေါင်းဆေး', 'တနင်္သာရီ', 'Grade-5', '၂၀၂၅-၂၀၂၆', NULL),
(1367, 'မဖြိုးဝေလွင်', NULL, '-', 'Level-1', '2009-11-25 00:00:00', 'မ', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အထက-မော်တုန်း', 'တနင်္သာရီမြို့နယ်', 'Grade-6', '၂၀၂၅-၂၀၂၆', NULL),
(1368, 'မောင်ကောင်းခန့်လင်း', NULL, '-', 'Level-2', '2008-07-06 00:00:00', 'ကျား', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အထက(ခွဲ)ဘန်းလမွတ်', 'တနင်္သာရီမြို့နယ်', 'Grade-6', '၂၀၂၅-၂၀၂၆', NULL),
(1369, 'မောင်ဇော်မင်းမြတ်', NULL, '-', 'Level-2', '2008-03-12 00:00:00', 'ကျား', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အလက-နန်းတောင်', 'ပုလောမြို့နယ်', 'Grade-6', '၂၀၂၅-၂၀၂၆', NULL),
(1370, 'မောင်ဟိန်းထက်မင်း', NULL, '-', 'Level-2', '2008-06-27 00:00:00', 'ကျား', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အထက-တောင်ရှည်', 'မြိတ်မြို့နယ်', 'Grade-6', '၂၀၂၅-၂၀၂၆', NULL),
(1371, 'မောင်ကောင်းထက်စံ', NULL, '-', 'Level-2', '2008-08-24 00:00:00', 'ကျား', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အထက(ခွဲ)ချောင်းလမု', 'တနင်္သာရီ', 'Grade-6', '၂၀၂၅-၂၀၂၆', NULL),
(1372, 'မအိမြတ်ဖြိုး', NULL, '-', 'Level-2', '2009-04-19 00:00:00', 'မ', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အလက(ခွဲ)မရင်းကြီး', 'တနင်္သာရီမြို့နယ်', 'Grade-6', '၂၀၂၅-၂၀၂၆', NULL),
(1373, 'နော်ပပဝင်းခိုင်', NULL, '-', 'Level-2', '2008-09-18 00:00:00', 'မ', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အထက(ခွဲ)ဝါရစ်', 'ကျွန်းစုမြို့နယ်', 'Grade-6', '၂၀၂၅-၂၀၂၆', NULL),
(1374, 'မလင်းလဲ့သူ', NULL, '-', 'Level-2', '2008-06-08 00:00:00', 'မ', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အလက(ခွဲ)မရင်းကြီး', 'တနင်္သာရီမြို့နယ်', 'Grade-6', '၂၀၂၅-၂၀၂၆', NULL),
(1375, 'မနန္ဒာဝင်း', NULL, '-', 'Level-2', '2008-06-12 00:00:00', 'မ', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အလက(ခွဲ)သံတိုက်', 'တနင်္သာရီ', 'Grade-6', '၂၀၂၅-၂၀၂၆', NULL),
(1376, 'မောင်သက်နေဇင်', NULL, '-', 'Level-3', '2008-03-17 00:00:00', 'ကျား', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အထက(၁)', 'မြိတ်', 'Grade-7', '၂၀၂၅-၂၀၂၆', NULL),
(1377, 'မောင်မင်းဝေ', NULL, '-', 'Level-3', '2008-12-09 00:00:00', 'ကျား', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အထက(ခွဲ)မင်းခေါင်းဆေး', 'ကျွန်းစု', 'Grade-7', '၂၀၂၅-၂၀၂၆', NULL),
(1378, 'မောင်ညီဆောင်းအိမ်', NULL, '-', 'Level-3', '2007-11-18 00:00:00', 'ကျား', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'မူလွန်-ရာဇဘာ', 'တနင်္သာရီ', 'Grade-8', '၂၀၂၅-၂၀၂၆', NULL),
(1379, 'မောင်နေရိန်ထွန်း', NULL, '-', 'Level-3', '2008-08-09 00:00:00', 'ကျား', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အထက(၂)', 'မြိတ်', 'Grade-8', '၂၀၂၅-၂၀၂၆', NULL),
(1380, 'နော်ချစ်လေးဝေ', NULL, '-', 'Level-3', '2007-06-20 00:00:00', 'မ', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'မူလွန်-ရာဇဘာ', 'မြိတ်', 'Grade-7', '၂၀၂၅-၂၀၂၆', NULL),
(1381, 'မခင်မြို့သူ', NULL, '-', 'Level-3', '2007-05-01 00:00:00', 'မ', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'မူလွန်-လယ်သစ်(ရ)', 'တနင်္သာရီ', 'Grade-7', '၂၀၂၅-၂၀၂၆', NULL),
(1382, 'မသင်းသင်းမွှေး', NULL, '-', 'Level-3', '2007-12-01 00:00:00', 'မ', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'ထ(ခွဲ)တကူသံတိုက်', 'တနင်္သာရီ', 'Grade-8', '၂၀၂၅-၂၀၂၆', NULL),
(1383, 'နော်ဂျူးနေမူး', NULL, '-', 'Level-3', '2008-05-05 00:00:00', 'မ', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အထက(ခွဲ)ပပြင်', 'မြိတ်', 'Grade-8', '၂၀၂၅-၂၀၂၆', NULL),
(1384, 'မစန္ဒီထွေး', NULL, '-', 'Level-3', '2007-10-30 00:00:00', 'မ', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အလက(ခွဲ)ပျဉ်းကတိုး', 'တနင်္သာရီ', 'Grade-8', '၂၀၂၅-၂၀၂၆', NULL),
(1385, 'မအိအိကဲ', NULL, '-', 'Level-3', '2007-11-06 00:00:00', 'မ', 19, 57, 91, 101, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'မူလွန်-သစ်လှတော', 'ပုလော', 'Grade-7', '၂၀၂၅-၂၀၂၆', NULL),
(1386, 'မောင်ရဲလင်းနိုင်', NULL, '-', 'Level-1', '2010-05-26 00:00:00', 'ကျား', 19, 58, 92, 102, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အမက-ပန်းပြင်', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1387, 'မောင်ရှိုင်းကိုကို', NULL, '-', 'Level-1', '2009-07-09 00:00:00', 'ကျား', 19, 58, 92, 102, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အလက-သင်းကျွန်း', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1388, 'မောင်လပြည့်နိုင်', NULL, '-', 'Level-1', '2009-12-30 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အမက-ဘဲစားပြင်', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1389, 'မောင်စိုးလင်းအောင်', NULL, '-', 'Level-1', '2009-10-08 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'ထ(ခွဲ)သရက်နှစ်ခွ', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1390, 'မောင်ဇေသုတဦး', NULL, '-', 'Level-1', '2010-02-09 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'မူလွန်-စုံစင်', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1391, 'မောင်ဇာနည်လင်း', NULL, '-', 'Level-1', '2009-08-09 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အလက-ကျောက်ထောင့်', 'ရေဖြူ', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1392, 'မောင်ကောင်းခန့်ဘုန်း', NULL, '-', 'Level-1', '2010-03-22 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အမက(၂)ပိန်းတော', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1393, 'မောင်အောင်ဇင်ဖြိုး', NULL, '-', 'Level-1', '2010-08-01 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အထက(၈)ထားဝယ်', 'ထားဝယ်', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1394, 'မောင်အောင်ဇင်မျိုး', NULL, '-', 'Level-1', '2010-08-01 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အထက(၈)ထားဝယ်', 'ထားဝယ်', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1395, 'မောင်လင်းဝဠာဖြိုး', NULL, '-', 'Level-1', '2010-04-28 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'မူလွန်-ပန်းတင်အင်း', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1396, 'မောင်ကောင်းခန့်ဇော်', NULL, '-', 'Level-1', '2009-03-30 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အထက-မောင်မယ်ရှောင်', 'ထားဝယ်', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1397, 'မောင်ထူးဝေယံလင်း', NULL, '-', 'Level-1', '2009-02-14 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'ထ(ခွဲ)ဂုံညှင်းဆိပ်', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1398, 'မောင်ဇင်မြတ်ဖြိုး', NULL, '-', 'Level-1', '2010-04-20 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အလက-မောင်းမကန်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1399, 'မောင်ဇေယျနိုင်', NULL, '-', 'Level-1', '2009-07-16 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အလက-ဝင်းကဖော်', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1400, 'မောင်ဖြိုးဇင်ကို', NULL, '-', 'Level-1', '2010-03-16 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'မူလွန်-တောင်မင်းပြောင်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1401, 'မောင်စွမ်းထက်မြတ်လင်း', NULL, '-', 'Level-1', '2010-01-05 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'မူလွန်-တောင်မင်းပြောင်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1402, 'မောင်ဇူးအာကာမောင်', NULL, '-', 'Level-1', '2009-02-24 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'မူလွန်-တောင်မင်းပြောင်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1403, 'မောင်ရှိုင်းဝေယံမျိုး', NULL, '-', 'Level-1', '2010-02-10 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'မူလွန်-တောင်မင်းပြောင်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1404, 'မောင်နေကာရန်', NULL, '-', 'Level-1', '2010-08-16 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အမက-အိုးလုပ်', 'ထားဝယ်', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1405, 'မောင်လင်းလက်ကို', NULL, '-', 'Level-1', '2009-03-04 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အမက-သဝင်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1406, 'မောင်အောင်ဘုန်းခက်', NULL, '-', 'Level-1', '2010-04-11 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အလက-ကြာအင်း', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1407, 'မောင်ကောင်းခန့်ဖြိုး', NULL, '-', 'Level-1', '2010-03-08 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အထက(ခွဲ)ပိန်းတော', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1408, 'မောင်ပိုင်ဂျူလိုင်အောင်', NULL, '-', 'Level-1', '2009-07-16 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'မူလွန်-ဇရစ်', 'ထားဝယ်', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1409, 'မောင်စိုင်းဝသုန်', NULL, '-', 'Level-1', '2009-10-22 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အမက-ကထောင်းနီ', 'ထားဝယ်', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1410, 'မောင်ခန့်ဘုန်းဝေယံ', NULL, '-', 'Level-1', '2010-01-11 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:10', '2026-01-20 01:56:10', 'အထက-မောင်းမကန်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1411, 'မောင်အောင်ကျော်စွာ', NULL, '-', 'Level-1', '2009-01-26 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:11', '2026-01-20 01:56:11', 'အထက-ရလိုင်', 'ရေဖြူ', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1412, 'မောင်အောင်ဟိန်းမြတ်', NULL, '-', 'Level-1', '2009-10-23 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:11', '2026-01-20 01:56:11', 'အမက-သူရဲတွင်း', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1413, 'မောင်ဇော်မျိုးထွန်း', NULL, '-', 'Level-1', '2009-03-03 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:11', '2026-01-20 01:56:11', 'မူလွန်-ဆန်းချီ', 'ထားဝယ်', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1414, 'မောင်ဟိန်းပြည့်အောင်', NULL, '-', 'Level-1', '2009-04-10 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:11', '2026-01-20 01:56:11', 'အထက-မောင်းမကန်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1415, 'မောင်သူရိန်ကို', NULL, '-', 'Level-1', '2008-12-19 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:11', '2026-01-20 01:56:11', 'အထက-မောင်းမကန်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1416, 'မောင်နေထူးနိုင်', NULL, '-', 'Level-1', '2010-01-27 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:11', '2026-01-20 01:56:11', 'အမက-လေးသွန်းခံ', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1417, 'မောင်ဇွဲပြည့်ဟိန်း', NULL, '-', 'Level-1', '2010-07-01 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:11', '2026-01-20 01:56:11', 'ထ(ခွဲ)သဘော့ဆိပ်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1418, 'မောင်ရှိုင်းထက်အောင်', NULL, '-', 'Level-1', '2009-08-02 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:11', '2026-01-20 01:56:11', 'အလက-မောင်းမကန်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1419, 'မောင်ချစ်ကိုနိုင်', NULL, '-', 'Level-1', '2010-01-25 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:11', '2026-01-20 01:56:11', 'အမက-ကြက်ယက်တွင်း', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1420, 'မောင်ရန်နိုင်စိုး', NULL, '-', 'Level-1', '2009-08-22 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:11', '2026-01-20 01:56:11', 'အလက-မောင်းမကန်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1421, 'မောင်ကျော်လင်းကို', NULL, '-', 'Level-1', '2010-03-15 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:11', '2026-01-20 01:56:11', 'လ(ခွဲ)ကျောက်တွင်း', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1422, 'မောင်အောင်ဇွဲပြည့်', NULL, '-', 'Level-1', '2010-02-28 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:11', '2026-01-20 01:56:11', 'ထ(ခွဲ)သဘော့ဆိပ်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1423, 'မောင်သူရိန်လွင်', NULL, '-', 'Level-1', '2010-06-19 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:11', '2026-01-20 01:56:11', 'ထ(ခွဲ)သဘော့ဆိပ်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1424, 'မောင်ဘုန်းမြတ်ဦး', NULL, '-', 'Level-1', '2009-08-06 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:11', '2026-01-20 01:56:11', 'အလက-မောင်းမကန်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1425, 'မောင်လွင်မျိုးအောင်', NULL, '-', 'Level-1', '2010-02-20 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:11', '2026-01-20 01:56:11', 'အလက-မဲမော်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1426, 'မောင်ညီဇင်ထွန်း', NULL, '-', 'Level-1', '2010-01-26 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:11', '2026-01-20 01:56:11', 'အမက-ရွာသစ်ကုန်း', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1427, 'မောင်လဝန်းစိုး', NULL, '-', 'Level-1', '2010-01-02 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:11', '2026-01-20 01:56:11', 'အလက-ကညုံရွာသစ်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1428, 'မောင်ဇင်လတ်ဖြိုး', NULL, '-', 'Level-1', '2009-05-28 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:11', '2026-01-20 01:56:11', 'အမက-တလိုင်းမ', 'ထားဝယ်', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1429, 'မောင်သူရိန်ကိုကို', NULL, '-', 'Level-1', '2010-04-09 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:13', '2026-01-20 01:56:13', 'အထက-မောင်းမကန်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1430, 'မောင်မင်းလွင်ဦး', NULL, '-', 'Level-1', '2009-10-06 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:13', '2026-01-20 01:56:13', 'အထက-လဲရှောင်', 'ရေဖြူ', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1431, 'မောင်ဟိန်းထက်စွမ်း', NULL, '-', 'Level-1', '2009-11-30 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:13', '2026-01-20 01:56:13', 'မူလွန်-ဘဝါကမ်းခြေ', 'ရေဖြူ', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1432, 'မောင်ရဲရင့်နိုင်', NULL, '-', 'Level-1', '2009-08-05 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:13', '2026-01-20 01:56:13', 'အထက(၆)ထားဝယ်', 'ထားဝယ်', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1433, 'မောင်ရဲပြည့်စုံအောင်', NULL, '-', 'Level-1', '2009-09-19 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:13', '2026-01-20 01:56:13', 'အမက-ရှင်းရွာ', 'မွန်ပြည်နယ်၊မုဒုံမြို့', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1434, 'မောင်ကျော်ဇင်မင်းခန့်', NULL, '-', 'Level-1', '2009-07-18 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:13', '2026-01-20 01:56:13', 'မူလွန်-ဘဝါကမ်းခြေ', 'ရေဖြူ', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1435, 'မောင်ဟိန်းထက်ဦး', NULL, '-', 'Level-1', '2009-07-10 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:13', '2026-01-20 01:56:13', 'မ-ထိန်ဟောင်း', 'ထားဝယ်', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1436, 'မောင်အောင်ဘုန်းဟန်', NULL, '-', 'Level-1', '2009-08-16 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:13', '2026-01-20 01:56:13', 'ထ(ခွဲ)သရက်နှစ်ခွ', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1437, 'မောင်ပီတာဒီးအောင်', NULL, '-', 'Level-1', '2009-09-17 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'အထက(၁)မြိတ်', 'မြိတ်', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1438, 'မမြတ်သီရီသူ', NULL, '-', 'Level-1', '2010-07-22 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'အမက-ပန်းပြင်', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1439, 'မသဲသဲလင်း', NULL, '-', 'Level-1', '2009-10-02 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'ထ(ခွဲ)စော်ဖျား', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL);
INSERT INTO `students` (`id`, `student_name`, `photo`, `nrc`, `level`, `dob`, `gender`, `regions_state_id`, `distinct_id`, `township_id`, `school_info_id`, `created_at`, `updated_at`, `last_attended_school_name`, `last_attended_school_township`, `last_attended_school_grade`, `last_attended_school_year`, `remark`) VALUES
(1440, 'မချောစု', NULL, '-', 'Level-1', '2010-11-04 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'အမက-သဲတော', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1441, 'မယဉ်ယဉ်ထွေး', NULL, '-', 'Level-1', '2009-07-29 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'ထ(ခွဲ)သရက်နှစ်ခွ', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1442, 'မအိဇင်ဖြူ', NULL, '-', 'Level-1', '2009-08-10 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'ထ(ခွဲ)သရက်နှစ်ခွ', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1443, 'မယဉ်ယဉ်အေး', NULL, '-', 'Level-1', '2009-07-29 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'ထ(ခွဲ)သရက်နှစ်ခွ', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1444, 'မအိခြူးသဇင်', NULL, '-', 'Level-1', '2009-10-19 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'မူလွန်-အင်းဇောက်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1445, 'မနွေးနွေးလဲ့', NULL, '-', 'Level-1', '2010-02-13 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'အမက-ကျောက်ပုံ', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1446, 'မရှင်းသန့်လမင်း', NULL, '-', 'Level-1', '2010-03-03 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'အထက-မောင်မယ်ရှောင်', 'ထားဝယ်', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1447, 'မယွန်းဝသုန်ဖူး', NULL, '-', 'Level-1', '2010-03-13 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'အထက-မောင်မယ်ရှောင်', 'ထားဝယ်', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1448, 'မနီလာထွေး', NULL, '-', 'Level-1', '2008-04-19 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'အမက-ပန်းဒေါ့', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1449, 'မလရိပ်ချို', NULL, '-', 'Level-1', '2010-02-24 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'အမက-သာယာကုန်း', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1450, 'မစန်းဖြူဖြူနိုင်', NULL, '-', 'Level-1', '2009-07-16 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'အလက-ဝင်းကဖော်', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1451, 'မအိမ့်နဒီကျော်', NULL, '-', 'Level-1', '2010-03-21 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'အမက-သာယာကုန်း', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1452, 'မစုလှိုင်စိုး', NULL, '-', 'Level-1', '2010-09-02 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'မူလွန်-ရန်တောင်', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1453, 'မအိခရေထွေး', NULL, '-', 'Level-1', '2009-12-07 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'မူလွန်-ရန်တောင်', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1454, 'မဟေမာန်ကျော်', NULL, '-', 'Level-1', '2009-09-24 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'မူလွန်-ရန်တောင်', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1455, 'မယွန်းဝတီမိုး', NULL, '-', 'Level-1', '2010-04-28 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'မူလွန်-ညောင်ဇင်', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1456, 'မမြတ်မှုံရည်ချယ်', NULL, '-', 'Level-1', '2010-08-04 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'မူလွန်-ညောင်ဇင်', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1457, 'မဇူးဇူးသဇင်ဌေး', NULL, '-', 'Level-1', '2010-06-15 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'အမက-တလိုင်းမော်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1458, 'မအိသန္တာယု', NULL, '-', 'Level-1', '2010-09-03 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'အထက-မောင်းမကန်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1459, 'မဆုမြတ်အောင်', NULL, '-', 'Level-1', '2009-10-20 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'အမက-ပန်းဒလဲ', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1460, 'မရွှေရည်ပြည့်အိမ်', NULL, '-', 'Level-1', '2010-03-27 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'အမက-ရာဟောင်းဝ', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1461, 'မဆုလတ်ဖြူ', NULL, '-', 'Level-1', '2008-09-12 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'အထက-ပန်းဒလဲ', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1462, 'မရွှေစင်ဦး', NULL, '-', 'Level-1', '2009-10-07 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'အထက(၃)ထားဝယ်', 'ထားဝယ်', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1463, 'မဆုရွှေယမင်း', NULL, '-', 'Level-1', '2010-01-19 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'အထက-ပန်းဒလဲ', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1464, 'မလင်းရတနာ', NULL, '-', 'Level-1', '2009-09-12 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'အလက-ကြာအင်း', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1465, 'မဆုသက်မြတ်မွန်', NULL, '-', 'Level-1', '2010-05-25 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'အထက-မောင်မယ်ရှောင်', 'ထားဝယ်', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1466, 'မဆုအိမ်စည်ထက်', NULL, '-', 'Level-1', '2012-10-01 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'အထက-မောင်မယ်ရှောင်', 'ထားဝယ်', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1467, 'မမိုးစန္ဒာအောင်', NULL, '-', 'Level-1', '2010-01-21 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'အထက(၇)ထားဝယ်', 'ထားဝယ်', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1468, 'မဥမ္မာအောင်', NULL, '-', 'Level-1', '2009-10-18 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'အမက-တလိုင်းမ၊ထားဝယ်', 'ထားဝယ်', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1469, 'မမေအိမ်စိုး', NULL, '-', 'Level-1', '2010-01-07 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:14', '2026-01-20 01:56:14', 'အမက-မိန်းမချော', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1470, 'မဝတ်မှုံသင်း', NULL, '-', 'Level-1', '2009-10-07 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:30', '2026-01-20 01:56:30', 'အမက-ကြက်စားပြင်', 'ထားဝယ်', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1471, 'မနှင်းနုသဇင်', NULL, '-', 'Level-1', '2010-05-20 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:31', '2026-01-20 01:56:31', 'ထ(ခွဲ)သရက်နှစ်ခွ', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1472, 'မစန္ဒီကျော်', NULL, '-', 'Level-1', '2010-03-30 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက-မောင်းမကန်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1473, 'မမီးမီးဖြိုး', NULL, '-', 'Level-1', '2009-04-22 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အလက-မောင်းမကန်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1474, 'မဇင်မာဖြူ', NULL, '-', 'Level-1', '2009-11-24 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက-မောင်းမကန်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1475, 'မသက်ဇင်', NULL, '-', 'Level-1', '2009-09-25 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက-ကနက်သီရီ', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1476, 'မစပယ်ဖြူ', NULL, '-', 'Level-1', '2009-11-17 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အလက-သစ်တိုထောင့်', 'ရေဖြူ', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1477, 'မဆုပြည့်ရှိုင်', NULL, '-', 'Level-1', '2009-04-08 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အမက-ပုလဲဂူ', 'ရေဖြူ', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1478, 'မမေမြတ်နိုး', NULL, '-', 'Level-1', '2010-01-14 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အမက-ပန်းဒေါ့', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1479, 'မစိုးစန္ဒာခိုင်', NULL, '-', 'Level-1', '2010-04-21 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ(ခွဲ)ဝေဒီ', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1480, 'မအေးမြတ်မိုး', NULL, '-', 'Level-1', '2011-11-15 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အလက-ရှမ္မတွင်း', 'ထားဝယ်', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1481, 'မနှင်းပွင့်ပွင့်လွင်', NULL, '-', 'Level-1', '2009-11-14 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အမက-မဲအုံနောက်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1482, 'မတိုးပွင့်ပွင့်လွင်', NULL, '-', 'Level-1', '2009-11-14 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အမက-မဲအုံနောက်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1483, 'မဆောင်းဝတီလှိုင်', NULL, '-', 'Level-1', '2010-01-06 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အလက-သဲချောင်း', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1484, 'မခရစ္စမတ်', NULL, '-', 'Level-1', '2009-12-25 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အမက-ပန်းတင်အင်း', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1485, 'မသဇင်မွှေး', NULL, '-', 'Level-1', '2009-11-20 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက-လဲရှောင်', 'ရေဖြူ', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1486, 'မဆုပြည့်အိမ်', NULL, '-', 'Level-1', '2010-02-16 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက-ကျောက်နီမော်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1487, 'မစုမြတ်ထွေး', NULL, '-', 'Level-1', '2010-05-27 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'မူလွန်-ထိန်တွင်း', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1488, 'မသံဇဉ်လင်းလက်', NULL, '-', 'Level-1', '2010-04-30 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'မူလွန်-ထိန်တွင်း', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1489, 'မပြည့်ပြည့်စံ', NULL, '-', 'Level-1', '2009-06-25 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ(ခွဲ)သဘော့ဆိပ်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1490, 'မမှုန်းမြတ်ခြယ်', NULL, '-', 'Level-1', '2009-05-21 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ(ခွဲ)သဘော့ဆိပ်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1491, 'မအိသက်ထား', NULL, '-', 'Level-1', '2009-01-03 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'မူလွန်-ပြင်ကြီး', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1492, 'မသိန်းသန္တာကျော်', NULL, '-', 'Level-1', '2010-08-20 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'မူလွန်-ပြင်ကြီး', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1493, 'မသက်သက်ထွေး', NULL, '-', 'Level-1', '2010-02-26 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'လ(ခွဲ)ညင်းမော်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1494, 'မကြယ်စင်ဖြူ', NULL, '-', 'Level-1', '2010-05-17 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အလက-မောင်းမကန်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1495, 'မရွှေရည်နွေး', NULL, '-', 'Level-1', '2010-04-28 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အမက-ကျောက်ပုံ', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1496, 'မထက်ရွှေဇင်', NULL, '-', 'Level-1', '2009-01-08 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'မူလွန်-ညင်းမော်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1497, 'မထက်သီရိအောင်', NULL, '-', 'Level-1', '2010-04-17 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အမက-ရွာသစ်ကုန်း', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1498, 'မဇူးဇူးမေ', NULL, '-', 'Level-1', '2010-04-18 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အလက-မောင်းမကန်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1499, 'မကြယ်စင်သွယ်', NULL, '-', 'Level-1', '2010-05-06 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အလက-မောင်းမကန်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1500, 'မရွှေရည်ဝင်း', NULL, '-', 'Level-1', '2009-11-02 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အလက-မောင်းမကန်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1501, 'မခင်လပြည့်ဝန်း', NULL, '-', 'Level-1', '2009-10-01 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'မူလွန်-ပန်းတင်အင်း', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1502, 'မသဇင်ဖြိုး', NULL, '-', 'Level-1', '2010-05-16 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အလက-ညင်းမော်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1503, 'မအေသွယ်ဒီဇက်', NULL, '-', 'Level-1', '2010-11-04 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ(ခွဲ)ဝေဒီ', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1504, 'မလှိုင်းဇာခြည်', NULL, '-', 'Level-1', '2009-02-09 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ(ခွဲ)သရက်နှစ်ခွ', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1505, 'မဖူးပွင့်ယမုံ', NULL, '-', 'Level-1', '2009-09-01 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'မူလွန်-ပန်းတင်အင်း', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1506, 'မထွေးမြတ်စိုး', NULL, '-', 'Level-1', '2010-01-14 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'မူလွန်-ကျောက်ဆင်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1507, 'မဟေမာန်ဦး', NULL, '-', 'Level-1', '2009-08-28 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'မူလွန်-ကျောက်ဆင်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1508, 'မအိအိလှိုင်း', NULL, '-', 'Level-1', '2009-04-04 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အမက-ညောင်ပင်ဆိပ်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1509, 'မသွယ်တာဖြူ', NULL, '-', 'Level-1', '2010-05-08 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အမက-တောရှည်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1510, 'မဖြိုးပြည့်စုံ', NULL, '-', 'Level-1', '2009-06-20 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အမက-တောရှည်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1511, 'နော်ဂရိတ်ဝမ်း', NULL, '-', 'Level-1', '2009-07-05 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အမက-ကတ္တရာခီး', 'ထားဝယ်', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1512, 'မမြတ်ဆုမွန်', NULL, '-', 'Level-1', '2008-05-21 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'မူလွန်-ပန်းတင်အင်း', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1513, 'မဝါဝါစိုး', NULL, '-', 'Level-1', '2008-08-13 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ-လဲရှောင်', 'ရေဖြူ', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1514, 'မယုယခိုင်', NULL, '-', 'Level-1', '2010-07-07 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အမက-ဇာဒီအနောက်ကုန်း', 'ရေဖြူ', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1515, 'မသိမ်မွေ့သူ', NULL, '-', 'Level-1', '2010-09-12 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အမက-ခမောင်းတောင်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1516, 'မဇင်ဇင်ဖြိုး', NULL, '-', 'Level-1', '2009-11-27 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အမက-ခမောင်းတောင်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1517, 'မမြူးသဥ္ဇာမင်း', NULL, '-', 'Level-1', '2010-07-01 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ(ခွဲ)စော်ဖျား', 'သရက်ချောင်း', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1518, 'မသော်သော်ဖြိုး', NULL, '-', 'Level-1', '2009-09-10 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'မူလွန်-ပြင်ကြီး', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1519, 'မအိသူသူမောင်', NULL, '-', 'Level-1', '2009-11-25 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက-ပကာရှ', 'ထားဝယ်', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1520, 'မမျိုးမျိုးအိ', NULL, '-', 'Level-1', '2009-12-03 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အမက-ဘဝပင်', 'ထားဝယ်', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1521, 'မနိုဗယ်မိုးချမ်း', NULL, '-', 'Level-1', '2009-08-15 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက-မောင်းမကန်', 'လောင်းလုံး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1522, 'မောင်ဝင်းခန့်သူရ', NULL, '-', 'Level-2', '2008-11-26 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ(ခွဲ)မြို့ဟောင်း', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1523, 'မောင်ရှိုင်းဖြိုးအောင်', NULL, '-', 'Level-2', '2008-03-14 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အလက-သင်းကျွန်း', 'သရက်ချောင်း', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1524, 'မောင်ကောင်းဆက်သာ', NULL, '-', 'Level-2', '2009-04-09 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက-ညောင်ဇင်', 'သရက်ချောင်း', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1525, 'မောင်ထက်ဝေယံစိုး', NULL, '-', 'Level-2', '2008-08-16 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက-ညင်းထွေး', 'ရေဖြူ', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1526, 'မောင်ဇွဲမိုးယံ', NULL, '-', 'Level-2', '2008-05-23 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ(ခွဲ)မင်းဒပ်', 'သရက်ချောင်း', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1527, 'မောင်ဝေယံလင်းထက်', NULL, '-', 'Level-2', '2008-05-14 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက(၁)ထားဝယ်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1528, 'မောင်သူရိန်မိုးစက်', NULL, '-', 'Level-2', '2008-10-24 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက-ကမြောကင်း', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1529, 'မောင်အောင်ကျော်ကျော်', NULL, '-', 'Level-2', '2009-03-08 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ(ခွဲ)မြို့ဟောင်း', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1530, 'မောင်မျိုးကျော့ပိုင်', NULL, '-', 'Level-2', '2009-05-28 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက(၁)ထားဝယ်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1531, 'မောင်မြတ်ဟိန်းကိုကို', NULL, '-', 'Level-2', '2009-04-05 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက-ညောင်ဇင်', 'သရက်ချောင်း', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1532, 'မောင်စိုးကျော်ကျော်', NULL, '-', 'Level-2', '2009-09-29 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက(ခွဲ)ရောင်းမော်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1533, 'မောင်ဝင်းထက်ကျော်', NULL, '-', 'Level-2', '2009-02-11 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ(ခွဲ)မြို့ဟောင်း', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1534, 'မောင်ကောင်းခန့်ကျော်', NULL, '-', 'Level-2', '2008-12-01 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက(၂)ထားဝယ်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1535, 'မောင်ထူးခန့်လင်း', NULL, '-', 'Level-2', '2008-08-18 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'မူလွန်-ကနိုင်းဒါ', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1536, 'မောင်ဘုန်းထက်သူ', NULL, '-', 'Level-2', '2009-02-06 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အလက-ရှင်မုတ္တီးရွာ', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1537, 'မောင်စွမ်းပြည့်အောင်', NULL, '-', 'Level-2', '2009-01-06 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက-ဧကနီ', 'ရေဖြူ', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1538, 'မောင်ပိုင်သက်ထွေး', NULL, '-', 'Level-2', '2009-01-10 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက-မောင်မယ်ရှောင်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1539, 'မောင်ခန့်ဇင်ကို', NULL, '-', 'Level-2', '2008-10-30 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက(၇)ထားဝယ်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1540, 'မောင်ခန့်သူအောင်', NULL, '-', 'Level-2', '2008-09-28 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက-မောင်းမကန်', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1541, 'မောင်သန့်ဇင်ကျော်', NULL, '-', 'Level-2', '2009-02-13 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက-လောင်းလုံး', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1542, 'မောင်ဟိန်းထက်အောင်', NULL, '-', 'Level-2', '2009-01-30 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ(ခွဲ)သဘော့ဆိပ်', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1543, 'မောင်ဝိုင်ဝိုင်', NULL, '-', 'Level-2', '2008-04-25 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက(၄)ထားဝယ်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1544, 'မောင်ငဲ့သွေးမင်းသွင်', NULL, '-', 'Level-2', '2009-04-27 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက-လောင်းလုံး', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1545, 'မောင်အောင်ကျော်ထွေး', NULL, '-', 'Level-2', '2008-03-16 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက(၇)ထားဝယ်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1546, 'မောင်မျိုးမြတ်အောင်', NULL, '-', 'Level-2', '2009-07-16 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ(ခွဲ)ဝေဒီ', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1547, 'မောင်ရဝေရှိုင်း', NULL, '-', 'Level-2', '2009-02-15 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အလက-မောင်းမကန်', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1548, 'မောင်ကောင်းခန့်သူ', NULL, '-', 'Level-2', '2008-11-16 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက(၁)ထားဝယ်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1549, 'မောင်ဟိန်းထက်ဇော်', NULL, '-', 'Level-2', '2008-12-19 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'မူလွန်-ဆန်းချီ', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1550, 'မောင်လွင်ကိုမျိုး', NULL, '-', 'Level-2', '2009-08-12 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အလကက-သင်းကျွန်း', 'သရက်ချောင်း', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1551, 'မောင်စောလိုထူး', NULL, '-', 'Level-2', '2007-12-27 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ-မေတ္တာ', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1552, 'မောင်ညီညီ', NULL, '-', 'Level-2', '2007-11-09 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ-သရက်ချောင်း', 'သရက်ချောင်း', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1553, 'မောင်ကောင်းဆက်ဟိန်း', NULL, '-', 'Level-2', '2009-05-25 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'မူလွန်-စောမိညို', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1554, 'မောင်နိုင်ငံကောင်းဆက်', NULL, '-', 'Level-2', '2008-11-01 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက(၈)ထားဝယ်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1555, 'မအေအယ်ဖွေး', NULL, '-', 'Level-2', '2009-03-08 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ(ခွဲ)ပိန်းတော', 'သရက်ချောင်း', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1556, 'မထက်နဒီလင်း', NULL, '-', 'Level-2', '2009-03-28 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ(ခွဲ)မြို့ဟောင်း', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1557, 'မအိသဇင်စိုး', NULL, '-', 'Level-2', '2008-09-09 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ(ခွဲ)သရက်နှစ်ခွ', 'သရက်ချောင်း', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1558, 'မနှင်းဝေလွင်', NULL, '-', 'Level-2', '2009-05-16 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက(၂)ထားဝယ်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1559, 'မဖြူဖြူဇင်', NULL, '-', 'Level-2', '2008-08-21 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက(၃)ထားဝယ်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1560, 'မဂျူးဂျူးမြတ်မှုံကျော်', NULL, '-', 'Level-2', '2008-08-09 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'မေတ္တာစိုးကိုယ်ပိုင်ကျောင်း', 'ကော့သောင်း', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1561, 'မဇင်နုမေအောင်', NULL, '-', 'Level-2', '2008-05-09 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အလက-ဥတ္တူ', 'သရက်ချောင်း', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1562, 'မထက်ထက်ထွေး', NULL, '-', 'Level-2', '2008-03-05 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ(ခွဲ)စစ်ပြဲ', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1563, 'မအိမြတ်ရွှေဇင်ထွန်း', NULL, '-', 'Level-2', '2009-02-23 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ(ခွဲ)ဂုံညှင်းဆိပ်', 'သရက်ချောင်း', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1564, 'မစနိုး', NULL, '-', 'Level-2', '2009-01-27 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အလက-ကြာအင်း', 'သရက်ချောင်း', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1565, 'မယဉ်မွန်မွှေး', NULL, '-', 'Level-2', '2008-08-20 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက(၁)ထားဝယ်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1566, 'မစုဖူးသက်', NULL, '-', 'Level-2', '2008-09-14 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ(ခွဲ)သရက်နှစ်ခွ', 'သရက်ချောင်း', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1567, 'မနှင်းမိုးဖြူ', NULL, '-', 'Level-2', '2009-05-30 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'လ(ခွဲ)ဇဟာ', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1568, 'မပိုးရွှေရီစံ', NULL, '-', 'Level-2', '2009-01-07 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အလက(၂)ထားဝယ်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1569, 'မအိသန္တာစိုး', NULL, '-', 'Level-2', '2008-08-31 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက-မောင်မယ်ရှောင်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1570, 'မချမ်းမြေ့သံစဉ်', NULL, '-', 'Level-2', '2009-03-30 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက-မောင်မယ်ရှောင်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1571, 'မဝိုင်းမြတ်နိုး', NULL, '-', 'Level-2', '2009-05-13 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ(ခွဲ)မြို့ဟောင်း', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1572, 'မအေးအေးစန်း', NULL, '-', 'Level-2', '2008-04-10 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက-မောင်းမကန်', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1573, 'မမီမီဇော်', NULL, '-', 'Level-2', '2008-01-24 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'မူလွန်-ကမြောကြီး', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1574, 'မယုစန္ဒီကျော်', NULL, '-', 'Level-2', '2009-12-09 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက(၃)ထားဝယ်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1575, 'မစုမြတ်နိုး', NULL, '-', 'Level-2', '2009-07-25 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက(၃)ထားဝယ်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1576, 'မသဲသဲဝေဇင်', NULL, '-', 'Level-2', '2008-08-22 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အလက(၂)ထားဝယ်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1577, 'မယဉ်ကျေးဖြူစင်', NULL, '-', 'Level-2', '2008-04-10 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက(၃)ထားဝယ်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1578, 'မဟေမာဖြိုး', NULL, '-', 'Level-2', '2008-12-12 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ(ခွဲ)မြို့ဟောင်း', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1579, 'မပြည့်ပြည့်မြတ်', NULL, '-', 'Level-2', '2009-01-01 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ(ခွဲ)မြို့ဟောင်း', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1580, 'မဂျူးဂျူးရတနာလှိုင်', NULL, '-', 'Level-2', '2008-08-09 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ(ခွဲ)မြို့ဟောင်း', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1581, 'မအိဖြူစိုး', NULL, '-', 'Level-2', '2009-09-01 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'လ(ခွဲ)ဇဟာ', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1582, 'မလွင်လွင်ဦး', NULL, '-', 'Level-2', '2009-01-04 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'လ(ခွဲ)ဇဟာ', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1583, 'မသော်တာဝတီနိုင်', NULL, '-', 'Level-2', '2008-07-11 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက(၃)ထားဝယ်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1584, 'မဖြိုးပြည့်သဇင်', NULL, '-', 'Level-2', '2009-11-01 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အလက-သင်းကျွန်း', 'သရက်ချောင်း', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1585, 'မယမုံအောင်ဇော်', NULL, '-', 'Level-2', '2008-11-19 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အလက-သင်းကျွန်း', 'သရက်ချောင်း', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1586, 'မပုလဲဖြူဖြူ', NULL, '-', 'Level-2', '2009-08-13 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက-ကလိန်အောင်', 'ရေဖြူ', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1587, 'မငုဝါစိုး', NULL, '-', 'Level-2', '2009-02-16 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက-သကျက်တော', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1588, 'မငုဝါလှိုင်', NULL, '-', 'Level-2', '2009-10-01 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက(၆)ထားဝယ်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1589, 'မဇင်သင်္ကြန်', NULL, '-', 'Level-2', '2009-04-14 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက-ပန်းဒလဲ', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1590, 'မချမ်းမြေ့ဖြူဇင်', NULL, '-', 'Level-2', '2009-03-30 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ(ခွဲ)မြို့ဟောင်း', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1591, 'မမေသင်္ကြန်', NULL, '-', 'Level-2', '2009-10-04 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက-ပန်းဒလဲ', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1592, 'မဇင်ဇင်ဖူး', NULL, '-', 'Level-2', '2009-05-05 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'ထ(ခွဲ)မြို့ဟောင်း', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1593, 'မနှင်းဝင့်ဝါ', NULL, '-', 'Level-2', '2009-07-03 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အလက(၂)ထားဝယ်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1594, 'မနဒီဆူး', NULL, '-', 'Level-2', '2008-08-11 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အလက(ခွဲ)ကျောက်လှေကား', 'သရက်ချောင်း', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1595, 'မစုဝေနှင်း', NULL, '-', 'Level-2', '2009-04-21 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:32', '2026-01-20 01:56:32', 'အထက(၁)ထားဝယ်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1596, 'မသွယ်ဇင်မိုး', NULL, '-', 'Level-2', '2007-02-11 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'ထ(ခွဲ)ဝေဒီ', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1597, 'မဆွေဇင်ဝင့်', NULL, '-', 'Level-2', '2008-11-25 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက(၂)ထားဝယ်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1598, 'မမေဇင်ဇော်', NULL, '-', 'Level-2', '2009-07-30 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အလက-ကြာအင်း', 'သရက်ချောင်း', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1599, 'မထက်အိရွှန်းဝေ', NULL, '-', 'Level-2', '2009-02-24 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက-ရလိုင်', 'ရေဖြူ', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1600, 'မဇင်ဇင်မိုး', NULL, '-', 'Level-2', '2008-12-14 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက-မောင်းမကန်', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1601, 'မထာဝစဉ်ကျော်', NULL, '-', 'Level-2', '2008-06-12 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက-ကနက်သီရီ', 'သရက်ချောင်း', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1602, 'မအိသက်ခိုင်', NULL, '-', 'Level-2', '2009-07-26 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက-ကနက်သီရီ', 'သရက်ချောင်း', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1603, 'မခင်မျိုးခိုင်', NULL, '-', 'Level-2', '2008-06-10 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက-ကနက်သီရီ', 'သရက်ချောင်း', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1604, 'မမို့မို့ခြူး', NULL, '-', 'Level-2', '2008-08-08 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက(၂)ထားဝယ်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1605, 'မအိသွယ်ဇင်ဦး', NULL, '-', 'Level-2', '2008-11-30 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက-ညင်းထွေး', 'ရေဖြူ', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1606, 'မဖြူဖြူစင်', NULL, '-', 'Level-2', '2008-09-18 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက-ကမြောကင်း', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1607, 'မတွယ်တာလှိုင်စိုး', NULL, '-', 'Level-2', '2008-05-17 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက-အောက်ရေဖြူ', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1608, 'မဆုပြည့်ရတနာ', NULL, '-', 'Level-2', '2009-09-26 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက-ကမြောကင်း', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1609, 'မချောပြည့်သဇင်', NULL, '-', 'Level-2', '2009-01-19 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက(၁)ထားဝယ်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1610, 'မသဇင်ဖြူ', NULL, '-', 'Level-2', '2009-07-10 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက-ကမြောကင်း', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1611, 'မနှင်းအိလွင်', NULL, '-', 'Level-2', '2008-04-05 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက-ကမြောကင်း', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1612, 'မကြယ်စင်လင်း', NULL, '-', 'Level-2', '2008-05-19 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အလက-ရှမ္မတွင်း', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1613, 'မဖြိုးသဇင်ဝင့်ငုံ', NULL, '-', 'Level-2', '2009-05-14 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အလက-ရှမ္မတွင်း', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1614, 'မဇူးပြည့်ပြည့်မိုး', NULL, '-', 'Level-2', '2008-08-19 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အလက-ရှမ္မတွင်း', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1615, 'မလဝန်းရွှေရည်', NULL, '-', 'Level-2', '2009-03-04 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အမက-ကမြောကြီး', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1616, 'မစိုင်းရမုံ', NULL, '-', 'Level-2', '2007-11-03 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အလက-ခမောင်းချောင်း', 'ရေဖြူ', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1617, 'မအိရွှေရည်ထွန်း', NULL, '-', 'Level-2', '2008-07-07 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'ထ(ခွဲ)တောင်သုံးလုံး', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1618, 'မမေသက်ခိုင်', NULL, '-', 'Level-2', '2008-09-23 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'မူလွန်-ပြင်ကြီး', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1619, 'မယွန်းနေခြည်ဦး', NULL, '-', 'Level-2', '2008-10-15 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက(၂)ထားဝယ်', 'ထားဝယ်', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1620, 'မနေခြည်လင်းလက်', NULL, '-', 'Level-2', '2009-06-13 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'ထ(ခွဲ)သပြေရှောင်', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1621, 'မကြည်နူးဝေ', NULL, '-', 'Level-2', '2008-08-25 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'မူလွန်-မကျွန်းမော်', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1622, 'မအေးပြည့်မော်', NULL, '-', 'Level-2', '2009-04-09 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'ထ(ခွဲ)ငပိတက်ကြီး', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1623, 'မဇင်ယွန်းထက်', NULL, '-', 'Level-2', '2009-02-20 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'မူလွန်-ကျောက်ဆင်', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1624, 'မခိုင်ဇင်ဝေ', NULL, '-', 'Level-2', '2008-04-10 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'မူလွန်-ကျောက်ဆင်', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1625, 'မရှင်းမြတ်သဇင်', NULL, '-', 'Level-2', '2009-07-22 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'ထ(ခွဲ)မြို့ဟောင်း', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1626, 'မမိုးမိုးနွယ်', NULL, '-', 'Level-2', '2008-04-29 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'လ(ခွဲ)ငပိတက်ငယ်', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1627, 'မထက်မြတ်သဇင်ကျော်', NULL, '-', 'Level-2', '2008-06-22 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက-ညောင်ဇင်', 'သရက်ချောင်း', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1628, 'မကေဝါမိုး', NULL, '-', 'Level-2', '2008-04-08 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'ထ-အောက်ရေဖြူ', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1629, 'မစွမ်းရည်ထက်', NULL, '-', 'Level-2', '2009-03-17 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'လ-ကြာအင်း', 'သရက်ချောင်း', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1630, 'မသန်းသန်းဖြိုး', NULL, '-', 'Level-2', '2008-01-25 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'ထ(ခွဲ)ငပိတက်ငယ်', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1631, 'မဇူလိုင်မိုး', NULL, '-', 'Level-2', '2008-07-22 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'ထ(ခွဲ)ကြက်ယက်တွင်း', 'လောင်းလုံး', 'G-6', '၂၀၂၅-၂၀၂၆', NULL),
(1632, 'မောင်လင်းမြင့်မြတ်အောင်', NULL, '-', 'Level-3', '2009-07-25 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'ထ(ခွဲ)မြို့ဟောင်း', 'လောင်းလုံး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1633, 'မောင်ရဲထက်အောင်', NULL, '-', 'Level-3', '2009-12-19 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အလက-ကင်းရှေ့', 'သရက်ချောင်း', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1634, 'မောင်နိုင်းနိုင်းဝမ်း', NULL, '-', 'Level-3', '2007-09-01 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက(၄)ထားဝယ်', 'ထားဝယ်', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1635, 'မောင်သုဘောဂကျော်', NULL, '-', 'Level-3', '2007-12-16 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက-ရလိုင်', 'ရေဖြူ', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1636, 'မောင်ထက်လင်းအောင်', NULL, '-', 'Level-3', '2007-07-14 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက-ကနက်သီရိ', 'သရက်ချောင်း', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1637, 'မောင်ထက်မြတ်ကို', NULL, '-', 'Level-3', '2008-06-04 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက(၂)ထားဝယ်', 'ထားဝယ်', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1638, 'မောင်ထက်မြတ်ဇော်', NULL, '-', 'Level-3', '2008-07-04 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက(၂)ထားဝယ်', 'ထားဝယ်', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1639, 'မောင်ထက်မြတ်စိုး', NULL, '-', 'Level-3', '2008-07-04 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက(၂)ထားဝယ်', 'ထားဝယ်', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1641, 'မောင်ဇေယျသွင်', NULL, '-', 'Level-3', '2008-04-29 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက-ချောင်းဝပြင်', 'သရက်ချောင်း', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1642, 'မောင်ရဲမြတ်ကျော်', NULL, '-', 'Level-3', '2007-08-08 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အလက(၂) ထားဝယ်', 'ထားဝယ်', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1643, 'မောင်ဇွဲနိုင်စိုး', NULL, '-', 'Level-3', '2009-07-14 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက(ခွဲ)သဘော့ဆိပ်', 'လောင်းလုံး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1644, 'မောင်ငွေဇင်ဖြိုး', NULL, '-', 'Level-3', '2007-08-25 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက(၇)ထားဝယ်', 'ထားဝယ်', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1645, 'မောင်စည်သူလင်းဆက်', NULL, '-', 'Level-3', '2008-01-15 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက(ခွဲ)စခန်းကြီး', 'လောင်းလုံး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1646, 'မောင်တိုးလင်းမောင်', NULL, '-', 'Level-3', '2008-01-26 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက-လောင်းလုံး', 'လောင်းလုံး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1647, 'မောင်အုပ်စိုးပြည့်', NULL, '-', 'Level-3', '2007-09-20 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက(၇)ထားဝယ်', 'ထားဝယ်', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1648, 'မောင်အာရုဏ်ဦး', NULL, '-', 'Level-3', '2007-08-26 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အလက-မောင်းမကန်', 'လောင်းလုံး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1649, 'မောင်မြတ်မိုးဟိန်း', NULL, '-', 'Level-3', '2007-10-11 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက(၃)ထားဝယ်', 'ထားဝယ်', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1650, 'မောင်မင်းခန့်ကျော်', NULL, '-', 'Level-3', '2008-05-28 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'ထ-သရက်ချောင်း', 'သရက်ချောင်း', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1651, 'မောင်ဥက္ကာမင်းခန့်', NULL, '-', 'Level-3', '2007-11-04 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'မူလွန်-ဆန်းချီ', 'ထားဝယ်', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1652, 'မောင်ကောင်းအုပ်စိုး', NULL, '-', 'Level-3', '2007-11-19 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'လ(ခွဲ)အောက်ကျောက်ဝပ်', 'လောင်းလုံး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1653, 'မောင်ဟိန်းမင်းထက်', NULL, '-', 'Level-3', '2007-08-17 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'လ(ခွဲ)-ညှင်းမော်', 'လောင်းလုံး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1654, 'မောင်လမင်းမောင်', NULL, '-', 'Level-3', '2008-08-20 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'ထ(ခွဲ)ဂုံညှင်းဆိပ်', 'သရက်ချောင်း', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1655, 'မမိုးပြည့်ပြည့်စိုး', NULL, '-', 'Level-3', '2008-05-08 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက(၄)ထားဝယ်', 'ထားဝယ်', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1656, 'မသဲစုလှိုင်', NULL, '-', 'Level-3', '2008-06-27 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'ထ(ခွဲ)သရက်နှစ်ခွ', 'သရက်ချောင်း', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1657, 'မမေယုလွင်', NULL, '-', 'Level-3', '2008-01-10 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:33', '2026-01-20 01:56:33', 'အထက-မောင်မယ်ရှောင်', 'ထားဝယ်', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1658, 'မမိုးပြည့်ပြည့်အောင်', NULL, '-', 'Level-3', '2007-11-11 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:34', '2026-01-20 01:56:34', 'အလက-ဥတ္တူ', 'သရက်ချောင်း', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1659, 'မလိမ္မာနွေး', NULL, '-', 'Level-3', '2008-08-02 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:34', '2026-01-20 01:56:34', 'အလက-ဥတ္တူ', 'သရက်ချောင်း', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1660, 'မဇူးရတီလတ်', NULL, '-', 'Level-3', '2007-11-27 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:34', '2026-01-20 01:56:34', 'သာသနမာမက\nဘုန်းတော်ကြီးသင် ပညာရေးကျောင်း\nမင်္ဂလာဒုံမြို့နယ်', 'ထားဝယ်', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1661, 'မကေဇင်သက်', NULL, '-', 'Level-3', '2008-03-03 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:34', '2026-01-20 01:56:34', 'အလက-ဥတ္တူ', 'သရက်ချောင်း', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1662, 'မယွန်းရတီထွန်း', NULL, '-', 'Level-3', '2008-04-30 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:34', '2026-01-20 01:56:34', 'မူလွန်-ဆန်းချီ', 'ထားဝယ်', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1663, 'မမို့ဟေမာန်အောင်', NULL, '-', 'Level-3', '2007-12-14 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:34', '2026-01-20 01:56:34', 'လ(ခွဲ)ဇဟာ', 'ထားဝယ်', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1664, 'မသင်းစီခိုင်', NULL, '-', 'Level-3', '2007-12-28 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:34', '2026-01-20 01:56:34', 'မူလွန်-ဇာဒီဝင်း', 'ပုလော', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1665, 'မအေးချမ်းဖြူဖွေး', NULL, '-', 'Level-3', '2008-01-27 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:34', '2026-01-20 01:56:34', 'အထက(၃)ထားဝယ်', 'ထားဝယ်', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1666, 'မသန္တာဆက်', NULL, '-', 'Level-3', '2007-08-16 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:34', '2026-01-20 01:56:34', 'အထက-သကျက်တော', 'လောင်းလုံး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1667, 'မမေခင်ဇော်', NULL, '-', 'Level-3', '2007-09-08 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:34', '2026-01-20 01:56:34', 'အလက-ကြာအင်း', 'သရက်ချောင်း', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1668, 'မအိနန္ဒာစိုး', NULL, '-', 'Level-3', '2007-12-08 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:34', '2026-01-20 01:56:34', 'လ(ခွဲ)ကျောက်လှေကား', 'သရက်ချောင်း', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1669, 'မကေဇင်ကို', NULL, '-', 'Level-3', '2007-08-25 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:34', '2026-01-20 01:56:34', 'ထ-အေးချမ်းသာ', 'ကော့သောင်း', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1670, 'မသဥ္ဇာဝင်း', NULL, '-', 'Level-3', '2008-06-27 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အလက-သင်းကျွန်း', 'သရက်ချောင်း', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1671, 'မထက်ထက်လင်း', NULL, '-', 'Level-3', '2008-01-03 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက-ဖောင်းတော', 'ရေဖြူ', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1672, 'မဝင်းပြည့်စိုး', NULL, '-', 'Level-3', '2008-06-18 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက-ဖောင်းတော', 'ရေဖြူ', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1673, 'မအိသဥ္ဇာကို', NULL, '-', 'Level-3', '2007-11-11 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက(၂) ထားဝယ်', 'ထားဝယ်', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1674, 'မသူဇာဖြိုး', NULL, '-', 'Level-3', '2007-04-12 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက-မောင်းမကန်', 'လောင်းလုံး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1675, 'မသဇင်နွယ်', NULL, '-', 'Level-3', '2007-08-30 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'ထ(ခွဲ) စော်ဖျား', 'သရက်ချောင်း', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1676, 'မနွေဦးပြည့်ပြည့်အောင်', NULL, '-', 'Level-3', '2007-01-09 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'ထ(ခွဲ) စခန်းကြီး', 'လောင်းလုံး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1677, 'မမေမြတ်နိုး', NULL, '-', 'Level-3', '2007-08-20 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'မူလွန်-ရန်တောင်', 'သရက်ချောင်း', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1678, 'မပွင့်ဝတီအောင်', NULL, '-', 'Level-3', '2008-01-24 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက-ဖောင်းတော', 'ရေဖြူ', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1679, 'မယွန်းနဒီမျိုး', NULL, '-', 'Level-3', '2007-03-10 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'မူလွန် - အင်းဇောက်', 'လောင်းလုံး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1680, 'နော်သနေးဖော', NULL, '-', 'Level-3', '2007-08-20 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက - ကလိန်အောင်', 'ရေဖြူ', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1681, 'မနွေးနွေးလှိုင်', NULL, '-', 'Level-3', '2007-12-29 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'မူလွန် - မကျွန်းမော်', 'လောင်းလုံး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1682, 'မဝတ်ရည်နွေး', NULL, '-', 'Level-3', '2007-11-21 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'မူလွန် - မကျွန်းမော်', 'လောင်းလုံး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1683, 'မစုမြတ်နိုး', NULL, '-', 'Level-3', '2008-06-17 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက(၄) ထားဝယ်', 'ထားဝယ်', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1684, 'မဖြူစံပယ်', NULL, '-', 'Level-3', '2008-03-27 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'မူလွန် - ဥဿရံ', 'ထားဝယ်', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1685, 'မအေးချမ်းပြည့်', NULL, '-', 'Level-3', '2007-01-08 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက(ခွဲ) သဘော့ဆိပ်', 'လောင်းလုံး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1686, 'မအိလှိုင်ဖြိုး', NULL, '-', 'Level-3', '2008-03-27 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက - လဲရှောင်', 'ရေဖြူ', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1687, 'မနော်ခရစ်စတီးနား', NULL, '-', 'Level-3', '2008-05-16 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက(၂) ဒဂုံအရှေ့', 'ရန်ကုန်', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1688, 'မဇီဇဝါကျော်', NULL, '-', 'Level-3', '2008-05-02 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'မူလွန် - ဘဝါကမ်းခြေ', 'ရေဖြူ', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1689, 'မသူသူဇင်', NULL, '-', 'Level-3', '2008-11-01 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက - ဖောင်းတော', 'ရေဖြူ', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1690, 'မရှင်းသန့်စိုး', NULL, '-', 'Level-3', '2008-06-07 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'မူလွန် - ဘဝါကမ်းခြေ', 'ရေဖြူ', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1691, 'မနန္ဒာစိုး', NULL, '-', 'Level-3', '2007-08-14 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'မူလွန်-ပြင်ကြီး', 'လောင်းလုံး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1692, 'မရတနာလှိုင်', NULL, '-', 'Level-3', '2007-08-10 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'ထ-မောင်းမကန်', 'လောင်းလုံး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1693, 'မသီရိမူမူဇော်', NULL, '-', 'Level-3', '2008-03-28 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'ထ(ခွဲ)သရက်နှစ်ခွ', 'သရက်ချောင်း', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1694, 'မနန္ဒာထွေး', NULL, '-', 'Level-3', '2007-11-24 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက-အောက်ရေဖြူ', 'လောင်းလုံး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1695, 'နော်ဖောအယ်လယ်သန့်', NULL, '-', 'Level-3', '2007-07-01 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'ထ(ခွဲ)အက်အက်', 'သရက်ချောင်း', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1696, 'မခရေဖူးပွင့်ဝိုင်း', NULL, '-', 'Level-3', '2007-03-12 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'လ(ခွ)ညှင်းမော်', 'လောင်းလုံး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL);
INSERT INTO `students` (`id`, `student_name`, `photo`, `nrc`, `level`, `dob`, `gender`, `regions_state_id`, `distinct_id`, `township_id`, `school_info_id`, `created_at`, `updated_at`, `last_attended_school_name`, `last_attended_school_township`, `last_attended_school_grade`, `last_attended_school_year`, `remark`) VALUES
(1697, 'မအိန္ဒြာမြတ်နိုင်', NULL, '-', 'Level-3', '2008-05-25 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက-ညင်းထွေး', 'ရေဖြူ', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1698, 'မအိဇင်ဖြိုး', NULL, '-', 'Level-3', '2007-12-23 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အမက-ပြင်ကြီး', 'လောင်းလုံး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1699, 'မရှိန်းသိရိဝေနွယ်', NULL, '-', 'Level-3', '2007-09-06 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'မူလွန်-ပန်းတင်အင်း', 'လောင်းလုံး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1700, 'မအိအိဖွေး', NULL, '-', 'Level-3', '2007-09-04 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'မူလွန်-အင်းဇောက်', 'လောင်းလုံး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1701, 'မအိမ့်သဇင်ကျော်', NULL, '-', 'Level-3', '2008-04-27 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'မူလွန်-ထိန်လယ်', 'လောင်းလုံး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1702, 'မခိုင်သဇင်ဦး', NULL, '-', 'Level-3', '2007-12-02 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'ထ-ကမြောကင်း', 'လောင်းလုံး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1703, 'မောင်ဇော်မင်းခန့်', NULL, '-', 'Level-3', '2007-07-19 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'လ-ဥတ္တူ', 'သရက်ချောင်း', 'G-8', '၂၀၂၅-၂၀၂၆', NULL),
(1704, 'မောင်စိုးပြည့်အောင်', NULL, '-', 'Level-3', '2007-08-28 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'မူလွန်-စုံစင်', 'သရက်ချောင်း', 'G-8', '၂၀၂၅-၂၀၂၆', NULL),
(1705, 'မောင်ဇေပိုင်ဦး', NULL, '-', 'Level-3', '2007-08-22 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'ထ(ခွဲ) သရက်နှစ်ခွ', 'သရက်ချောင်း', 'G-8', '၂၀၂၅-၂၀၂၆', NULL),
(1706, 'မောင်ထက်နိုင်လင်း', NULL, '-', 'Level-3', '2007-08-24 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက - ရလိုင်', 'ရေဖြူ', 'G-8', '၂၀၂၅-၂၀၂၆', NULL),
(1707, 'မောင်ဝဏ္ဏစိုးအောင်', NULL, '-', 'Level-3', '2007-08-31 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက(၁)ထားဝယ်', 'ထားဝယ်', 'G-8', '၂၀၂၅-၂၀၂၆', NULL),
(1708, 'မောင်နိုင်အောင်ဖြိုး', NULL, '-', 'Level-3', '2007-12-10 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက(၁)ထားဝယ်', 'ထားဝယ်', 'G-8', '၂၀၂၅-၂၀၂၆', NULL),
(1709, 'မောင်ဝင်းကျော်ကျော်', NULL, '-', 'Level-3', '2008-03-12 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'မူလွန်ဘဝါကမ်းခြေ', 'ရေဖြူ', 'G-8', '၂၀၂၅-၂၀၂၆', NULL),
(1710, 'မောင်ဟိန်းကြယ်စင်', NULL, '-', 'Level-3', '2007-08-08 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'လ(ခွဲ)ကျောက်လှေကား', 'သရက်ချောင်း', 'G-8', '၂၀၂၅-၂၀၂၆', NULL),
(1711, 'မောင်မင်းခန့်သူရိန်', NULL, '-', 'Level-3', '2007-08-22 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက(၁)ထားဝယ်', 'ထားဝယ်', 'G-8', '၂၀၂၅-၂၀၂၆', NULL),
(1712, 'စောလေးဘွဲ့မှူး', NULL, '-', 'Level-3', '2007-07-11 00:00:00', 'ကျား', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက(ခွဲ)ညောင်တုန်း', 'ထားဝယ်', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1713, 'မသီရိအောင်', NULL, '-', 'Level-3', '2007-11-23 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'မူလွန်-ရန်တောင်', 'သရက်ချောင်း', 'G-8', '၂၀၂၅-၂၀၂၆', NULL),
(1714, 'မယွန်းရတီမိုးဇော်', NULL, '-', 'Level-3', '2007-10-28 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက(၁)ထားဝယ်', 'ထားဝယ်', 'G-8', '၂၀၂၅-၂၀၂၆', NULL),
(1715, 'မခင်သူသူမြတ်', NULL, '-', 'Level-3', '2007-09-23 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက-သရက်ချောင်း', 'သရက်ချောင်း', 'G-8', '၂၀၂၅-၂၀၂၆', NULL),
(1716, 'မအေကေထွေး', NULL, '-', 'Level-3', '2007-11-08 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'ထ(ခွဲ) သရက်နှစ်ခွ', 'သရက်ချောင်း', 'G-8', '၂၀၂၅-၂၀၂၆', NULL),
(1717, 'မယဉ်လဲ့လဲ့ဝေ', NULL, '-', 'Level-3', '2007-07-22 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက - ကနက်သီရိ', 'သရက်ချောင်း', 'G-8', '၂၀၂၅-၂၀၂၆', NULL),
(1718, 'မမာလွင်စိုး', NULL, '-', 'Level-3', '2007-06-12 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'မူလွန် - ထွက်ဝ', 'ရေဖြူ', 'G-8', '၂၀၂၅-၂၀၂၆', NULL),
(1719, 'မဇင်ဇင်စိုး', NULL, '-', 'Level-3', '2007-11-10 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'မူလွန် -ဘဝါကမ်းခြေ', 'ရေဖြူ', 'G-8', '၂၀၂၅-၂၀၂၆', NULL),
(1720, 'မမေသူကိုကို', NULL, '-', 'Level-3', '2007-08-03 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အလက-သဲချောင်း', 'ရေဖြူ', 'G-8', '၂၀၂၅-၂၀၂၆', NULL),
(1721, 'မဝိုင်းစုထွေး', NULL, '-', 'Level-3', '2007-03-12 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'မူလွန်-ပန်းတင်အင်း', 'လောင်းလုံး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1722, 'မအိကြယ်စင်', NULL, '-', 'Level-3', '2008-01-05 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက-ပကာရီ', 'ထားဝယ်', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1723, 'မစိုင်းရမုံ', NULL, '-', 'Level-3', '2007-03-11 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အမက-ခမောက်ချောင်း', 'ရေဖြူ', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1724, 'မနဝရတ်', NULL, '-', 'Level-3', '2007-12-29 00:00:00', 'မ', 19, 58, 92, 103, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက-ပကာရီ', 'ထားဝယ်', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1725, 'မောင်လှိုင်းထက်ကျော်', NULL, '-', 'Level-1', '2013-05-12 00:00:00', 'ကျား', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'ဘက. စင်္ကြန်တောင်', 'ပြည်', 'NFPE Level.2', '၂၀၂၅-၂၀၂၆', NULL),
(1726, 'မောင်ရဲမင်းသူ', NULL, '-', 'Level-1', '2010-10-29 00:00:00', 'ကျား', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'ဘက. စင်္ကြန်တောင်', 'ပြည်', 'NFPE Level.2', '၂၀၂၅-၂၀၂၆', NULL),
(1727, 'မောင်ချစ်ငြိမ်းသူ', NULL, '-', 'Level-1', '2010-09-13 00:00:00', 'ကျား', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'မူလွန်သ‌န္ဓေပင်', 'ပြည်', 'grade.5', '၂၀၂၅-၂၀၂၆', NULL),
(1728, 'မောင်ချမ်းငြိမ်းသူ', NULL, '-', 'Level-1', '2010-09-13 00:00:00', 'ကျား', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'မူလွန်သ‌န္ဓေပင်', 'ပြည်', 'grade.5', '၂၀၂၅-၂၀၂၆', NULL),
(1729, 'မောင်ရှိုင်းကိုကိုထွဋ်', NULL, '-', 'Level-1', '2012-02-29 00:00:00', 'ကျား', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'ဘက. စင်္ကြန်တောင်', 'ပြည်', 'grade.5', '၂၀၂၅-၂၀၂၆', NULL),
(1730, 'မောင်ရှိုင်းညီညီထွဋ်', NULL, '-', 'Level-1', '2012-02-29 00:00:00', 'ကျား', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'ဘက. စင်္ကြန်တောင်', 'ပြည်', 'grade.5', '၂၀၂၅-၂၀၂၆', NULL),
(1731, 'မောင်အာကာဖြိုးပြည့်', NULL, '-', 'Level-1', '2012-07-25 00:00:00', 'ကျား', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အ.မ.က(လွန်)', 'ပြည်', 'grade.4(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1732, 'မောင်အားမာန်', NULL, '-', 'Level-1', '2011-05-13 00:00:00', 'ကျား', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'ကိုးသောင်းnfpe', 'ပြည်', 'NFPE Level.2', '၂၀၂၅-၂၀၂၆', NULL),
(1733, 'မောင်စိုပြေဟိန်း', NULL, '-', 'Level-1', '2010-03-15 00:00:00', 'ကျား', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အ.ထ.က', 'ပြည်', 'grade.4(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1734, 'မပန်းသွန်းဝသုန်', NULL, '-', 'Level-1', '2010-09-09 00:00:00', 'မ', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'ကိုးသောင်းnfpe', 'ပြည်', 'NFPE Level.2', '၂၀၂၅-၂၀၂၆', NULL),
(1735, 'မမေရှင်းသန့်', NULL, '-', 'Level-1', '2010-04-22 00:00:00', 'မ', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အ.မ.က(၁၈)', 'ပြည်', 'grade.5', '၂၀၂၅-၂၀၂၆', NULL),
(1736, 'မရွှန်းမဒီအောင်', NULL, '-', 'Level-1', '2013-09-07 00:00:00', 'မ', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'ဘက. စင်္ကြန်တောင်', 'ပြည်', 'NFPE Level.2', '၂၀၂၅-၂၀၂၆', NULL),
(1737, 'မဖြူစင်အောင်', NULL, '-', 'Level-1', '2012-10-11 00:00:00', 'မ', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'ဘက. စင်္ကြန်တောင်', 'ပြည်', 'NFPE Level.2', '၂၀၂၅-၂၀၂၆', NULL),
(1738, 'မောင်မြတ်ဘုန်းသန့်', NULL, '-', 'Level-1', '2012-01-05 00:00:00', 'ကျား', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'ဘက. စင်္ကြန်တောင်', 'ပြည်', 'NFPE level.2', '၂၀၂၅-၂၀၂၆', NULL),
(1739, 'မောင်အောင်မင်းခန့်', NULL, '-', 'Level-3', '2007-02-04 00:00:00', 'ကျား', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'PEC', 'ပြည်', 'grade.6(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1740, 'မောင်ခန့်ဝေဟိန်း', NULL, '-', 'Level-3', '2008-03-10 00:00:00', 'ကျား', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အ.ထ.က(၁)', 'ပြည်', 'grade.6(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1741, 'မောင်ဉာဏ်ဘုန်းစည်သူ', NULL, '-', 'Level-3', '2010-06-27 00:00:00', 'ကျား', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အ.ထ.က(၁)', 'ပြည်', 'grade.6(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1742, 'ဆလိုင်းအောင်ဘုန်းထက်', NULL, '-', 'Level-3', '2007-08-12 00:00:00', 'ကျား', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အ.ထ.က(၄)', 'ပြည်', 'grade.6(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1743, 'မောင်ငြိမ်းချမ်းအောင်', NULL, '-', 'Level-3', '2007-11-21 00:00:00', 'ကျား', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အ.ထ.က', 'ပြည်', 'grade.6(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1744, 'မောင်ကောင်းချမ်းဗိုလ်', NULL, '-', 'Level-3', '2008-08-18 00:00:00', 'ကျား', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အ.ထ.က(ခွဲ)', 'ပြည်', 'grade.6(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1745, 'မောင်အောင်စွမ်းပိုင်', NULL, '-', 'Level-3', '2009-10-11 00:00:00', 'ကျား', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အ.ထ.က', 'ပြည်', 'grade.7', '၂၀၂၅-၂၀၂၆', NULL),
(1746, 'မအေးချမ်းမွန်', NULL, '-', 'Level-3', '2007-09-23 00:00:00', 'မ', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အ.ထ.က', 'ပြည်', 'grade.6(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1747, 'မခင်ရတနာငြိမ်း', NULL, '-', 'Level-3', '2009-03-09 00:00:00', 'မ', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'စင်္ကြန်တောင်', 'ပြည်', 'grade.6(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1748, 'မနှင်းဝတ်ရည်ဇော်', NULL, '-', 'Level-3', '2010-01-30 00:00:00', 'မ', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'စင်္ကြန်တောင်', 'ပြည်', 'grade.6(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1749, 'မတင့်တင့်ဝေ', NULL, '-', 'Level-3', '2008-03-21 00:00:00', 'မ', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'PEC', 'ပြည်', 'grade.6(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1750, 'မသီရိလတ်', NULL, '-', 'Level-3', '2008-06-22 00:00:00', 'မ', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'ရေနံ့သာအ.မ.က', 'ပြည်', 'grade.6(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1751, 'မခိုင်သဉ္ဇာမျိုး', NULL, '-', 'Level-3', '2007-12-31 00:00:00', 'မ', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အ.ထ.က(၃)', 'ပြည်', 'grade.6(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1752, 'မောင်လရောင်ထွန်း', NULL, '-', 'Level-3', '2007-06-28 00:00:00', 'ကျား', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အ.ထ.က(မင်းကွတ်)', 'ပြည်', 'grade.6(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1753, 'မောင်သက်မှူးဇော်', NULL, '-', 'Level-3', '2008-09-19 00:00:00', 'ကျား', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အ.လ.က(ဘွဲ့ပင်ကန်)', 'ပြည်', 'grade.6(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1754, 'မစုမြတ်ရတီဦး', NULL, '-', 'Level-3', '2009-04-01 00:00:00', 'မ', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'ဒန်းဒေါင့်(မူလွန်)', 'ပြည်', 'grade.7', '၂၀၂၅-၂၀၂၆', NULL),
(1755, 'မောင်ကောင်းဝေယံ', NULL, '-', 'Level-3', '2009-05-01 00:00:00', 'ကျား', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အ.ထ.က(၁)', 'ရေနံချောင်း', 'grade.7', '၂၀၂၅-၂၀၂၆', NULL),
(1756, 'မအိမ့်ရွှေဇင်မှူး', NULL, '-', 'Level-3', '2010-01-24 00:00:00', 'မ', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အ.မ.က(၈)', 'ရေနံချောင်း', 'grade.6(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1757, 'မသဲနိုနိုအောင်', NULL, '-', 'Level-3', '2009-04-03 00:00:00', 'မ', 4, 59, 93, 104, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အ.ထ.က(၄)', 'ရေနံချောင်း', 'grade.7', '၂၀၂၅-၂၀၂၆', NULL),
(1758, 'မောင်လျှံပြည့်ဟိန်း', NULL, '-', 'Level-1', '2010-11-17 00:00:00', 'ကျား', 14, 60, 94, 105, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'NFPE၊အမက၊ကင်း၊မကွေး', 'မကွေး', 'NFPE၊ Level-2', '၂၀၂၅-၂၀၂၆', NULL),
(1759, 'မောင်လမင်းထက်', NULL, '-', 'Level-1', '2010-03-13 00:00:00', 'ကျား', 14, 60, 94, 105, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက(၄)၊မကွေးမြို့', 'မကွေး', 'စတုတ္ထတန်း(ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1760, 'မောင်ဆောင်းလင်းလက်မောင်', NULL, '-', 'Level-1', '2010-05-18 00:00:00', 'ကျား', 14, 60, 94, 105, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက(၄)၊မကွေးမြို့', 'မကွေး', 'G-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1761, 'မောင်ရဲရင့်သူရိန်', NULL, '-', 'Level-1', '2010-05-25 00:00:00', 'ကျား', 14, 60, 94, 105, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက၊သရက်တော၊စလင်း', 'စလင်း', 'စတုတ္ထတန်း(ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1762, 'မောင်အောင်ဖြိုးခန့်', NULL, '-', 'Level-1', '2009-11-29 00:00:00', 'ကျား', 14, 60, 94, 105, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အမက၊ထောက်ရှာပင်ကျေးရွာ\nမင်းဘူး(စကု)မြို့နယ်', 'မင်းဘူး', 'စတုတ္ထတန်း(ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1763, 'မမိုးမိုးမြင့်အောင်', NULL, '-', 'Level-1', '2012-09-10 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'NFPE (Audio)', '', 'NFPE (Audio)-2', '၂၀၂၅-၂၀၂၆', NULL),
(1764, 'မယွန်းချိုသာ', NULL, '-', 'Level-1', '2013-03-06 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'NFPE၊မူလွန်၊မြင်းကင်း၊မကွေး', 'မကွေး', 'NFPE၊ Level-2', '၂၀၂၅-၂၀၂၆', NULL),
(1765, 'မဖူးပွင့်သော်', NULL, '-', 'Level-1', '2011-02-13 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'NFPE၊အမက၊ကင်း၊မကွေး', 'မကွေး', 'NFPE၊ Level-2', '၂၀၂၅-၂၀၂၆', NULL),
(1766, 'မလမင်းအိမ်', NULL, '-', 'Level-1', '2013-10-15 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'NFPE၊မူလွန်၊မြင်းကင်း၊မကွေး', 'မကွေး', 'NFPE၊ Level-2', '၂၀၂၅-၂၀၂၆', NULL),
(1767, 'မအေးသီရိကို', NULL, '-', 'Level-1', '2010-06-06 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'တော်ဝင်၊ကပတ၊မကွေးမြို့', 'မကွေး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1768, 'မလင်းလဲ့ရည်ထွန်း', NULL, '-', 'Level-1', '2009-10-14 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အလက၊အောင်စေတနာ၊မကွေး', 'မကွေး', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(1769, 'မဆုလင်းလက်', NULL, '-', 'Level-1', '2010-03-24 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အမက၊ထောက်ရှာပင်ကျေးရွာ\nမင်းဘူး(စကု)မြို့နယ်', 'မင်းဘူး', 'စတုတ္ထတန်း(ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1770, 'မောင်ရှင်းသန့်ထွန်း', NULL, '-', 'Level-2', '2012-05-02 00:00:00', 'ကျား', 14, 60, 94, 105, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'NFME၊လ၊အောင်စေတနာ', '', 'NFME၊ Level-1', '၂၀၂၅-၂၀၂၆', NULL),
(1771, 'မောင်မိုးထက်မြင့်', NULL, '-', 'Level-2', '2012-06-21 00:00:00', 'ကျား', 14, 60, 94, 105, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'NFME၊လ၊အောင်စေတနာ', '', 'NFME၊ Level-1', '၂၀၂၅-၂၀၂၆', NULL),
(1772, 'မောင်အောင်ပြည့်ညိမ်း', NULL, '-', 'Level-2', '2009-08-20 00:00:00', 'ကျား', 14, 60, 94, 105, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'NFME၊လ၊အောင်စေတနာ', '', 'NFME၊ Level-1', '၂၀၂၅-၂၀၂၆', NULL),
(1773, 'မောင်မင်းခန့်ကျော်', NULL, '-', 'Level-2', '2008-08-21 00:00:00', 'ကျား', 14, 60, 94, 105, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အထက(၄)၊မကွေးမြို့', 'မကွေး', 'G-6 (သစ်)', '၂၀၂၅-၂၀၂၆', NULL),
(1774, 'မချစ်ဖူးဝေ', NULL, '-', 'Level-2', '2010-01-04 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'လ၊အောင်စေတနာ၊NFME၊Level-1', '', 'NFME၊ Level-1', '၂၀၂၅-၂၀၂၆', NULL),
(1775, 'မအိရတနာကျော်', NULL, '-', 'Level-2', '2010-12-26 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'NFME၊လ၊အောင်စေတနာ', '', 'NFME၊ Level-1', '၂၀၂၅-၂၀၂၆', NULL),
(1776, 'မနှင်းထက်ရွှေစင်', NULL, '-', 'Level-2', '2010-12-09 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'NFME၊လ၊အောင်စေတနာ', '', 'NFME၊ Level-1', '၂၀၂၅-၂၀၂၆', NULL),
(1777, 'မဇင်ဇင်ထွန်း', NULL, '-', 'Level-2', '2010-11-16 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အလက၊ လေ့ကျင့်ရေး၊မကွေး', 'မကွေး', 'G-6 (သစ်)', '၂၀၂၅-၂၀၂၆', NULL),
(1778, 'မမေမြတ်သူ', NULL, '-', 'Level-2', '2010-11-12 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အလက၊ လေ့ကျင့်ရေး၊မကွေး', 'မကွေး', 'G-6 (သစ်)', '၂၀၂၅-၂၀၂၆', NULL),
(1779, 'မခင်သက်ထား', NULL, '-', 'Level-2', '2008-11-10 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အလက၊အောင်စေတနာ၊မကွေး', 'မကွေး', 'G-6 (သစ်)', '၂၀၂၅-၂၀၂၆', NULL),
(1780, 'မသက်စုဝေ', NULL, '-', 'Level-2', '2009-09-18 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အလက၊အောင်စေတနာ၊မကွေး', 'မကွေး', 'G-6 (သစ်)', '၂၀၂၅-၂၀၂၆', NULL),
(1781, 'မထားထားဝေ', NULL, '-', 'Level-2', '2008-12-06 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:47', '2026-01-20 01:56:47', 'အလက၊တက်မရွာ၊ဆိပ်ဖြူမြို့', 'ဆိပ်ဖြူ', 'G-6 (သစ်)', '၂၀၂၅-၂၀၂၆', NULL),
(1782, 'မအိဇာဖြူ', NULL, '-', 'Level-2', '2010-06-06 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:48', '2026-01-20 01:56:48', 'အမက(၂)၊မူလွန်မြို့ဟောင်း၊မကွေး', 'မကွေး', 'G-6 (သစ်)', '၂၀၂၅-၂၀၂၆', NULL),
(1783, 'မငြိမ်းချမ်းဝင်း', NULL, '-', 'Level-2', '2009-01-19 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:48', '2026-01-20 01:56:48', 'အထက၊ကျောက်ရစ်၊မြောင်မြို့နယ်', 'မြောင်', 'G-6 (သစ်)', '၂၀၂၅-၂၀၂၆', NULL),
(1784, 'မဖုန်းမေကျော်', NULL, '-', 'Level-2', '2009-01-01 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:48', '2026-01-20 01:56:48', 'အထက(၁)၊မင်းဘူးမြို့', 'မင်းဘူး', 'G-6 (သစ်)', '၂၀၂၅-၂၀၂၆', NULL),
(1785, 'မနှင်းသဇင်ဖြိုး', NULL, '-', 'Level-2', '2008-02-09 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:48', '2026-01-20 01:56:48', 'အထက(ခွဲ)၊ကူရှည်ရွာ၊ဆိပ်ဖြူမြို့', 'ဆိပ်ဖြူ', 'G-6 (သစ်)', '၂၀၂၅-၂၀၂၆', NULL),
(1786, 'မသဲစုဆည်းဆာ', NULL, '-', 'Level-2', '2008-10-17 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:48', '2026-01-20 01:56:48', 'အထက(ခွဲ)၊နန်းတော်ကုန်း၊မင်းဘူး', 'မင်းဘူး', 'G-6 (သစ်)', '၂၀၂၅-၂၀၂၆', NULL),
(1787, 'မပြည့်သဇင်', NULL, '-', 'Level-2', '2010-01-10 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:48', '2026-01-20 01:56:48', 'အထက(ခွဲ)၊ကူရှည်ရွာ၊ဆိပ်ဖြူမြို့', 'ဆိပ်ဖြူ', 'G-6 (သစ်)', '၂၀၂၅-၂၀၂၆', NULL),
(1788, 'မချမ်းငြိမ်းစံ', NULL, '-', 'Level-2', '2009-03-02 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:48', '2026-01-20 01:56:48', 'အထက(၂)၊မင်းဘူးမြို့', 'မင်းဘူး', 'G-6၊ ပဉ္စမတန်း(ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1789, 'မပြည့်ဖူးခိုင်', NULL, '-', 'Level-2', '2009-01-20 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:48', '2026-01-20 01:56:48', 'ထ(ခွဲ)၊ကူရှည်ရွာ၊ဆိပ်ဖြူမြို့နယ်', 'ဆိပ်ဖြူ', 'G-6 (သစ်)', '၂၀၂၅-၂၀၂၆', NULL),
(1790, 'မသဇင်ဝေ', NULL, '-', 'Level-2', '2008-01-14 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:48', '2026-01-20 01:56:48', 'အထက(၃)၊ မကွေးမြို့', 'မကွေး', 'G-6 (သစ်)', '၂၀၂၅-၂၀၂၆', NULL),
(1791, 'မောင်ဟန်သန့်ဇင်', NULL, '-', 'Level-3', '2008-02-29 00:00:00', 'ကျား', 14, 60, 94, 105, '2026-01-20 01:56:48', '2026-01-20 01:56:48', 'အထက(၄)(အေးစေတီ)၊ချောက်မြို့', 'ချောက်', 'ဆဋ္ဌမတန်း(ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1792, 'မောင်အုပ်စိုးအောင်', NULL, '-', 'Level-3', '2008-02-17 00:00:00', 'ကျား', 14, 60, 94, 105, '2026-01-20 01:56:48', '2026-01-20 01:56:48', 'အမှတ်(၁)၊အထက၊အောင်လံ', 'အောင်လံ', 'ဆဋ္ဌမတန်း(ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1793, 'မောင်ဘုန်းပြည့်မောင်', NULL, '-', 'Level-3', '2008-07-09 00:00:00', 'ကျား', 14, 60, 94, 105, '2026-01-20 01:56:48', '2026-01-20 01:56:48', 'အလက၊အောင်စေတနာ၊မကွေး', 'မကွေး', 'G-7 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1794, 'မောင်ပြည့်ဖြိုးမောင်', NULL, '-', 'Level-3', '2007-10-14 00:00:00', 'ကျား', 14, 60, 94, 105, '2026-01-20 01:56:48', '2026-01-20 01:56:48', 'ထ(ခွဲ)၊ထမ္မကောက်ရွာ၊ဆိပ်ဖြူမြို့', 'ဆိပ်ဖြူ', 'သတ္တမတန်း(ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1795, 'မောင်ပိုင်ဟိဏ်းကို', NULL, '-', 'Level-3', '2009-03-08 00:00:00', 'ကျား', 14, 60, 94, 105, '2026-01-20 01:56:48', '2026-01-20 01:56:48', 'အထက(၄) မကွေး', 'မကွေး', 'G-7 (သစ်)', '၂၀၂၅-၂၀၂၆', NULL),
(1796, 'မောင်ခန့်ဇေယျာမင်း', NULL, '-', 'Level-3', '2008-01-07 00:00:00', 'ကျား', 14, 60, 94, 105, '2026-01-20 01:56:48', '2026-01-20 01:56:48', 'ထ(ခွဲ)၊ ဆားစည့်ရပ်၊မကွေး', 'မကွေး', 'ဆဋ္ဌမတန်း(ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1797, 'မောင်နေမင်းခန့်', NULL, '-', 'Level-3', '2007-08-04 00:00:00', 'ကျား', 14, 60, 94, 105, '2026-01-20 01:56:48', '2026-01-20 01:56:48', 'ထ(ခွဲ)၊သုံးဆယ်ခြောက်ရွာ၊\nရေနံချောင်းမြို့နယ်', 'ရေနံချောင်း', 'သတ္တမတန်း(ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1798, 'မောင်အာကာမိုး', NULL, '-', 'Level-3', '2009-01-08 00:00:00', 'ကျား', 14, 60, 94, 105, '2026-01-20 01:56:48', '2026-01-20 01:56:48', 'မူလွန်၊ပ-လက္ခုပ္ပင်၊နတ်မောက်မြို့', 'နတ်မောက်', 'ဆဋ္ဌမတန်း (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1799, 'မောင်ကောင်းဝေဟိန်း', NULL, '-', 'Level-3', '2008-05-31 00:00:00', 'ကျား', 14, 60, 94, 105, '2026-01-20 01:56:48', '2026-01-20 01:56:48', 'အမှတ်(၂)၊အထက၊ပြည်ကြီးတံခွန်မြို့', 'ပြည်ကြီးတံခွန်', 'G - 7', '၂၀၂၅-၂၀၂၆', NULL),
(1800, 'မောင်ခိုင်ဘုန်းသန့်', NULL, '-', 'Level-3', '2007-08-23 00:00:00', 'ကျား', 14, 60, 94, 105, '2026-01-20 01:56:48', '2026-01-20 01:56:48', 'အထက(၂)၊ မင်းဘူး', 'မင်းဘူး', 'ဆဋ္ဌမတန်း(ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1801, 'မခိုင်ပြည့်ပြည့်', NULL, '-', 'Level-3', '2008-04-28 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:48', '2026-01-20 01:56:48', 'အထက(၃)၊ မကွေး', 'မကွေး', 'ဆဋ္ဌမတန်း(ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1802, 'မနှောင်းရတီဝင်းဝေထွေး', NULL, '-', 'Level-3', '2008-11-15 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:48', '2026-01-20 01:56:48', 'အလက(ခွဲ)၊ကုလားပါးရွာ၊မင်းဘူး', 'မင်းဘူး', 'G - 7', '၂၀၂၅-၂၀၂၆', NULL),
(1803, 'မဝင်းပြည့်ပြည့်ဖြိုး', NULL, '-', 'Level-3', '2007-10-25 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:48', '2026-01-20 01:56:48', 'အထက(၄)၊မကွေး', 'မကွေး', 'သတ္တမတန်း(ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1804, 'မသင်းယမုံစိုး', NULL, '-', 'Level-3', '2008-03-15 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:48', '2026-01-20 01:56:48', 'အထက၊အနောက်ကမ်းဖြူရွာ၊\nဆိပ်ဖြူမြို့နယ်', 'ဆိပ်ဖြူ', 'G - 7 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1805, 'မလင်းလက်ခင်', NULL, '-', 'Level-3', '2009-07-18 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:48', '2026-01-20 01:56:48', 'စက်၊စိုက်၊မွေး၊ အထက၊မင်းဘူး', 'မင်းဘူး', 'G - 7 (သစ်)', '၂၀၂၅-၂၀၂၆', NULL),
(1806, 'မနှင်းဝတ်ရည်', NULL, '-', 'Level-3', '2008-12-26 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:48', '2026-01-20 01:56:48', 'လ(ခွဲ)၊ရန်အောင်၊မကွေး', 'မကွေး', 'G - 7 (သစ်)', '၂၀၂၅-၂၀၂၆', NULL),
(1807, 'မခိုင်နှင်းရည်', NULL, '-', 'Level-3', '2008-06-03 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'ထ(ခွဲ)၊ကျွန်းတောရွာ၊ဆောမြို့', 'ဆော', 'G - 6 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1808, 'မနွေးသီရိဇော်', NULL, '-', 'Level-3', '2008-05-26 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'ထ(ခွဲ)၊ကူရှည်ရွာ၊ဆိပ်ဖြူမြို့နယ်', 'ဆိပ်ဖြူ', 'ဆဋ္ဌမတန်း (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1809, 'မသီတာစမ်း', NULL, '-', 'Level-3', '2007-09-02 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'မူလွန်၊မြင်းကင်း၊မကွေး', 'မကွေး', 'သတ္တမတန်း(ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1810, 'မဝင့််သဉ္ဇာ', NULL, '-', 'Level-3', '2008-08-23 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'အထက(၂)၊ မင်းဘူးမြို့', 'မင်းဘူး', 'ဆဋ္ဌမတန်း (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1811, 'မစောဝသုန်', NULL, '-', 'Level-3', '2008-05-05 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'အထက(၂)၊ မင်းဘူးမြို့', 'မင်းဘူး', 'ဆဋ္ဌမတန်း (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1812, 'မခိုင်ပိုပိုဇော်', NULL, '-', 'Level-3', '2008-08-28 00:00:00', 'မ', 14, 60, 94, 105, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'အထက၊အနောက်ကမ်းဖြူရွာ၊\nဆိပ်ဖြူမြို့နယ်', 'ဆိပ်ဖြူ', 'သတ္တမတန်း(ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1813, 'မောင်ခန့်ဆက်အောင်', NULL, '-', 'Level-3', '2008-11-11 00:00:00', 'ကျား', 14, 60, 94, 105, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'အထက (၃)၊ သရက်မြို့', 'သရက်', 'G 7 အောင်', '၂၀၂၅-၂၀၂၆', NULL),
(1814, 'မောင်သုတစံ', NULL, '-', 'Level-1', '2011-06-17 00:00:00', 'ကိုရင်', 14, 60, 95, 106, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'အထက၂ ရွှေသိမ်တော်စခန်း', 'ပခုက္ကူ', 'NFPE', '၂၀၂၅-၂၀၂၆', NULL),
(1815, 'မောင်ကြယ်စင်ဦး', NULL, '-', 'Level-1', '2009-03-23 00:00:00', 'ကိုရင်', 14, 60, 95, 106, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'အမက (၁)', 'ပခုက္ကူ', 'G-5 ( ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1816, 'မောင်ဝေယံဖြိုး', NULL, '-', 'Level-1', '2010-05-22 00:00:00', 'ကိုရင်', 14, 60, 95, 106, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'လ (ခွဲ) သံပရာပင်ကုန်း', 'ပခုက္ကူ', 'G-5 ( ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1817, 'မောင်ဟိန်းခန့်ဇော်', NULL, '-', 'Level-1', '2010-01-08 00:00:00', 'ကိုရင်', 14, 60, 95, 106, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'အမက (၁၄၅)', 'ပခုက္ကူ', 'G-5 ( ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1818, '‌မောင်ဝဏ္ဏကိုကို', NULL, '-', 'Level-1', '2009-09-02 00:00:00', 'ကိုရင်', 14, 60, 95, 106, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'အထက (၁)', 'ရေစကြို', 'G-5 ( ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1819, 'မောင်နိုင်လင်း‌အောင်', NULL, '-', 'Level-1', '2009-10-16 00:00:00', 'ကိုရင်', 14, 60, 95, 106, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'အထက', 'ပေါက်', 'G-5 ( ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1820, 'မောင်ဘုန်းပြည့်လျှံ', NULL, '-', 'Level-1', '2010-05-27 00:00:00', 'ကိုရင်', 14, 60, 95, 106, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'အလက၊စလေ', 'ချောက်', 'G-5 ( ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1821, 'မောင်ရဲရင့်သော်', NULL, '-', 'Level-1', '2010-05-13 00:00:00', 'ကိုရင်', 14, 60, 95, 106, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'အမက၊စိုတွင်း', 'ပခုက္ကူ', 'G-5 ( ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1822, 'မောင်မှူးဆက်ပိုင်', NULL, '-', 'Level-1', '2010-05-13 00:00:00', 'ကိုရင်', 14, 60, 95, 106, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'အထက၊ပခန်းကြီး', 'ရေစကြို', 'G-5 ( ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1823, 'မောင်မိုးယံထက်', NULL, '-', 'Level-1', '2011-05-05 00:00:00', 'ကိုရင်', 14, 60, 95, 106, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'မူလွန်  (ကွမ်းသီးကန်)', 'ရေစကြို', 'G-5 ( ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1824, 'မောင်ငြိမ်းထက်ပိုင်', NULL, '-', 'Level-1', '2010-11-09 00:00:00', 'ကိုရင်', 14, 60, 95, 106, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'မူလွန်  (ကွမ်းသီးကန်)', 'ရေစကြို', 'G-5 ( ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1825, 'မောင်ဖြိုးမြင့်မိုရ်', NULL, '-', 'Level-1', '2009-05-30 00:00:00', 'ကိုရင်', 14, 60, 95, 106, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'အထက ( ၂ )', 'ပခုက္ကူ', 'G-5 ( ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1826, 'မဖူးပွင့်ဝေ', NULL, '-', 'Level-1', '2010-10-04 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'အထက၂ ရွှေသိမ်တော်စခန်း', 'ပခုက္ကူ', 'NFPE  Level 1', '၂၀၂၅-၂၀၂၆', NULL),
(1827, 'မနှင်းမြတ်ဖြူ', NULL, '-', 'Level-1', '2009-07-11 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'မူလွန်  (ကွမ်းသီးကန်)', 'ရေစကြို', 'G-5 ( ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1828, 'မဇင်မြတ်နိုးဝေ', NULL, '-', 'Level-1', '2010-02-02 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'အထက (သဲတော)', 'ရေစကြို', 'G-5 ( ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1829, 'မဝင်းထိုက်ဦး', NULL, '-', 'Level-1', '2008-05-23 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'မူလွန်  (ကွမ်းသီးကန်)', 'ရေစကြို', 'G-5 ( ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1830, 'မသူသူနွယ်', NULL, '-', 'Level-1', '2009-03-13 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'မူလွန်  (ကွမ်းသီးကန်)', 'ရေစကြို', 'G-5 ( ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1831, 'မဆုသက်ချို', NULL, '-', 'Level-1', '2011-03-29 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'မူလွန်  (ကွမ်းသီးကန်)', 'ရေစကြို', 'G-5 ( ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1832, 'မမိုးပြည့်ပြည့်အောင်', NULL, '-', 'Level-1', '2011-04-27 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'ဗဟင်း (ဘက)', 'မြိုင်', 'G-5 ( ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1833, 'မစိန်အေး', NULL, '-', 'Level-1', '2010-03-12 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:56:49', '2026-01-20 01:56:49', 'ကံတက်ကုန်း၊မစိုးရိမ်', 'မန္တလေး', 'G-5  (သစ်)', '၂၀၂၅-၂၀၂၆', NULL),
(1834, 'မမေမြတ်မော်', NULL, '-', 'Level-1', '2009-06-04 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'မူလွန်  (ကွမ်းသီးကန်)', 'ရေစကြို', 'G-5 ( ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1835, 'မအိအိဌေး', NULL, '-', 'Level-1', '2009-02-21 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'မူလွန်  (ဆားကျင်း)', 'ပခုက္ကူ', 'G-5  (သစ်)', '၂၀၂၅-၂၀၂၆', NULL),
(1836, 'မောင်ထွန်းထွန်းလွင်', NULL, '-', 'Level-1', '2010-02-20 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'အမက၊ကန်တိမ်', 'မြိုင်', 'Grade-5', '၂၀၂၅-၂၀၂၆', NULL),
(1837, 'မောင်ဘုန်းမြင့်မြတ်', NULL, '-', 'Level-1', '2010-02-14 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'အလက၊ငမို့ကြီး', 'ပေါက်', 'Grade-5', '၂၀၂၅-၂၀၂၆', NULL),
(1838, 'မောင်ရှိုင်းခန့်ကျော်', NULL, '-', 'Level-1', '2010-06-01 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'အထက(၁)', 'ရေစကြို', 'Grade-5', '၂၀၂၅-၂၀၂၆', NULL),
(1839, 'မောင်မြတ်သူကို', NULL, '-', 'Level-1', '2010-05-09 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'မူလွန်၊ ကုက္ကိုတန်း', 'ပခုက္ကူ', 'Grade-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1840, 'မောင်ဟန်ထယ်လင်း', NULL, '-', 'Level-1', '2009-08-28 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'အမက(၉)', 'ပခုက္ကူ', 'Grade-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1841, 'မောင်ဝေလင်းခန့်', NULL, '-', 'Level-1', '2009-11-25 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'အမက(၁၁)', 'ပခုက္ကူ', 'Grade-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1842, 'မောင်ကောင်းမြတ်ဟိန်း', NULL, '-', 'Level-1', '2009-11-08 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'အမက(၁၈၅)', 'ပခုက္ကူ', 'Grade-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1843, 'မောင်ဝေလင်းဦး', NULL, '-', 'Level-1', '2010-02-17 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'အမက(၁၇)', 'ပခုက္ကူ', 'Grade-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1844, 'မောင်သော်တာဝင်းခန့်အောင်', NULL, '-', 'Level-1', '2010-05-25 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'လ (တွဲ) ဆုံကုန်း', 'ပခုက္ကူ', 'Grade-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1845, 'မောင်သက်ပိုင်စိုး', NULL, '-', 'Level-1', '2009-11-06 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'လ (ခွဲ) (နချေက်ကန်)', 'ပခုက္ကူ', 'Grade-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1846, 'မောင်ဖုန်းမြတ်ဇော်', NULL, '-', 'Level-1', '2009-03-01 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'အမက(၁၆၈)အင်းဘက်', 'ပခုက္ကူ', 'Grade-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1847, 'မောင်ဘုန်းစစ်မင်း', NULL, '-', 'Level-1', '2009-04-23 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'အလက(၃)', 'ပခုက္ကူ', 'Grade-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1848, 'မောင်စောဝေလင်း', NULL, '-', 'Level-1', '2009-12-29 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'အထက၊ပေါက်', 'ပေါက်', 'Grade-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1849, 'မောင်စည်သူကုဋေဝင်း', NULL, '-', 'Level-1', '2009-09-22 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'အမက(၁၁)', 'ပခုက္ကူ', 'Grade-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1850, 'မောင်‌အောင်မျိုးသန့်', NULL, '-', 'Level-1', '2008-06-01 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'အလက (ကြီးကန်)', 'ရေစကြို', 'G-5 ( ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1851, 'မအေးငြိမ်းသူ', NULL, '-', 'Level-1', '2010-05-26 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'အမက(၉၈)', 'ပခုက္ကူ', 'Grade-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1852, 'မသဲအိချို', NULL, '-', 'Level-1', '2009-06-06 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'အမှတ်(၁၄)', 'ပခုက္ကူ', 'Grade-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1853, 'မခင်သူဇာခိုင်', NULL, '-', 'Level-1', '2009-11-27 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'အမက(၁၀)', 'ပခုက္ကူ', 'Grade-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1854, 'မဇင်ဇင်ဝေ', NULL, '-', 'Level-1', '2009-12-14 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'အမက(၁၈၅)', 'ပခုက္ကူ', 'Grade-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1855, 'မနန်းကျော့စံ', NULL, '-', 'Level-1', '2009-02-09 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'ကျောက်ဆောက်', 'မြိုင်', 'Grade-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1856, 'မမျိုးသီတာထွန်း', NULL, '-', 'Level-1', '2010-01-14 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'အမက(၁၁)', 'ပခုက္ကူ', 'Grade-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1857, 'မအိမ့်မှူးခင်', NULL, '-', 'Level-1', '2009-08-09 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'မူလွန် ပေါက်တောကြီး', 'ရေစကြို', 'G-5(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1858, 'မအိရွှေစင်', NULL, '-', 'Level-1', '2009-12-13 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'အမက(မီးသွေးကန်)', 'ပခုက္ကူ', 'Grade-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1859, 'မဇူးဇူးလတ်', NULL, '-', 'Level-1', '2010-02-09 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'အမက(၁၅၀)', 'ပခုက္ကူ', 'Grade-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1860, 'မဇာဇာဦး', NULL, '-', 'Level-1', '2010-04-13 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'အမက(၆)', 'ပခုက္ကူ', 'Grade-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1861, 'မသုရတီစံ', NULL, '-', 'Level-1', '2009-04-24 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'ဆူးဝင်းကျောင်းမြိုင်', 'မြိုင်', 'Grade-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1862, 'မရွှန်းပြည့်ထက်', NULL, '-', 'Level-1', '2010-05-19 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'ထ (ခွဲ) ရွာတန်းရှည်', 'မြိုင်', 'Grade-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1863, 'မကြယ်ဇင်ဟန်', NULL, '-', 'Level-1', '2010-05-26 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'အလက (၃)', 'ပခုက္ကူ', 'Grade-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1864, 'မယုမေအောင်', NULL, '-', 'Level-1', '2009-10-14 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'အမက (၁၈၅)', 'ပခုက္ကူ', 'Grade-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1865, 'မမေလပြည့်ဖြိုး', NULL, '-', 'Level-1', '2010-11-10 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'ကံတက်ကုန်း မစိုးရိမ်(ဘ.က)', 'မန္တလေး', 'Grade-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1866, 'မနှင်းအိစံ', NULL, '-', 'Level-1', '2009-07-11 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'မူလွန် ရေမျက်', 'ပခုက္ကူ', 'Grade-5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1867, 'မအေးစံပယ်ဖြိုး', NULL, '-', 'Level-1', '2010-07-03 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'မကွေး', 'ထီးလင်း', 'G-5(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1868, '​မောင်ဇော်ထက်ကို', NULL, '-', 'Level-1', '2010-05-05 00:00:00', 'ကိုရင်', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'ထ(ခွဲ)မြောက်လူးကန်', 'ပခုက္ကူ', 'G-5(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1869, 'မောင်မြင့်မြတ်အောင်', NULL, '-', 'Level-2', '2009-06-17 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:56:50', '2026-01-20 01:56:50', 'အထက(၂)', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1870, 'မောင်ဘိုဟိန်းနိုင်', NULL, '-', 'Level-2', '2009-06-18 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:05', '2026-01-20 01:57:05', 'လ (ခွဲ) ချောင်းနား', 'ပေါက်', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1871, 'မောင်ကျော်ဆုဟိန်း', NULL, '-', 'Level-2', '2009-01-01 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:05', '2026-01-20 01:57:05', 'ထ (ခွဲ) စက်မှုဇုန်', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1872, 'မောင်ရီဝေဦး', NULL, '-', 'Level-2', '2009-01-07 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:05', '2026-01-20 01:57:05', 'အလက၊ကျွန်းညို', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1873, 'မောင်သာလွင်ဦး', NULL, '-', 'Level-2', '2008-11-03 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:05', '2026-01-20 01:57:05', 'အထက(၄)', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1874, 'မောင်သီဟထွန်း', NULL, '-', 'Level-2', '2008-11-28 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:05', '2026-01-20 01:57:05', 'အထက(၂)', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1875, 'မောင်ထူးမြတ်လင်း', NULL, '-', 'Level-2', '2009-05-25 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:05', '2026-01-20 01:57:05', 'အထက(၅)', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1876, 'မောင်ဖြိုးဝေယံဇင်', NULL, '-', 'Level-2', '2009-04-16 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:05', '2026-01-20 01:57:05', 'အလက(၃)', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1877, 'မောင်ဟိန်းရာဇာ', NULL, '-', 'Level-2', '2008-11-14 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:05', '2026-01-20 01:57:05', 'အမက၊ဂွေးပင်', 'မြိုင်', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1878, 'မောင်စွမ်းရဲထက်', NULL, '-', 'Level-2', '2009-01-27 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:05', '2026-01-20 01:57:05', 'အထက(၃)', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1879, 'မောင်ဇော်မျိုးထက်', NULL, '-', 'Level-2', '2008-04-08 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:05', '2026-01-20 01:57:05', 'အလက(၃)', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1880, 'မောင်အောင်မိုးဆက်', NULL, '-', 'Level-2', '2009-06-07 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:05', '2026-01-20 01:57:05', 'ထ(ခွဲ)(ရှ)ချောက်ကန်', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1881, 'မောင်အေးချမ်းမောင်', NULL, '-', 'Level-2', '2008-03-02 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:05', '2026-01-20 01:57:05', 'အထက(၂)', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1882, 'မောင်ရှိင်းမြတ်အောင်', NULL, '-', 'Level-2', '2008-06-22 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:05', '2026-01-20 01:57:05', 'အလက(ငဖောင်ကန်)', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1883, 'မောင်လင်းလက်ဦး', NULL, '-', 'Level-2', '2009-05-07 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:05', '2026-01-20 01:57:05', 'အလက(၃)', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1884, 'မောင်အောင်လင်းကို', NULL, '-', 'Level-2', '2007-12-24 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:05', '2026-01-20 01:57:05', 'အထက(၂)', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1885, 'မောင်အောင်လင်းဗိုလ်', NULL, '-', 'Level-2', '2007-12-24 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:05', '2026-01-20 01:57:05', 'အထက(၂)', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1886, 'မောင်ဟိန်းဇင်', NULL, '-', 'Level-2', '2009-05-09 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:05', '2026-01-20 01:57:05', 'အထက (၁)', 'ရေစကြို', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1887, 'မောင်သူရကျော်', NULL, '-', 'Level-2', '2008-11-30 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:05', '2026-01-20 01:57:05', 'အထက(၂)', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1888, 'မောင်ဟိန်းဝေဖြိုး', NULL, '-', 'Level-2', '2008-10-10 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:05', '2026-01-20 01:57:05', 'ထ (ခွဲ) ကန်တော်', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1889, 'မစိမ်းနွယ်ထွေး', NULL, '-', 'Level-2', '2009-02-03 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:05', '2026-01-20 01:57:05', 'အထက(၂)', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1890, 'မဖြူဇာခိုင်', NULL, '-', 'Level-2', '2008-12-18 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:05', '2026-01-20 01:57:05', 'အလက ကျွန်းညိုကြီး', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1891, 'မကေကေခိုင်', NULL, '-', 'Level-2', '2009-05-25 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:05', '2026-01-20 01:57:05', 'မူလွန်၊ချောင်းနာ', 'ပေါက်', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1892, 'မဖူးမြတ်ချယ်ရီ', NULL, '-', 'Level-2', '2009-06-16 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:05', '2026-01-20 01:57:05', 'အထက(၁)', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1893, 'မပိုးရတနာထွန်း', NULL, '-', 'Level-2', '2008-12-13 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:05', '2026-01-20 01:57:05', 'ထ (ခွဲ) စက်မှုဇုန်', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1894, 'မလဲ့လဲ့ဝင်း', NULL, '-', 'Level-2', '2008-10-08 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အထက(၂)', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1895, 'မအိအိမွန်', NULL, '-', 'Level-2', '2009-05-02 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အထက(၃)', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1896, 'မဆုပြည့်ငြိမ်း', NULL, '-', 'Level-2', '2009-07-05 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အထက(ခွဲ)ကံလှ', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1897, 'မဆုမြတ်နိုးခင်', NULL, '-', 'Level-2', '2009-05-26 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'ထ(ခွဲ) (ရှချောက်ကန်)', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1898, 'မမိုးပြည့်ပြည့်အောင်', NULL, '-', 'Level-2', '2007-10-23 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အထက၊တွင်းမ', 'မြိုင်', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1899, 'မဇွန်ဖူးဝေ', NULL, '-', 'Level-2', '2008-05-27 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အလက ငဖောင်ကန်', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1900, 'မသီရိဝင်းထက်', NULL, '-', 'Level-2', '2009-01-30 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အထက(၁)', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1901, 'မအိဇင်ဖြိုး', NULL, '-', 'Level-2', '2009-06-07 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'မူလွန်၊ချောင်းနား', 'ပေါက်', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1902, 'မခင်ဆုသွယ်', NULL, '-', 'Level-2', '2009-01-01 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'ထ (ခွဲ) စက်မှုဇုန်', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1903, 'မအိသဒ္ဒါ‌‌ဇော်', NULL, '-', 'Level-2', '2008-12-24 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'ထ (ခွဲ) စက်မှုဇုန်', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1904, 'မမေပုလဲနွယ်', NULL, '-', 'Level-2', '2008-10-16 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အလက သရက်ကန်', 'မြိုင်', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1905, 'မစံပယ်သင်း', NULL, '-', 'Level-2', '2009-03-17 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'ထ (ခွဲ) မြောက်လူးကန်', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1906, 'မအေးမြတ်မွန်', NULL, '-', 'Level-2', '2008-09-14 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'ကိုင်းတောမ၊အထက', 'မြိုင်', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1907, 'မယွန်းချိုဝမ်', NULL, '-', 'Level-2', '2007-11-16 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'မြစ်ခြေ၊အထက', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1908, 'မနန်းစုရတီဦး', NULL, '-', 'Level-2', '2009-02-24 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'ထ (ခွဲ)၊ကိုင်း(၁)', 'ရေစကြို', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1909, 'မမြင့်မြတ်ဇော်', NULL, '-', 'Level-2', '2009-06-18 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အမှတ်(၁၉)ဘက', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1910, 'မသက်မှူးခင်', NULL, '-', 'Level-2', '2009-06-02 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အလက ကုန်းရွာ', 'ဂန့်ဂေါ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1911, 'မသင်းသင်းယုလှိုင်', NULL, '-', 'Level-2', '2008-12-19 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အလက (ခွဲ) ဥက္ကံ', 'ရေစကြို', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1912, 'မနှင်းလဲ့ဝေ', NULL, '-', 'Level-2', '2008-05-24 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အလက ငဖောင်ကန်', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1913, 'မကေဇင်ထွန်း', NULL, '-', 'Level-2', '2009-06-15 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အလက (နချောက်ကန်)', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1914, 'မဇူးသုန္နဒီဦး', NULL, '-', 'Level-2', '2008-11-04 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အထက - ၁', 'ပခုက္ကူ', 'Grade-6 (သင်)', '၂၀၂၅-၂၀၂၆', NULL),
(1915, 'မမေသန္တာအောင်', NULL, '-', 'Level-2', '2011-01-15 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'မူလွန်(ကင်းပန်း', 'ထီးလင်း', 'G-6(သ)', '၂၀၂၅-၂၀၂၆', NULL),
(1916, 'မောင်နေထက်အောင်', NULL, '-', 'Level-3', '2007-09-08 00:00:00', 'ကိုရင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'ရွှေသိမ်တော်စခန်း', 'ပခုက္ကူ', 'NFME Year-2', '၂၀၂၅-၂၀၂၆', NULL),
(1917, 'မောင်ကျော်မင်းထွန်း', NULL, '-', 'Level-3', '2007-09-17 00:00:00', 'ကိုရင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'ရွှေသိမ်တော်စခန်း', 'ပခုက္ကူ', 'NFME Year-2', '၂၀၂၅-၂၀၂၆', NULL),
(1918, 'မောင်အောင်ခန့်ကျော်', NULL, '-', 'Level-3', '2008-01-23 00:00:00', 'ကိုရင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'ရွှေသိမ်တော်စခန်း', 'ပခုက္ကူ', 'NFME Year-2', '၂၀၂၅-၂၀၂၆', NULL),
(1919, 'မောင်ကောင်းခန့်ကျော်', NULL, '-', 'Level-3', '2008-03-17 00:00:00', 'ကိုရင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'ရွှေသိမ်တော်စခန်း', 'ပခုက္ကူ', 'NFME Year-2', '၂၀၂၅-၂၀၂၆', NULL),
(1920, 'မောင်ဇော်ဇော်ဖြိုး', NULL, '-', 'Level-3', '2008-05-13 00:00:00', 'ကိုရင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'ရွှေသိမ်တော်စခန်း', 'ပခုက္ကူ', 'NFME Year-2', '၂၀၂၅-၂၀၂၆', NULL),
(1921, 'မောင်ဝေဖြိုးဟိန်း', NULL, '-', 'Level-3', '2010-01-20 00:00:00', 'ကိုရင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'ရွှေသိမ်တော်စခန်း', 'ပခုက္ကူ', 'NFME Year-2', '၂၀၂၅-၂၀၂၆', NULL),
(1922, 'မောင်အောင်မြင့်မြတ်', NULL, '-', 'Level-3', '2009-05-31 00:00:00', 'ကိုရင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'ရွှေသိမ်တော်စခန်း', 'ပခုက္ကူ', 'NFME Year-2', '၂၀၂၅-၂၀၂၆', NULL),
(1923, 'မောင်ဆွေမြင့်အောင်', NULL, '-', 'Level-3', '2009-08-25 00:00:00', 'ကိုရင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'ရွှေသိမ်တော်စခန်း', 'ပခုက္ကူ', 'NFME Year-2', '၂၀၂၅-၂၀၂၆', NULL),
(1924, 'မောင်ကောင်းမြတ်သူ', NULL, '-', 'Level-3', '2007-09-19 00:00:00', 'ကိုရင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အထက (၁)', 'ပခုက္ကူ', 'G-8', '၂၀၂၅-၂၀၂၆', NULL),
(1925, '​မောင်ရဲမာန်', NULL, '-', 'Level-3', '2007-12-07 00:00:00', 'ကိုရင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'ထ(ခွဲ)န-ချောက်ကန်', 'ပခုက္ကူ', 'သတ္တမတန်း(ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1926, 'မအေးနှင်းဖြူ', NULL, '-', 'Level-3', '2008-07-20 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'ရွှေသိမ်တော်စခန်း', 'ပခုက္ကူ', 'NFME Year-2', '၂၀၂၅-၂၀၂၆', NULL),
(1927, 'မခိုင်ယဉ်မွန်', NULL, '-', 'Level-3', '2008-10-24 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'ရွှေသိမ်တော်စခန်း', 'ပခုက္ကူ', 'NFME Year-2', '၂၀၂၅-၂၀၂၆', NULL),
(1928, 'မခွါညိုဝင်း', NULL, '-', 'Level-3', '2008-12-15 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'ရွှေသိမ်တော်စခန်း', 'ပခုက္ကူ', 'NFME Year-2', '၂၀၂၅-၂၀၂၆', NULL),
(1929, 'မအေးစန္ဒာအောင်', NULL, '-', 'Level-3', '2009-01-04 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'ရွှေသိမ်တော်စခန်း', 'ပခုက္ကူ', 'NFME Year-2', '၂၀၂၅-၂၀၂၆', NULL),
(1930, 'မသွယ်သွယ်ဖြိုး', NULL, '-', 'Level-3', '2009-05-15 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'ရွှေသိမ်တော်စခန်း', 'ပခုက္ကူ', 'NFME Year-2', '၂၀၂၅-၂၀၂၆', NULL),
(1931, 'မဟေမာန်ထွန်း', NULL, '-', 'Level-3', '2009-12-04 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'လ (ခွဲ)၊ ဆန်းကြွယ်', 'ဖားကန့်', 'G-7 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1932, 'မအိအိဌေး', NULL, '-', 'Level-3', '2009-07-26 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'ကံတက်ကုန်း၊မစိုးရိမ်', 'မန္တလေး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1933, 'မအေးသန္တာမြင့်', NULL, '-', 'Level-3', '2008-10-26 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အထက၊ကျပ်ပြည့်', 'ပခုက္ကူ', 'G-7 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1934, 'မဖူးပွင့်ခိုင်', NULL, '-', 'Level-3', '2008-04-24 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အလက ဥက္ကံ', 'ရေစကြို', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1935, 'မသက်ထားသဇင်', NULL, '-', 'Level-3', '2008-10-24 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အထက ( ၂ )', 'ရေစကြို', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1936, 'မသင်းသင်းစိုး', NULL, '-', 'Level-3', '2007-12-23 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အထက ‌ကျောက်ဆောက်', 'မြိုင်', 'G-7 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1937, 'မစိမ်းလဲ့လဲ့ကြည်', NULL, '-', 'Level-3', '2008-12-27 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အထက၊ညောင်ဦး', 'ညောင်ဦး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1938, 'မအိရွှန်းလဲ့ဖြိုး', NULL, '-', 'Level-3', '2009-09-30 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အမှတ် ( ၁၁ ) ဘက', 'ပခုက္ကူ', 'G-7 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1939, 'မခင်သူ', NULL, '-', 'Level-3', '2008-02-14 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အထက-မယ်ဇလီကန်', 'သာစည်', 'G-7 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1940, 'မသင်းထိုက်ဦး', NULL, '-', 'Level-3', '2007-08-29 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အထက၊သဲတော', '‌ရေစကြို', 'G-7 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL);
INSERT INTO `students` (`id`, `student_name`, `photo`, `nrc`, `level`, `dob`, `gender`, `regions_state_id`, `distinct_id`, `township_id`, `school_info_id`, `created_at`, `updated_at`, `last_attended_school_name`, `last_attended_school_township`, `last_attended_school_grade`, `last_attended_school_year`, `remark`) VALUES
(1941, 'မတင်မိုးထွေး', NULL, '-', 'Level-3', '2009-10-17 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'ကံတက်ကုန်း၊မစိုးရိမ်', 'မန္တလေး', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1942, 'မမဉ္ဇူချစ်', NULL, '-', 'Level-3', '2008-10-23 00:00:00', 'သီလရှင်', 14, 60, 95, 106, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အမှတ် ( ၁၀ ) ဘက', 'မြစ်ခြေ', 'G-7', '၂၀၂၅-၂၀၂၆', NULL),
(1943, 'မောင်ခေတ်သစ်', NULL, '-', 'Level-3', '2008-03-30 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အလက၊ငဖောင်ကန်', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1944, 'မောင်ဂျွန်နိုင်စိုး', NULL, '-', 'Level-3', '2008-01-15 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အထက(ခွဲ‌)ကန်တော်ရွာ', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1945, 'မောင်ရဲမြတ်သူ', NULL, '-', 'Level-3', '2007-10-27 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အထက(၃‌)၊ပခုက္ကူ', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1946, 'မောင်ဆန်းလင်းကို', NULL, '-', 'Level-3', '2007-09-18 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အထက(၂)၊ပခုက္ကူ', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1947, 'မောင်ထွဋ်မြတ်မိုးထွန်း', NULL, '-', 'Level-3', '2008-09-20 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အလက(ခွဲ)၊ ချောက်ကန်', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1948, 'မောင်စွမ်းဝေလျှံမောင်', NULL, '-', 'Level-3', '2008-04-16 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အလက၊ငဖောင်ကန်', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1949, 'မောင်နိုင်လင်းခန့်', NULL, '-', 'Level-3', '2008-06-29 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အလက(လေ့ကျင့်ရေး)', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1950, 'မောင်ထွန်းထွန်းအောင်', NULL, '-', 'Level-3', '2008-03-24 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အထက(၁)၊ပခုက္ကူ', 'ပခုက္ကူ', 'G-8(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1951, 'မောင်ဇော်ပိုင်ထွန်း', NULL, '-', 'Level-3', '2008-06-17 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အထက(ခွဲ‌) (ရှ) ချောက်ကန်', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1952, 'မောင်ဝဏ္ဏအောင်', NULL, '-', 'Level-3', '2007-09-10 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အထက(ခွဲ‌) (ရှ) ချောက်ကန်', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1953, '‌မောင်ပိုင်ဖြိုးသူ', NULL, '-', 'Level-3', '2008-03-06 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အထက(၂)', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1954, 'မောင်ထက်နိုင်အောင်', NULL, '-', 'Level-3', '2007-08-27 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အထက(၃‌)', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1955, 'မောင်ဝဏ္ဏ', NULL, '-', 'Level-3', '2008-06-06 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:06', '2026-01-20 01:57:06', 'အထက(ခွဲ‌)ကန်တော်ရွာ', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1956, 'မောင်မင်းခန့်ကို', NULL, '-', 'Level-3', '2007-06-11 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'ထ(ခွဲ) ကံလှ', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1957, 'မောင်ဝေလျှံထွန်း', NULL, '-', 'Level-3', '2007-05-30 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'အထက၊မြစ်ခြေ', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1958, 'မောင်ဝေဇင်ကျော်', NULL, '-', 'Level-3', '2007-11-07 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'လ(ခွဲ )၃ချောက်ကန်', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1959, 'မောင်ခန့်ကိုကိုထွန်း', NULL, '-', 'Level-3', '2008-07-07 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'ထ - ၂', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1960, 'မောင်လမင်းထွဋ်', NULL, '-', 'Level-3', '2008-05-22 00:00:00', 'ကျား', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'ထ - ၂', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1961, 'မချိုသဲစု', NULL, '-', 'Level-3', '2008-01-19 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'အမှတ်(၄)ဘကမြို့ခင်းသာ', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1962, 'မနန်းသီရိလွင်', NULL, '-', 'Level-3', '2008-05-12 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'အလက(၁)', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1963, 'မအိဖြိုးသူ', NULL, '-', 'Level-3', '2008-01-27 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'အလက(ခွဲ) (နချောက်ကန်)', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1964, 'မဇွန်သူအောင်', NULL, '-', 'Level-3', '2008-02-12 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'အထက(၁)', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1965, 'မရွှန်းလဲ့ခိုင်', NULL, '-', 'Level-3', '2008-05-09 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'အထက(၁)', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1966, 'မကျော့နန္ဒာလင်း', NULL, '-', 'Level-3', '2008-07-01 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'အထက(၃‌)', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1967, 'မနွေးရတနာထွန်း', NULL, '-', 'Level-3', '2007-12-07 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'လ(ခွဲ) (နချောက်ကန်)', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1968, 'မမြသူခိုင်', NULL, '-', 'Level-3', '2008-01-03 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'လ (ခွဲ) (ရှဘုန်းကန်)', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1969, 'မမေမီထွန်း', NULL, '-', 'Level-3', '2007-08-29 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'ထ (ခွဲ ) (ရှချောက်ကန်)', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1970, 'မရီမွန်ငြိမ်း', NULL, '-', 'Level-3', '2008-03-10 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'အထက(တွင်းမ)', 'မြိုင်', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1971, 'မကြည်မွန်ငြိမ်း', NULL, '-', 'Level-3', '2008-03-10 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'အထက(တွင်းမ)', 'မြိုင်', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1972, 'မအိမ့်ရွှေရည်', NULL, '-', 'Level-3', '2008-01-20 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'အထက(၂)', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1973, 'မရှင်မိုးအိမ့်', NULL, '-', 'Level-3', '2008-05-24 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'အထက(ခွဲ)သံဘို', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1974, 'မသိင်္ဂီစိုး', NULL, '-', 'Level-3', '2007-11-09 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'အလက၊အညာပန်းပလွန်း', 'ဆော', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1975, 'မသိင်္ဂီမိုး', NULL, '-', 'Level-3', '2007-11-09 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'အလက၊အညာပန်းပလွန်း', 'ဆော', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1976, 'မသက်မွန်ဦး', NULL, '-', 'Level-3', '2007-11-18 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'အထက၊ ဂွေးပင်', 'ဆိပ်ဖြူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1977, 'မရွှေသက်ထားဦး', NULL, '-', 'Level-3', '2007-06-06 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'လ-၁', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1978, 'မခိုင်ဇင်စိုး', NULL, '-', 'Level-3', '2007-06-11 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'ထ-၂', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1979, 'မသက်လျှံအောင်', NULL, '-', 'Level-3', '2007-05-11 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'ထ-၃', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1980, 'မဖွေးဖွေးဇော်', NULL, '-', 'Level-3', '2007-09-12 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'မူလွန်(န)ချောက်ကန်', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1981, 'မသိမ့်နဒီမင်း', NULL, '-', 'Level-3', '2008-06-13 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'ထ(ခွဲ) ကန်တော်', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1982, 'မမေဇင်ကို', NULL, '-', 'Level-3', '2007-09-30 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'ထ(ခွဲ) ညောင်ပင်လှ', 'ပခုက္ကူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1983, 'မချောပိုပို', NULL, '-', 'Level-3', '2007-10-21 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'ထ (ခွဲ) ငတ‌ရော်', 'ရေစကြို', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1984, 'မဇင်ဇင်သိမ့်', NULL, '-', 'Level-3', '2007-10-16 00:00:00', 'မ', 14, 60, 95, 107, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'အထက (ဂွေးပင်)', 'ဆိပ်ဖြူ', 'G-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(1985, 'မောင်စစ်ညိမ်းမောင်', NULL, '-', 'Level-1', '2011-02-22 00:00:00', 'ကျား', 5, 61, 96, 108, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'မဟာဂန္ဓာရုံ', '0', 'NFPE အောင်', '၂၀၂၅-၂၀၂၆', NULL),
(1986, 'မောင်ထင်ရှား', NULL, '-', 'Level-1', '2012-12-08 00:00:00', 'ကျား', 5, 61, 96, 108, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'မဟာဂန္ဓာရုံ', 'မန္တလေး', 'NFPE အောင်', '၂၀၂၅-၂၀၂၆', NULL),
(1987, 'မောင်တေဇလင်းအောင်', NULL, '-', 'Level-1', '2010-10-01 00:00:00', 'ကိုရင်', 5, 61, 96, 108, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'မဟာဂန္ဓာရုံ', 'မန္တလေး', 'NFPE အောင်', '၂၀၂၅-၂၀၂၆', NULL),
(1988, 'မောင်ဖိုးလပြည့်', NULL, '-', 'Level-1', '2012-02-12 00:00:00', 'ကျား', 5, 61, 96, 108, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'အမက, စဉ့်ကိုင် (ဝက်လက်)', 'မန္တလေး', 'စတုတ္ထတန်း (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1989, 'မောင်ဟိန်းထက်ဇံ', NULL, '-', 'Level-1', '2010-01-01 00:00:00', 'ကျား', 5, 61, 96, 108, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'အထက (၁၃)', 'မန္တလေး', 'စတုတ္ထတန်း (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1990, 'မောင်မင်းခန့်ကို', NULL, '-', 'Level-1', '2010-07-23 00:00:00', 'ကျား', 5, 61, 96, 108, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'အထက (၁၆)', 'မန္တလေး', 'စတုတ္ထတန်း (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1991, 'မောင်မြင့်မြတ်နိုးဦး', NULL, '-', 'Level-1', '2008-04-17 00:00:00', 'ကျား', 5, 61, 96, 108, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'အထက (၁)၊ သံရွာကျောင်း', 'မန္တလေး', 'Grade 5', '၂၀၂၅-၂၀၂၆', NULL),
(1992, 'မောင်ဖြိုးမြတ်ဇင်', NULL, '-', 'Level-1', '2010-01-07 00:00:00', 'ကျား', 5, 61, 96, 108, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'အထက(၃၀)', 'မန္တလေး', 'စတုတ္ထတန်း (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(1993, 'မောင်အောင်ခန့်ဖြိုး', NULL, '-', 'Level-1', '2011-04-10 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'ဘက (၁၅)', 'မန္တလေး', 'NFPE အောင်', '၂၀၂၅-၂၀၂၆', NULL),
(1994, 'မောင်အောင်ခန့်မင်းလွင်', NULL, '-', 'Level-1', '2013-04-14 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'အထက (၁)', 'မန္တလေး', 'Grade 5', '၂၀၂၅-၂၀၂၆', NULL),
(1995, 'မောင်စွမ်းပြည့်ဖြိုး', NULL, '-', 'Level-1', '2011-09-21 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'ဘက (၁၅)', 'မန္တလေး', 'NFPE အောင်', '၂၀၂၅-၂၀၂၆', NULL),
(1996, 'မောင်မင်းခန့်ကျော်', NULL, '-', 'Level-1', '2011-05-12 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'ဘက (၁၅)', 'မန္တလေး', 'NFPE အောင်', '၂၀၂၅-၂၀၂၆', NULL),
(1997, 'မောင်ဝေမင်းအောင်', NULL, '-', 'Level-1', '2013-01-24 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'ဘက (၁၅)', 'မန္တလေး', 'NFPE အောင်', '၂၀၂၅-၂၀၂၆', NULL),
(1998, 'မောင်မြတ်ထူးအောင်', NULL, '-', 'Level-1', '2013-02-22 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'ဘက (၁၅)', 'မန္တလေး', 'NFPE အောင်', '၂၀၂၅-၂၀၂၆', NULL),
(1999, 'မောင်ဖြိုးဇာနည်မောင်', NULL, '-', 'Level-1', '2012-08-16 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'အထက(ခွဲ)ကျော်ဇေယျာ', 'မန္တလေး', 'Grade 5', '၂၀၂၅-၂၀၂၆', NULL),
(2000, 'မောင်ဟန်ဇင်ထွန်း', NULL, '-', 'Level-1', '2013-01-14 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'ဘက (၁၅)', 'မန္တလေး', 'NFPE အောင်', '၂၀၂၅-၂၀၂၆', NULL),
(2001, 'မောင်ဖြိုးဝေချစ်', NULL, '-', 'Level-1', '2010-12-22 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'အလက (၉၂) ရွှေပိုးကြီး', 'မန္တလေး', 'စတုတ္ထတန်း (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(2002, 'မောင်သန့်သူရဝင်း', NULL, '-', 'Level-1', '2013-01-11 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'လင်းလက်တော်ဝင်', 'မန္တလေး', 'Grade 5', '၂၀၂၅-၂၀၂၆', NULL),
(2003, 'မောင်ဟိန်းတေဇမငး်', NULL, '-', 'Level-1', '2011-06-13 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'ဘက (၁၅)', 'မန္တလေး', 'Grade 5', '၂၀၂၅-၂၀၂၆', NULL),
(2004, 'မောင်ဇော်ဘုန်းမြတ်', NULL, '-', 'Level-1', '2013-08-01 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'ဘက (၁၅)', 'မန္တလေး', 'NFPE အောင်', '၂၀၂၅-၂၀၂၆', NULL),
(2005, 'မောင်အောင်ချစ်ဦး', NULL, '-', 'Level-1', '2012-01-24 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'ဘက (၁၅)', 'မန္တလေး', 'NFPE အောင်', '၂၀၂၅-၂၀၂၆', NULL),
(2006, 'မောင်ရှိုင်းခန့်အောင်', NULL, '-', 'Level-1', '2013-07-17 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'အထက (၂၆)', 'မန္တလေး', 'NFPE အောင်', '၂၀၂၅-၂၀၂၆', NULL),
(2007, 'မောင်နေဆန်း', NULL, '-', 'Level-1', '2012-04-12 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'အထက (၁၄)', 'မန္တလေး', 'Grade 5', '၂၀၂၅-၂၀၂၆', NULL),
(2008, 'မောင်အာကာဖြိုး', NULL, '-', 'Level-1', '2012-01-11 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'ဘက (၁၅)', 'မန္တလေး', 'NFPE အောင်', '၂၀၂၅-၂၀၂၆', NULL),
(2009, 'မချိုချိုအောင်', NULL, '-', 'Level-1', '2012-01-16 00:00:00', 'မ', 5, 61, 96, 108, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'မဟာဂန္ဓာရုံ', 'မန္တလေး', 'NFPE အောင်', '၂၀၂၅-၂၀၂၆', NULL),
(2010, 'မဖြူစင်မိုးမြင့်', NULL, '-', 'Level-1', '2011-08-11 00:00:00', 'မ', 5, 61, 96, 108, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'မဟာဂန္ဓာရုံ', 'မန္တလေး', 'NFPE အောင်', '၂၀၂၅-၂၀၂၆', NULL),
(2011, 'မအေးသန္တာအောင်', NULL, '-', 'Level-1', '2010-01-17 00:00:00', 'မ', 5, 61, 96, 108, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'အမှတ် (၃)၊ မြစ်မူ', 'မန္တလေး', 'စတုတ္ထတန်း (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(2012, 'မသီရိရွှန်းလဲ့', NULL, '-', 'Level-1', '2011-05-13 00:00:00', 'မ', 5, 61, 96, 108, '2026-01-20 01:57:07', '2026-01-20 01:57:07', 'နွားထိုးကြီး', 'မန္တလေး', 'စတုတ္ထတန်း (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(2013, 'မရွှန်းလဲ့သံစဉ်', NULL, '-', 'Level-1', '2010-06-30 00:00:00', 'မ', 5, 61, 96, 108, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'အမက (၂)', 'မန္တလေး', 'စတုတ္ထတန်း (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(2014, 'မဖြိုးအိနိုင်', NULL, '-', 'Level-1', '2010-09-19 00:00:00', 'သီလရှင်', 5, 61, 96, 108, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'ဝါးရုံကုန်း၊ စဉ့်ကူမြို့', 'မန္တလေး', 'စတုတ္ထတန်း (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(2015, 'မမေသက်ထွန်း', NULL, '-', 'Level-1', '2010-04-15 00:00:00', 'မ', 5, 61, 96, 108, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'အထက (၂၉)', 'မန္တလေး', 'စတုတ္ထတန်း (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(2016, 'မမြသွန်းပုံ', NULL, '-', 'Level-1', '2010-02-18 00:00:00', 'မ', 5, 61, 96, 108, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'အထက (၂၉)', 'မန္တလေး', 'စတုတ္ထတန်း (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(2017, 'မပိုးဖြူသဲ', NULL, '-', 'Level-1', '2011-12-22 00:00:00', 'မ', 5, 61, 96, 129, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'အထက (ခွဲ) ကိုးထောင်ရွာ', 'မန္တလေး', 'စတုတ္ထတန်း (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(2018, 'မခင်မို့မို့ဇော်', NULL, '-', 'Level-1', '2012-10-09 00:00:00', 'မ', 5, 61, 96, 129, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'ဘက (၁၅)', 'မန္တလေး', 'NFPE အောင်', '၂၀၂၅-၂၀၂၆', NULL),
(2019, 'မထူးဝေအောင်', NULL, '-', 'Level-1', '2013-05-09 00:00:00', 'မ', 5, 61, 96, 129, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'ဘက (၁၅)', 'မန္တလေး', 'NFPE အောင်', '၂၀၂၅-၂၀၂၆', NULL),
(2020, 'မရွှန်းလဲဦး', NULL, '-', 'Level-1', '2012-06-10 00:00:00', 'မ', 5, 61, 96, 129, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'ဘက (၁၅)', 'မန္တလေး', 'NFPE အောင်', '၂၀၂၅-၂၀၂၆', NULL),
(2021, 'မနှင်းဝတ်ရည်', NULL, '-', 'Level-1', '2011-12-24 00:00:00', 'မ', 5, 61, 96, 129, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'ဘက (၁၅)', 'မန္တလေး', 'NFPE အောင်', '၂၀၂၅-၂၀၂၆', NULL),
(2022, 'မကြယ်စင်လင်းလက်', NULL, '-', 'Level-1', '2011-02-14 00:00:00', 'မ', 5, 61, 96, 129, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'ဘက (၁၅)', 'မန္တလေး', 'NFPE အောင်', '၂၀၂၅-၂၀၂၆', NULL),
(2023, 'မဖြိုးဖြိုးအောင်', NULL, '-', 'Level-1', '2013-01-23 00:00:00', 'မ', 5, 61, 96, 129, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'အလက  (၂၆)', 'မန္တလေး', 'Grade 5', '၂၀၂၅-၂၀၂၆', NULL),
(2024, 'မအေးနန္ဒာမြင့်', NULL, '-', 'Level-1', '2012-01-11 00:00:00', 'မ', 5, 61, 96, 129, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'အလက (ခွဲ)၂၄', 'မန္တလေး', 'NFPE အောင်', '၂၀၂၅-၂၀၂၆', NULL),
(2025, 'မကေသီအောင်', NULL, '-', 'Level-1', '2012-05-07 00:00:00', 'မ', 5, 61, 96, 129, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'အောင်သာယာ-ဘက', 'ရေစကြို', 'G-5', '၂၀၂၅-၂၀၂၆', NULL),
(2026, 'မောင်ချမ်းမြေ့ဇင်', NULL, '-', 'Level-2', '2011-07-15 00:00:00', 'ကိုရင်', 5, 61, 96, 108, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'မဟာဂန္ဓာရုံ', 'မန္တလေး', 'NFME Level 1', '၂၀၂၅-၂၀၂၆', NULL),
(2027, 'မောင်ဗိုလ်မင်းနိုင်', NULL, '-', 'Level-2', '2012-02-03 00:00:00', 'ကိုရင်', 5, 61, 96, 108, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'မဟာဂန္ဓာရုံ', 'မန္တလေး', 'NFME Level 1', '၂၀၂၅-၂၀၂၆', NULL),
(2028, 'မောင်စည်သူဖြိုး', NULL, '-', 'Level-2', '2011-06-21 00:00:00', 'ကျား', 5, 61, 96, 108, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'မဟာဂန္ဓာရုံ', 'မန္တလေး', 'NFME Level 1', '၂၀၂၅-၂၀၂၆', NULL),
(2029, 'မောင်တေဇအောင်', NULL, '-', 'Level-2', '2011-03-12 00:00:00', 'ကျား', 5, 61, 96, 108, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'မဟာဂန္ဓာရုံ', 'မန္တလေး', 'NFME Level 1', '၂၀၂၅-၂၀၂၆', NULL),
(2030, 'မောင်ကောင်းခန့်ဇော်', NULL, '-', 'Level-2', '2012-09-12 00:00:00', 'ကျား', 5, 61, 96, 108, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'မဟာဂန္ဓာရုံ', 'မန္တလေး', 'NFME Level 1', '၂၀၂၅-၂၀၂၆', NULL),
(2031, 'မောင်ပတ္တမြားထွန်း', NULL, '-', 'Level-2', '2010-10-14 00:00:00', 'ကျား', 5, 61, 96, 108, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'မဟာဂန္ဓာရုံ', 'မန္တလေး', 'NFME Level 1', '၂၀၂၅-၂၀၂၆', NULL),
(2032, 'မောင်ကျော်ကျော်သန့်', NULL, '-', 'Level-2', '2010-04-27 00:00:00', 'ကျား', 5, 61, 96, 108, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'မဟာဂန္ဓာရုံ', 'မန္တလေး', 'NFME Level 1', '၂၀၂၅-၂၀၂၆', NULL),
(2033, 'မောင်ကောင်းမြတ်သူ', NULL, '-', 'Level-2', '2010-07-19 00:00:00', 'ကိုရင်', 5, 61, 96, 108, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'မဟာဂန္ဓာရုံ', 'မန္တလေး', 'Grade 6', '၂၀၂၅-၂၀၂၆', NULL),
(2034, 'မောင်ဝင်းထွဋ်', NULL, '-', 'Level-2', '2008-07-04 00:00:00', 'ကျား', 5, 61, 96, 108, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'မူလွန်-ရှမ်းကလေးကျွန်း', 'မန္တလေး', 'Grade 6', '၂၀၂၅-၂၀၂၆', NULL),
(2035, 'မောင်ဟိန်းထက်နိုင်', NULL, '-', 'Level-2', '2008-10-02 00:00:00', 'ကျား', 5, 61, 96, 108, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'အမှတ်(၂၀)၊ မူလွန်', 'မန္တလေး', 'Grade 6', '၂၀၂၅-၂၀၂၆', NULL),
(2036, 'မောင်လင်းလင်းထွန်း', NULL, '-', 'Level-2', '2009-01-28 00:00:00', 'ကျား', 5, 61, 96, 108, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'အမှတ်(၂၀)၊ မူလွန်', 'မန္တလေး', 'Grade 6', '၂၀၂၅-၂၀၂၆', NULL),
(2037, 'မောင်ချမ်းလင်းဆက်', NULL, '-', 'Level-2', '2008-04-28 00:00:00', 'ကျား', 5, 61, 96, 108, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'အမှတ်(၂၀)၊ မူလွန်', 'မန္တလေး', 'Grade 6', '၂၀၂၅-၂၀၂၆', NULL),
(2038, 'မောင်သုတညီ', NULL, '-', 'Level-2', '2008-04-25 00:00:00', 'ကျား', 5, 61, 96, 108, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'အမှတ်(၂၀)၊ မူလွန်', 'မန္တလေး', 'Grade 6', '၂၀၂၅-၂၀၂၆', NULL),
(2039, 'မောင်ထယ်ဝမ်း', NULL, '-', 'Level-2', '2008-04-12 00:00:00', 'ကျား', 5, 61, 96, 108, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'အထက(၃၄)၊ ချမ်းမြသာစည်', 'မန္တလေး', 'Grade 6', '၂၀၂၅-၂၀၂၆', NULL),
(2040, 'မောင်ဟိန်းဝဏ္ဏ', NULL, '-', 'Level-2', '2009-05-15 00:00:00', 'ကျား', 5, 61, 96, 108, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'အထက(ခွဲ)၂၀', 'မန္တလေး', 'Grade 6', '၂၀၂၅-၂၀၂၆', NULL),
(2041, 'မောင်ဌေးဝယ်ဦး', NULL, '-', 'Level-2', '2011-05-20 00:00:00', 'ကျား', 5, 61, 96, 108, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'အမှတ် (၂၅)၊ ဘက YEC', 'မန္တလေး', 'Grade 6', '၂၀၂၅-၂၀၂၆', NULL),
(2042, 'မောင်ကောင်းဝေလျှံ', NULL, '-', 'Level-2', '2008-11-10 00:00:00', 'ကိုရင်', 5, 61, 96, 108, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'အထက (ခွ)', 'မန္တလေး', 'Grade 6', '၂၀၂၅-၂၀၂၆', NULL),
(2043, 'မောင်ညီညီထွန်း', NULL, '-', 'Level-2', '2008-10-11 00:00:00', 'ကျား', 5, 61, 96, 108, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'အမှတ်(၁)၊ စလေဘက', 'မန္တလေး', 'Grade 6', '၂၀၂၅-၂၀၂၆', NULL),
(2044, 'မောင်ချစ်ညီညီပိုင်', NULL, '-', 'Level-2', '2008-12-10 00:00:00', 'ကျား', 5, 61, 96, 108, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'အမှတ် (၂၄)၊ မဟာအောင်မြေ', 'မန္တလေး', 'Grade 6', '၂၀၂၅-၂၀၂၆', NULL),
(2045, 'မောင်ဟိန်းမင်းထက်', NULL, '-', 'Level-2', '2009-03-13 00:00:00', 'ကျား', 5, 61, 96, 108, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'အမှတ်(၁၄)၊ မူလွန်မဟာအောင်မြေ', 'မန္တလေး', 'Grade 6', '၂၀၂၅-၂၀၂၆', NULL),
(2046, 'မောင်မြင့်မြတ်နိုးဦး', NULL, '-', 'Level-2', '2008-04-17 00:00:00', 'ကျား', 5, 61, 96, 108, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'အထက-သံရွာကျောက်ဆည်', 'မန္တလေး', 'ပဉ္စမတန်း(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(2047, 'မောင်ဇွဲညီ', NULL, '-', 'Level-2', '2009-08-07 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'ဘက (၁၅)', 'မန္တလေး', 'NFME Level 1', '၂၀၂၅-၂၀၂၆', NULL),
(2048, 'မောင်ခန့်သူ', NULL, '-', 'Level-2', '2009-01-21 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'ဘက (၁၅)', 'မန္တလေး', 'NFME Level 1', '၂၀၂၅-၂၀၂၆', NULL),
(2049, 'မောင်ဇွဲမင်းထက်', NULL, '-', 'Level-2', '2010-10-26 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'ဘက (၁၅)', 'မန္တလေး', 'NFME Level 1', '၂၀၂၅-၂၀၂၆', NULL),
(2050, 'မောင်ဟိန်းသော်ဇင်စိုး', NULL, '-', 'Level-2', '2011-01-21 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'ဘက (၁၅)', 'မန္တလေး', 'NFME Level 1', '၂၀၂၅-၂၀၂၆', NULL),
(2051, 'မောင်အောင်ဘိုဘို', NULL, '-', 'Level-2', '2012-01-01 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'ဘက (၁၅)', 'မန္တလေး', 'NFME Level 1', '၂၀၂၅-၂၀၂၆', NULL),
(2052, 'မောင်ဖြိုးမင်းခန့်', NULL, '-', 'Level-2', '2012-06-10 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'ဘက (၁၅)', 'မန္တလေး', 'NFME Level 1', '၂၀၂၅-၂၀၂၆', NULL),
(2053, 'မောင်အောင်ဇေဖြိုး', NULL, '-', 'Level-2', '2011-12-01 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'ဘက (၁၅)', 'မန္တလေး', 'NFME Level 1', '၂၀၂၅-၂၀၂၆', NULL),
(2054, 'မောင်မင်းဘုန်းမြတ်', NULL, '-', 'Level-2', '2012-06-07 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'ဘက (၁၅)', 'မန္တလေး', 'NFME Level 1', '၂၀၂၅-၂၀၂၆', NULL),
(2055, 'မောင်မင်းဉာဏ်သာ', NULL, '-', 'Level-2', '2012-09-20 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'ဘက (၁၅)', 'မန္တလေး', 'NFME Level 1', '၂၀၂၅-၂၀၂၆', NULL),
(2056, 'မောင်ဟန်သူရိန်လင်း', NULL, '-', 'Level-2', '2010-01-30 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'အထက (၃၁)', 'မန္တလေး', 'Grade 6', '၂၀၂၅-၂၀၂၆', NULL),
(2057, 'မောင်ဈာန်ရဲထက်', NULL, '-', 'Level-2', '2010-04-10 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'အထက(၂၇)', 'မန္တလေး', 'Grade 6', '၂၀၂၅-၂၀၂၆', NULL),
(2058, 'မောင်အောင်မြင့်မြတ်', NULL, '-', 'Level-2', '2010-05-10 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'ဘက (၂၂)', 'မန္တလေး', 'Grade 6', '၂၀၂၅-၂၀၂၆', NULL),
(2059, 'မောင်ကျော်ဇင်လတ်', NULL, '-', 'Level-2', '2009-12-05 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'အထက (၂၇)', 'မန္တလေး', 'Grade 6', '၂၀၂၅-၂၀၂၆', NULL),
(2060, 'မောင်နေထက်လင်း', NULL, '-', 'Level-2', '2009-03-07 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'အထက (၃၀)', 'မန္တလေး', 'Grade 5 (ဟောင်း)', '၂၀၂၅-၂၀၂၆', NULL),
(2061, 'မောင်လမင်းကိုကိုအောင်', NULL, '-', 'Level-2', '2009-05-07 00:00:00', 'ကျား', 5, 61, 96, 129, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'အထက (၂၇)', 'မန္တလေး', 'Grade 6', '၂၀၂၅-၂၀၂၆', NULL),
(2062, 'မယုဇာကျော်', NULL, '-', 'Level-2', '2009-02-07 00:00:00', 'မ', 5, 61, 96, 109, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'ဘက(၁၅)', 'မန္တလေး', 'NFME Level 1', '၂၀၂၅-၂၀၂၆', NULL),
(2063, 'မပိုးသီရိကို', NULL, '-', 'Level-2', '2011-03-03 00:00:00', 'မ', 5, 61, 96, 109, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'ဘက(၁၅)', 'မန္တလေး', 'NFME Level 1', '၂၀၂၅-၂၀၂၆', NULL),
(2064, 'မပြည့်ပြည့်', NULL, '-', 'Level-2', '2010-07-06 00:00:00', 'မ', 5, 61, 96, 109, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'ဘက(၁၅)', 'မန္တလေး', 'NFME Level 1', '၂၀၂၅-၂၀၂၆', NULL),
(2065, 'မအေးမြတ်မိုး', NULL, '-', 'Level-2', '2012-05-20 00:00:00', 'မ', 5, 61, 96, 109, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'ဘက(၁၅)', 'မန္တလေး', 'NFME Level 1', '၂၀၂၅-၂၀၂၆', NULL),
(2066, 'မရွှန်းလဲ့သဒ္ဒါအိမ်', NULL, '-', 'Level-2', '2012-01-30 00:00:00', 'မ', 5, 61, 96, 109, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'ဘက(၁၅)', 'မန္တလေး', 'NFME Level 1', '၂၀၂၅-၂၀၂၆', NULL),
(2067, 'မမျိုးရတီသူ', NULL, '-', 'Level-2', '2012-01-13 00:00:00', 'မ', 5, 61, 96, 109, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'ဘက(၁၅)', 'မန္တလေး', 'NFME Level 1', '၂၀၂၅-၂၀၂၆', NULL),
(2068, 'မဖြူစင်စိုး', NULL, '-', 'Level-2', '2012-09-20 00:00:00', 'မ', 5, 61, 96, 109, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'ဘက(၁၅)', 'မန္တလေး', 'NFME Level 1', '၂၀၂၅-၂၀၂၆', NULL),
(2069, 'မခင်ယွန်းစံ', NULL, '-', 'Level-2', '2010-08-29 00:00:00', 'မ', 5, 61, 96, 109, '2026-01-20 01:57:08', '2026-01-20 01:57:08', 'ဘက(၁၅)', 'မန္တလေး', 'NFME Level 1', '၂၀၂၅-၂၀၂၆', NULL),
(2070, 'စောဒံယေလ', NULL, '-', 'Level-3', '2008-10-25 00:00:00', 'ကျား', 7, 69, 107, 122, '2026-01-20 01:58:56', '2026-01-20 01:58:56', 'ရေကြည်(ဘက)ဟင်္သာတ', 'ဟင်္သာတ', 'NFME LEVEL-2', '၂၀၂၅-၂၀၂၆', NULL),
(2071, 'မယွန်းဝတီစံ', NULL, '-', 'Level-3', '2008-09-05 00:00:00', 'မ', 7, 69, 107, 122, '2026-01-20 01:58:56', '2026-01-20 01:58:56', 'ရေကြည်(ဘက)ဟင်္သာတ', 'ဟင်္သာတ', 'NFME LEVEL-2', '၂၀၂၅-၂၀၂၆', NULL),
(2072, 'မရွှေရည်ဝင်းမေ', NULL, '-', 'Level-3', '2010-03-31 00:00:00', 'မ', 7, 69, 107, 122, '2026-01-20 01:58:56', '2026-01-20 01:58:56', 'အထက-(၄)ဟင်္သာတ', 'ဟင်္သာတ', 'Grade-8', '၂၀၂၅-၂၀၂၆', NULL),
(2073, 'မောင်ဖြိုးစည်သူ', NULL, '-', 'Level-3', '2008-04-10 00:00:00', 'ကျား', 7, 69, 107, 122, '2026-01-20 01:58:56', '2026-01-20 01:58:56', 'အထက-(၄)ဟင်္သာတ', 'ဟင်္သာတ', 'Grade-8', '၂၀၂၅-၂၀၂၆', NULL),
(2074, 'မလင်းလက်ဖြိုး', NULL, '-', 'Level-3', '2007-11-01 00:00:00', 'ကိုရင်', 7, 69, 107, 122, '2026-01-20 01:58:56', '2026-01-20 01:58:56', 'အလက-(၂)ရန်ကင်း', 'ရန်ကင်း', 'Grade-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(2075, 'မောင်သန့်စင်ဖြိုး', NULL, '-', 'Level-3', '2010-11-19 00:00:00', 'ကိုရင်', 7, 69, 107, 123, '2026-01-20 01:58:56', '2026-01-20 01:58:56', 'ဓမ္မဗိမာန်(ဘက)ဟင်္သာတ', 'ဟင်္သာတ', 'NFPE LEVEL-2', '၂၀၂၅-၂၀၂၆', NULL),
(2076, 'မောင်ကျော်သူဝင်း', NULL, '-', 'Level-3', '2008-05-11 00:00:00', 'ကျား', 7, 69, 107, 123, '2026-01-20 01:58:56', '2026-01-20 01:58:56', 'အထက-(၁)ဟင်္သာတ', 'ဟင်္သာတ', 'Grade-7(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(2077, 'မထက်ဦးခင်ခင်', NULL, '-', 'Level-3', '2008-11-02 00:00:00', 'မ', 7, 69, 107, 123, '2026-01-20 01:58:56', '2026-01-20 01:58:56', 'ဓမ္မဗိမာန်(ဘက)ဟင်္သာတ', 'ဟင်္သာတ', 'NFME LEVEL-2', '၂၀၂၅-၂၀၂၆', NULL),
(2078, 'မစံရတီမိုး', NULL, '-', 'Level-3', '2009-05-14 00:00:00', 'မ', 7, 69, 107, 123, '2026-01-20 01:58:56', '2026-01-20 01:58:56', 'အလက-(၃)ဟင်္သာတ', 'ဟင်္သာတ', 'Grade-8', '၂၀၂၅-၂၀၂၆', NULL),
(2079, 'နန့်ဘလယ်ဇင်ဝင်းလတ်', NULL, '-', 'Level-3', '2008-01-18 00:00:00', 'မ', 7, 69, 107, 123, '2026-01-20 01:58:56', '2026-01-20 01:58:56', 'အထက-(၃)ဟင်္သာတ', 'ဟင်္သာတ', 'Grade-6(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(2080, 'မောင်မင်းသွေးခန့်', NULL, '-', 'Level-3', '2009-08-12 00:00:00', 'ကျား', 7, 69, 107, 123, '2026-01-20 01:58:56', '2026-01-20 01:58:56', 'အထက-(၃)ဟင်္သာတ', 'ဟင်္သာတ', 'Grade-6(ဟ)', '၂၀၂၅-၂၀၂၆', NULL),
(2081, 'မောင်ထက်ဝေယံဇော်', NULL, '-', 'Level-3', '2009-07-10 00:00:00', 'ကိုရင်', 7, 69, 107, 124, '2026-01-20 01:58:56', '2026-01-20 01:58:56', 'အထက-ဒူးယားဟင်္သာတ', 'ဟင်္သာတ', 'Grade-7', '၂၀၂၅-၂၀၂၆', NULL),
(2082, 'မောင်မြင့်မြတ်အောင်', NULL, '-', 'Level-3', '2011-10-05 00:00:00', 'ကိုရင်', 7, 69, 107, 124, '2026-01-20 01:58:56', '2026-01-20 01:58:56', 'အထက-(၃)လက်ပံတန်း', 'လက်ပံတန်း', 'Grade-7', '၂၀၂၅-၂၀၂၆', NULL),
(2083, 'မောင်အောင်မျိုးဟိန်း', NULL, '-', 'Level-3', '2011-11-02 00:00:00', 'ကိုရင်', 7, 69, 107, 124, '2026-01-20 01:58:56', '2026-01-20 01:58:56', 'ထ(ခွဲ)ကင်မွန်းချောင်း', 'ဟင်္သာတ', 'Grade-7', '၂၀၂၅-၂၀၂၆', NULL),
(2084, 'မောင်ရဲမာန်ထက်', NULL, '-', 'Level-3', '2008-10-29 00:00:00', 'ကိုရင်', 7, 69, 107, 124, '2026-01-20 01:58:56', '2026-01-20 01:58:56', 'မူလွန်လယ်တီ-ဘက', 'ဟင်္သာတ', 'Grade-8', '၂၀၂၅-၂၀၂၆', NULL);

-- --------------------------------------------------------

--
-- Table structure for table `student_academic_infos`
--

CREATE TABLE `student_academic_infos` (
  `id` bigint UNSIGNED NOT NULL,
  `board_reg_no` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `student_id` int UNSIGNED NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `student_academic_infos`
--

INSERT INTO `student_academic_infos` (`id`, `board_reg_no`, `student_id`, `created_at`, `updated_at`) VALUES
(38, '0130', 43, '2025-07-06 11:47:38', '2025-08-14 21:53:15'),
(40, '0082', 45, '2025-07-06 12:22:35', '2025-08-14 19:22:40'),
(41, '0020', 46, '2025-07-06 12:24:35', '2025-08-14 19:27:09'),
(43, '0215', 48, '2025-07-06 12:31:41', '2025-08-14 19:33:07'),
(44, '0143', 49, '2025-07-06 12:35:07', '2025-08-14 19:34:58'),
(45, '0050', 50, '2025-07-06 12:37:33', '2025-08-14 19:37:11'),
(48, '0122', 53, '2025-07-06 12:45:33', '2025-08-14 19:41:30'),
(49, '0105', 54, '2025-07-06 12:48:04', '2025-08-14 19:43:11'),
(50, '0104', 55, '2025-07-06 14:34:54', '2025-08-03 20:28:40'),
(52, '0010', 65, '2025-08-13 15:10:31', '2025-08-13 15:10:31'),
(54, '0300', 68, '2025-08-13 19:08:07', '2025-08-13 19:08:07'),
(55, '0302', 69, '2025-08-13 19:12:09', '2025-08-13 19:12:09'),
(56, '0303', 70, '2025-08-13 19:18:59', '2025-08-13 19:18:59'),
(57, '0305', 71, '2025-08-13 19:30:34', '2025-08-13 19:30:34'),
(58, '0306', 72, '2025-08-13 19:33:20', '2025-08-13 19:33:20'),
(59, '0235', 73, '2025-08-13 19:45:34', '2025-08-13 19:45:34'),
(60, '0236', 74, '2025-08-13 19:50:42', '2025-08-13 19:50:42'),
(61, '0237', 75, '2025-08-13 19:53:52', '2025-08-13 19:53:52'),
(62, '0238', 76, '2025-08-13 19:57:46', '2025-08-13 19:57:46'),
(63, '0309', 77, '2025-08-13 20:00:53', '2025-08-13 20:00:53'),
(64, '0219', 78, '2025-08-13 20:03:43', '2025-08-13 20:03:43'),
(65, '0299', 79, '2025-08-13 20:18:24', '2025-08-13 20:18:24'),
(66, '0310', 80, '2025-08-13 20:21:39', '2025-08-13 20:21:39'),
(67, '0296', 81, '2025-08-13 20:24:56', '2025-08-13 20:24:56'),
(68, '0311', 82, '2025-08-13 20:28:47', '2025-08-13 20:28:47'),
(69, '3728', 83, '2025-08-13 20:32:26', '2025-08-13 20:32:26'),
(70, '0099', 84, '2025-08-13 20:57:33', '2025-08-13 20:57:33'),
(71, '0107', 85, '2025-08-13 21:00:20', '2025-08-13 21:00:20'),
(72, '0135', 86, '2025-08-13 21:03:06', '2025-08-13 21:03:06'),
(73, '0227', 87, '2025-08-13 21:08:08', '2025-08-13 21:08:08'),
(74, '0213', 88, '2025-08-13 21:11:20', '2025-08-13 21:11:20'),
(75, '0239', 89, '2025-08-13 21:18:22', '2025-08-13 21:18:22'),
(76, '0240', 90, '2025-08-13 21:21:17', '2025-08-13 21:21:17'),
(77, '0313', 91, '2025-08-13 21:33:12', '2025-08-13 21:33:12'),
(78, '0108', 92, '2025-08-13 21:38:21', '2025-08-13 21:38:21'),
(79, '0114', 93, '2025-08-13 21:40:50', '2025-08-13 21:40:50'),
(80, '0179', 94, '2025-08-13 21:43:09', '2025-08-13 21:43:09'),
(81, '0210', 95, '2025-08-13 21:45:08', '2025-08-13 21:45:08'),
(82, '0312', 96, '2025-08-13 21:48:19', '2025-08-13 21:48:19'),
(83, '0111', 97, '2025-08-14 14:06:57', '2025-09-02 21:51:24'),
(84, '0123', 98, '2025-08-14 14:13:00', '2025-08-14 14:13:00'),
(85, '0221', 99, '2025-08-14 14:20:34', '2025-08-14 14:24:42'),
(86, '0222', 100, '2025-08-14 14:24:00', '2025-08-14 14:24:00'),
(87, '0103', 101, '2025-08-14 14:34:59', '2025-08-14 14:34:59'),
(88, '0119', 102, '2025-08-14 14:38:12', '2025-08-14 14:38:12'),
(89, '0245', 103, '2025-08-14 14:42:27', '2025-08-14 14:42:27'),
(90, '0195', 104, '2025-08-14 14:47:43', '2025-08-14 14:47:43'),
(91, '0291', 105, '2025-08-14 18:49:08', '2025-08-14 18:49:08'),
(92, '0251', 106, '2025-08-14 18:58:28', '2025-08-14 18:58:28'),
(93, '0297', 107, '2025-08-14 19:04:27', '2025-08-14 19:04:27'),
(94, '0032', 108, '2025-08-14 19:08:04', '2025-08-14 19:08:04'),
(95, '0126', 109, '2025-08-14 19:11:14', '2025-08-14 19:11:14'),
(96, '0315', 110, '2025-08-14 19:14:16', '2025-08-14 19:14:16'),
(97, '0001', 111, '2025-08-14 19:46:44', '2025-08-14 19:46:44'),
(98, '0055', 112, '2025-08-14 19:50:00', '2025-08-14 21:38:10'),
(99, '0093', 113, '2025-08-14 20:00:37', '2025-08-14 20:00:37'),
(100, '0144', 114, '2025-08-14 20:52:18', '2025-08-14 20:52:18'),
(101, '0197', 115, '2025-08-14 20:58:21', '2025-08-14 20:58:21'),
(102, '0314', 116, '2025-08-14 21:03:29', '2025-08-14 21:03:29');

-- --------------------------------------------------------

--
-- Table structure for table `student_parent_infos`
--

CREATE TABLE `student_parent_infos` (
  `id` bigint UNSIGNED NOT NULL,
  `student_id` int UNSIGNED NOT NULL,
  `father_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `father_phone` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `mother_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `mother_phone` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `parent_address` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL,
  `nrc_father` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `nrc_mother` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `father_occupation` text COLLATE utf8mb4_unicode_ci,
  `mother_occupation` text COLLATE utf8mb4_unicode_ci,
  `parent_address2` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `student_parent_infos`
--

INSERT INTO `student_parent_infos` (`id`, `student_id`, `father_name`, `father_phone`, `mother_name`, `mother_phone`, `parent_address`, `created_at`, `updated_at`, `nrc_father`, `nrc_mother`, `father_occupation`, `mother_occupation`, `parent_address2`) VALUES
(776, 670, 'ဦးနေလင်းအောင်', NULL, 'ဒေါ်မိုးသဲဦး', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(778, 672, 'ဦးစိန်မောင်မြင့်', NULL, 'ဒေါ်နန်းမိုလောင်', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(779, 673, 'ဦးသိန်းထွန်းနိုင်', NULL, 'ဒေါ်ခင်မိုးဆွေ', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(780, 674, 'ဦးအေးမင်းထွဋ်', NULL, 'ဒေါ်မိုးမိုး', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(781, 675, 'ဦးမျိုးထက်', NULL, 'ဒေါ်ဇင်ဇင်', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(782, 676, 'ဦးအောင်အောင်', NULL, 'ဒေါ်အေးအေးစိုး', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(783, 677, 'ဦးမောင်ထွေး', NULL, 'ဒေါ်အေးအေးအောင်', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(784, 678, 'ဦးဇော်ဝင်း', NULL, 'ဒေါ်မခိုင်', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(785, 679, 'ဦးတင်လင်းဦး', NULL, 'ဒေါ်ဇင်မာချို', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(786, 680, 'ဦးမောင်ဇော်', NULL, 'ဒေါ်အညို', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(787, 681, 'ဦးပြည့်ဖြိုးအောင်', NULL, 'ဒေါ်ဌေးယုဝင်', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(788, 682, 'ဦးနေဝင်းထွေး', NULL, 'ဒေါ်ပုလဲထွန်း', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(789, 683, 'ဦးနိုင်မျိုးထွန်း', NULL, 'ဒေါ်အိဖြူပြင်', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(790, 684, 'ဦးထွန်းထွန်းဦး', NULL, 'ဒေါ်ကြည်ကြည်ရွှေ', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(791, 685, 'ဦးနိုင်လင်း', NULL, 'ဒေါ်ယုသိင်္ဂီနိုင်', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(792, 686, 'ဦးရေးတင်', NULL, 'ဒေါ်ဖြူဖြူမော်', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(793, 687, 'ဦးရန်နောင်စိုး', NULL, 'ဒေါ်စန်းအိဖြူ', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(794, 688, 'ဦးသန်းဝင်းမင်း', NULL, 'ဒေါ်နှင်းနှင်းကြည်', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(795, 689, 'ဦးမင်းမင်းချစ်', NULL, 'ဒေါ်အယ်ပလုဖော', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(796, 690, 'ဦးမန်းမြအုန်း', NULL, 'နန်းစေးအိုင်', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(797, 691, 'ဦးအောင်မင်းလွင်', NULL, 'ဒေါ်ခိုင်ခိုင်လင်း', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(798, 692, 'ဦးကျော်ကျော်ဦး', NULL, 'ဒေါ်တင်ဌေးရီ', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(799, 693, 'ဦးမျိုးဝင်း', NULL, 'ဒေါ်သင်းသင်းမော်', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(800, 694, 'ဦးမောင်အေး', NULL, 'ဒေါ်စန်းနု', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(801, 695, 'ဦးလင်းအောင်', NULL, 'ဒေါ်အိအိဖြူ', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(802, 696, 'ဦးမျိုးမင်းဦး', NULL, 'ဒေါ်ဌေးဌေးရီ', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(803, 697, 'ဦးထွန်းထွန်းဝင်း', NULL, 'ဒေါ်ထွေထွေးဝင်း', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(804, 698, 'ဦးစိုးမိုး', NULL, 'ဒေါ်စုစုလှိုင်', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(805, 699, 'ဦးသက်နိုင်ဦး', NULL, 'ဒေါ်တင်ဝင်းမာ', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(806, 700, 'ဦးကြည်စိုး', NULL, 'ဒေါ်အိဇော်ထက်', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(807, 701, 'ဦးတင်သူရ', NULL, 'ဒေါ်သီသီစိုး', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(808, 702, 'ဦးဝင်းနိုင်', NULL, 'ဒေါ်စန်းအေး', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(809, 703, 'ဦးဉာဏ်ဝင်းလှိုင်', NULL, 'ဒေါ်နီနီဝင်း', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(810, 704, 'ဦးမန်းလှဝင်း', NULL, 'ဒေါ်ဥမ္မာ', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(811, 705, 'ဦးထွန်းအေး', NULL, 'ဒေါ်ခိုင်ခိုင်သိန်း', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(812, 706, 'ဦးဇော်ဇော်', NULL, 'ဒေါ်လှလှဝင်း', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(813, 707, 'ဦးညီညီအောင်', NULL, 'ဒေါ်နွယ်ဦး', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(814, 708, 'ဦးစည်သူ', NULL, 'ဒေါ်အဲ့လာဖေါရှီး', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(815, 709, 'ဦးပြည်အောင်မိုး', NULL, 'ဒေါ်တင်တင်သိန်း', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(816, 710, 'ဦးစောထူး', NULL, 'ဒေါ်သန်းနီ', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(817, 711, 'ဦးရန်ပိုင်ဝင်း', NULL, 'ဒေါ်ဝေဝေလှိုင်', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(818, 712, 'ဦးကောင်းစုဝင်း', NULL, 'ဒေါ်နန်းမိုးအေး', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(819, 713, 'ဦးဝင်းကိုကို', NULL, 'ဒေါ်ဝင်းဆုမွန်', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(820, 714, 'ဦးဝင်းလှိုင်', NULL, 'ဒေါ်ဥမ္မာ', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(821, 715, 'ဦးဆန်းမင်း', NULL, 'ဒေါ်ခင်နှင်းသက်', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(822, 716, 'ဦးတင်ထွဋ်', NULL, 'ဒေါ်ညိုညိုဝင်း', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(823, 717, 'ဦးမျိုးသန့်', NULL, 'ဒေါ်ရွှေဇင်', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(824, 718, 'ဦးဝင်းနိုင်', NULL, 'ဒေါ်စန်းအေး', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(825, 719, 'ဦးကျော်‌ကျော်‌ဦး', NULL, 'ဒေါ်ဌေးကြွယ်', NULL, '-', '2026-01-19 09:53:02', '2026-01-19 09:53:02', NULL, NULL, NULL, NULL, NULL),
(826, 720, 'ဦးသန်းဦး', NULL, 'ဒေါ်မလုံး', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(827, 721, 'ဦးသက်နိုင်ဦး', NULL, 'ဒေါ်မျိုးမြင့်နွယ်', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(828, 722, 'ဦးမြတ်ဌေး', NULL, 'ဒေါ်ခင်ချိုမာ', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(829, 723, 'ဦးမျိုးခိုင်', NULL, 'ဒေါ်သီတာ', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(830, 724, 'ဦးစိုးဝင်း', NULL, 'ဒေါ်တင်တင်သန်း', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(831, 725, 'ဦးစိုးခိုင်', NULL, 'ဒေါ်ကြည်ကြည်ဝင်း', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(832, 726, 'ဦးမိုးမင်း', NULL, 'ဒေါ်‌အေးအေးချို', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(833, 727, 'ဦးမျိုးညွန့်', NULL, 'ဒေါ်ချစ်ချစ်ချော', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(834, 728, 'ဦးဗိုလ်ဦးဖေ', NULL, 'ဒေါ်စုပြည့်သက်ထား', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(835, 729, 'ဦးမင်းမင်းချစ်', NULL, 'နော်အယ်ပလုဖေါ', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(836, 730, 'ဦးမင်းမင်းညွန့်', NULL, 'ဒေါ်ဖြူဖြူစန်း', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(837, 731, 'ဦးနေနိုင်ဦး', NULL, 'ဒေါ်ယုယုမွန်', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(838, 732, 'ဦးရန်နိုင်', NULL, 'ဒေါ်စန္ဒာခင်', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(839, 733, 'ဦးမင်းစိုးအောင်', NULL, 'ဒေါ်နန်းမာလာအောင်', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(840, 734, 'ဦးမြင့်စန်း', NULL, 'ဒေါ်ခိုင်ငြိမ်းအေး', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(841, 735, 'ဦးလွင်ဦး', NULL, 'ဒေါ်အိအိချို', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(842, 736, 'ဦးအောင်သူ', NULL, 'ဒေါ်အေးအေးစိုး', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(843, 737, 'ဦးထွန်းနိုင်', NULL, 'ဒေါ်‌မေမြတ်နိုး', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(844, 738, 'ဦးခင်မောင်ထွန်း', NULL, 'ဒေါ်ဆောင်းသန္တာ', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(845, 739, 'ဦးပုမ်းလျန်းမုန်', NULL, 'ဒေါ်ကျိန်ဟောက်ဒိမ့်', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(846, 740, 'ဦးဇမ်းခန့်မန်', NULL, 'ဒေါ်ဇမ်းခေါလ်းညောင်', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(847, 741, 'ဦးထန်ခင့်ဂင့်', NULL, 'ဒေါ်ဇိုဇမ်းညောင်', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(848, 742, 'ဦးဝုန်ဂိုးလျန်း', NULL, 'ဒေါ်ဒွန့်ဇငိုင်', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(849, 743, 'ဦးကျင့်ခန့်ဆွင်း', NULL, 'ဒေါ်နိမ်ငိုက်ဒွန့်', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(850, 744, 'ဦး တီာလ်ဇလိန်း', NULL, 'ဒေါ် နီနီထွန်း', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(851, 745, 'ဦး နှီာရ်ကျုံး', NULL, 'ဒေါ် တလွဲကျင်ပါရ်', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(852, 746, 'ဦး တလွန်ဘိခ့်ထန်', NULL, 'ဒေါ်အက်စတာဝေစန်းကြည်', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(853, 747, 'ဦး လျန်လုံ', NULL, 'ဒေါ် ငွန်သွေး', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(854, 748, 'ဦး ဗျက်ကျဲအို', NULL, 'ဒေါ် ရှယ်သင်ပါရ်', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(855, 749, 'ဦး ထန်နှင်းဆန်', NULL, 'ဒေါ် တီာလ်လှီယာန်း', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(856, 750, 'ဦး ဗန်လာလ်လျန်', NULL, 'ဒေါ် ငုံလီယံခင်', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(857, 751, 'ဦး နောလ်ကျုံးဘိခ့်', NULL, 'ဒေါ် အီယန်း', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(858, 752, 'ဦး သက်အောင်', NULL, 'ဒေါ် လာလ်မွန်ပွီး', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(859, 753, 'ဦး ငွန်ခါရ်', NULL, 'ဒေါ် ဘွယ်ကျဲရ်', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(860, 754, 'ဦး ဗျက်ဟူးအောရ်', NULL, 'ဒေါ် မန်ဇာအီယာန်း', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(861, 755, 'ဦး ထန်လှေ', NULL, 'ဒေါ် ဒေါ့ထမွေး', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(862, 756, 'ဦး ချန်ကျဲအိုထန်', NULL, 'ဒေါ် ဇိန်သန်း', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(863, 757, 'ဦး ထာကျုံး', NULL, 'ဒေါ် နီလဲင်မွှေး', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(864, 758, 'ဦး အောင်လင်း', NULL, 'ဒေါ် မန်ဒိမ်ပါရ်', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(865, 759, 'ဦးဗျက်မွှန်', NULL, 'ဒေါ်ဆွီးလျန်ဇိန်း', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(866, 760, 'ဦးကျုံးဟီး', NULL, '‌ဒေါ်သောမ်တလဲမ်း', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(867, 761, 'ဦးခွလှယ်ထောင်း', NULL, 'ဒေါ်ဆသင်သျှိမ်း', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(868, 762, 'ဦးဗန်နယ်ထန်း', NULL, 'ဒေါ်ဟရန်ဘွဲဒိမ်', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(869, 763, 'ဦးငွန်လျန်ဘွေ', NULL, 'ဒေါ်ဘွေလဲင်ဆုန်း', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(870, 764, 'ဦးထလာကျဲအိုထန်', NULL, 'ဒေါ်ရဲမ်လှဲဆုန်', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(871, 765, 'ဦးတွန်ထောင်', NULL, 'ဒေါ်ဇုန်လဲန်တီာလ်', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(872, 766, 'ဦးဗန်ရိုဆန်', NULL, 'ဒေါ်တီာလ်လှောန်ဆုန်', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(873, 767, 'ဦးမန်ဆွမ်း', NULL, 'ဒေါ်ထောင်တီာလ်', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(875, 769, 'ဦးဗန်ဟုပ်', NULL, 'ဒေါ်ဆုန်ကြည်', NULL, '-', '2026-01-19 10:15:40', '2026-01-19 10:15:40', NULL, NULL, NULL, NULL, NULL),
(876, 770, 'ဦးလာလ်လျန်မွေးအာ', NULL, 'ဒေါ်ကရေစီ', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(877, 771, 'ဦးဆာမူအဲလ်', NULL, 'ဒေါ်ဇာနှဲမ်း', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(878, 772, 'ဦးရမ်လျန်း', NULL, 'ဒေါ်အီယန်နှဲမ်း', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(879, 773, 'ဦးဇာရှန်း', NULL, 'ဒေါ်ငွန်ဒီး', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(880, 774, 'ဦးဗန်ဘွဲတွမ်ထန်', NULL, 'ဒေါ်ရမ်ထန်မွေး', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(881, 775, 'ဦးထွန်းအောင်', NULL, 'ဒေါ်ငွန်လှထွေး', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(882, 776, 'ဦးအောင်ဝင်း', NULL, 'ဒေါ်ဗျက်ထာနှဲမ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(883, 777, 'ဦးဟရမ်လှယ်ပုမ်', NULL, 'ဒေါ်ဗန်ထောင်ဆုန်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(884, 778, 'ဦးဗန်တလုံး', NULL, 'ဒေါ်ငွန်ရီးပါရ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(885, 779, 'ဦးသင်ကုန်', NULL, 'ဒေါ်ထန်လန်ကြည်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(886, 780, 'ဦးရုန်ဟူ', NULL, 'ဒေါ်သောခ့်မဲင်တီာလ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(887, 781, 'ဦးဟွယ်မောင်', NULL, 'ဒေါ်ဗာကူး', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(888, 782, 'ဦးသေဆန်', NULL, 'ဒေါ်ဒေါသ်ချင်တီာလ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(889, 783, 'ဦးလာလ်နွန်ထန်း', NULL, 'ဒေါ်သောခ့်လှောန်ဖမ်း', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(890, 784, 'ဦးထောင်ကီးယို', NULL, '‌ဒေါ်ဖမ်ထွေး', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(891, 785, 'ဦးတလွန်ဇထန်', NULL, 'ဒေါ်ရမ်ဆုန်မွေ', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(892, 786, 'ဦးဆိုင်မှုန်း', NULL, 'ဒေါ်မှဲ့ပါရ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(893, 787, 'ဦးထွန်းကြိုင်', NULL, 'ဒေါ်အေးမောင်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(894, 788, 'ဦး အောင်လင်း', NULL, 'ဒေါ် မန်ဒိမ်ပါရ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(895, 789, 'ဦး ဆန်းလွင်ဦး', NULL, 'ဒေါ် ငွန်လှေးကိုင်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(896, 790, 'ဦး ချန်ကျဲအိုထန်', NULL, 'ဒေါ် ဇိန်သန်း', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(897, 791, 'ဦး ဟွေကျုံးထန်', NULL, 'ဒေါ် ကျဲရ်ချင်းပါရ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(898, 792, 'ဦး ခွါနှင်း', NULL, 'ဒေါ် တီာလ်ဘူး', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(899, 793, 'ဦး ကျုံးဟီး', NULL, 'ဒေါ် သောခ့်တလဲမ်း', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(900, 794, 'ဦး ကျုံဟူး', NULL, 'ဒေါ် စန်းစန်းနွယ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(901, 795, 'ဦး ထလာကမ်း', NULL, 'ဒေါ် မန်လမ်နှီယာန်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(902, 796, 'ဦး ဗန်လာလ်လျန်', NULL, 'ဒေါ် ငုံလီယံခင်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(903, 797, 'ဦး သောခ့်မှုန်', NULL, 'ဒေါ် သင်ကျဲရ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(904, 798, 'ဦး ဟရမ်ဝုန်း', NULL, 'ဒေါ် ကျိန်ညန်စင်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(905, 799, 'ဦး ဟရမ်ငိုင်း', NULL, 'ဒေါ် ကြာနောန်း', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(906, 800, 'ဦး ဟရမ်ထန်', NULL, 'ဒေါ် ရှန်ချင်းဆုန်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(907, 801, 'ဦး ရာလ်ကျုံးလျန်', NULL, 'ဒေါ် ကျန်ဒေါ့ရွှေ', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(908, 802, 'ဦးရွန်ဆွီးဘွဲ', NULL, 'ဒေါ်ဗန်နွမ်ဒိမ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(909, 803, 'ဦးထန်ဘောမ်', NULL, 'ဒေါ်ရွှေကြွယ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(910, 804, 'ဦးဇာမ်ထွန်းလျန်း', NULL, 'ဒေါ်ခုပ်ခန့်နဲမ်း', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(911, 805, 'ဦးအိုက်ထွန်း', NULL, 'ဒေါ်ဖန်ချင်းဆုန်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(912, 806, 'ဦးဗျက်လောမ်ထန်း', NULL, 'ဒေါ်ဟမ်ကိုင်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(913, 807, 'ဦးဟဲလျန်', NULL, 'ဒေါ်ဒေါ့သ်လှေပါရ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(914, 808, 'ဦးချမ်မွန်', NULL, 'ဒေါ်ငွန်လဲင်ဆုန်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(915, 809, 'ဦးကျဲအိုရီယာန်', NULL, 'ဒေါ်လဲင်ကူ', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(916, 810, 'ဦးဟရမ်ဘိခ့်', NULL, 'ဒေါ်ပဲင်တလျား', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(917, 811, 'ဦးဗန်ဆွီး', NULL, 'ဒေါ်နှဲမ်အီယာန်း', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(918, 812, 'ဦးထလာကမ်', NULL, 'ဒေါ်ဗျက်ထာပါရ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(919, 813, 'ဦးပုမ်ကျင်ခိုင်', NULL, 'ဒေါ်နုတီာလ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(920, 814, 'ဦးလိုင်မွှန်', NULL, 'ဒေါ်ပါရ်ဘောရ်နှဲမ်း', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(921, 815, 'ဦးသင်မှုန်', NULL, 'ဒေါ်ဘောရ်ချင်း', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(922, 816, 'ဦးခွါလ်ကပ်', NULL, 'ဒေါ်ခင်နာကြာ', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(923, 817, 'ဦးပေါက်ဇုန်ကျဲအိုမန်', NULL, 'ဒေါ်မေရိရီဆန်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(924, 818, 'ဦးဆွေငွန်ထန်း', NULL, 'ဒေါ်ဒုလဲင်သိန်း', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(925, 819, 'ဦးဘွေကျုံး', NULL, 'ဒေါ်ဗျက်လဲင်တီာလ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(926, 820, 'ဦးထန်တလွဲ', NULL, 'ဒေါ်ဇုန်ကိပ်ထလွဲ', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(927, 821, 'ဦးဖွန်ဟရဲပွမ်', NULL, 'ဒေါ်ငွန်နှိုက်ဒေါင်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(928, 822, 'ဦးတီာလ်လျံကျုံး', NULL, 'ဒေါ်ဆန်ကြွယ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(929, 823, 'ဦးရာလ်လျန်ဟုမ်း', NULL, '‌ဒေါ်ခွဟွေဇိန်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(930, 824, 'ဦးသွမ်ထန်ကျင်', NULL, 'ဒေါ်ဇိန်ကြာပါရ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(931, 825, 'ဦးထန်လျူရ်', NULL, 'ဒေါ်ဗန်ရိုမွေး', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(932, 826, 'ဦးဇိုလျန်ဆန်း', NULL, 'ဒေါ်ရှန်းဒိမ်ပါရ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(933, 827, 'ဦးမန်လှယ်ဆွမ်း', NULL, 'ဒေါ်ရွန်လျန်သုန်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(934, 828, 'ဦးဇဗျက်ထန်း', NULL, 'ဒေါ်ဒေါ့လှေတီာလ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(935, 829, 'ဦးမွှန်ကျုံး', NULL, 'ဒေါ်ငွန်ပဲန်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(936, 830, 'ဦးကျုံဗန်အုပ်', NULL, 'ဒေါ်အေးမြင့်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(937, 831, 'ဦးဟရန်းထန်ကျဲရိ', NULL, 'ဒေါ်ဗန်ဗျက်ထလွဲ', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(938, 832, 'ဦးဇာဟေ', NULL, 'ဒေါ်လီဒီယာ', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(939, 833, 'ဦးဒေါသွမ်ကျဲအို', NULL, 'ဒေါ်ရွှေမဲင်ကြွယ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(940, 834, 'ဦးဆန်မွေး', NULL, 'ဒေါ်ငွန်ကျင်ဆုန်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(941, 835, 'ဦးခေါသင်ဆွမ်း', NULL, 'ဒေါ်ရှမ်းစင်ဟွေး', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(942, 836, 'ဦးဗန်လာလ်ကျဲအို', NULL, 'ဒေါ်ရွှေလဲင်ကြာ', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(943, 837, 'ဦးဆွေးပြိုင်', NULL, 'ဒေါ်နိုင်ကိမ်း', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(944, 838, 'ဦးဇာရှန်း', NULL, 'ဒေါ်ငွန်ဒီး', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(945, 839, 'ဦးဗျက်နောလ်ကျဲအို', NULL, 'ဒေါ်လှောန်ကိပ်ဗဲန်း', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(946, 840, 'ဦးအာလ်ပြောင်း', NULL, 'ဒေါ်ဗျက်ဆုန်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(947, 841, 'ဦးရွှေအုပ်', NULL, 'ဒေါ်ရွှေနှီယာန်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(948, 842, 'ဦးထန်အောင်လိန်း', NULL, '‌ဒေါ်ဗန်နှဲမ်းဆုန်း', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(949, 843, 'ဦးရွှေဘိခ်', NULL, 'ဒေါ်ဟွေနှဲမ်း', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(950, 844, 'ဦးဘွေလျန်ကပ်', NULL, 'ဒေါ်ဖန်ချင်းဆုန်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(951, 845, 'ဦး ခွါကမ်း', NULL, 'ဒေါ် တွန်ပါရ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(952, 846, 'ဦး ဗန်နယ်ထန်း', NULL, 'ဒေါ် တလွန်ကိပ်မွဲ', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(953, 847, 'ဦး တီာလ်ဟရင်းထန်', NULL, 'ဒေါ် နီနီရွှေ', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(954, 848, 'ဦး ဟရန်ဘိခ့်', NULL, 'ဒေါ် နီဇီး', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(955, 849, 'ဦးရှန်းလျန်ကိမ်း', NULL, 'ဒေါ်တီာလ်ကြွဲကြင်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(956, 850, 'ဦးဆူထန်း', NULL, 'ဒေါ်လှယ်ဇဒိမ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(957, 851, 'ဦးတလွန်ကိပ်ထန်း', NULL, 'ဒေါ်ဆဲင်ဒဲလ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(958, 852, 'ဦးတွန်းစံ', NULL, 'ဒေါ်သန်းမြင့်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(959, 853, 'ဦးစောတင်', NULL, 'ဒေါ်မေဆီ', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(960, 854, 'ဦးတွန်နေလိန်း', NULL, 'ဒေါ်ဆုန်လှယ်ပါရ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(961, 855, 'ဦးချန်ဆန်', NULL, 'ဒေါ်လှောန်ဆုန်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(962, 856, 'ဦးရွန်ဆွီးဘွဲ', NULL, 'ဒေါ်ဗန်နွမ်ဒိမ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(963, 857, 'ဦးရွှေအုပ်', NULL, 'ဒေါ်ဗန်နွန်ထာ', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(964, 858, 'ဦးသင်ကုန်', NULL, 'ဒေါ်ထလာကြည်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(965, 859, 'ဦးဟဲလျန်', NULL, 'ဒေါ်ဒေါ့သ်လှေရပ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(966, 860, 'ဦးပဲန်ဘွေ', NULL, 'ဒေါ်ပါရ်ဗန်း', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(967, 861, 'ဦးကြည်ဆွေ', NULL, 'ဒေါ်ခင်အီယန်း', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(968, 862, 'ဦးကျုံးဗန်အုပ်', NULL, 'ဒေါ်အေးမြင့်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(969, 863, 'ဦးအစ္စက', NULL, 'ဒေါ်ဟွေ့တင်း', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(970, 864, 'ဦးတုတ်တလိ', NULL, 'ဒေါ်လှအောင်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(971, 865, 'ဦးထာဏရုံ', NULL, 'ဒေါ်နီဒေါ်နဲ့', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(972, 866, 'ဦးလှငွေ', NULL, 'ဒေါ်ငွန်လှဆုန်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(973, 867, 'ဦးခွါသင်လာလ်', NULL, 'ဒေါ်နီချင်ဒိမ်း', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(974, 868, 'ဦးငွန်အွေ', NULL, 'ဒေါ်ဆုန်အီယာန်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(975, 869, 'ဦးခင်ဟရမ်', NULL, 'ဒေါ်ငွန်လှေးပါရ်', NULL, '-', '2026-01-19 10:35:05', '2026-01-19 10:35:05', NULL, NULL, NULL, NULL, NULL),
(976, 870, 'ဦးမျိုးအောင်နိုင်', NULL, 'ဒေါ်ဖြူဖြူဝင်း', NULL, '-', '2026-01-20 01:55:07', '2026-01-20 01:55:07', NULL, NULL, NULL, NULL, NULL),
(977, 871, 'ဦးအောင်မျိုးထွန်း', NULL, 'ဒေါ်မျိုးမမခိုင်', NULL, '-', '2026-01-20 01:55:07', '2026-01-20 01:55:07', NULL, NULL, NULL, NULL, NULL),
(978, 872, 'ဦးသက်ဆွေဝင်း', NULL, 'ဒေါ်မိုးမိုးမြင့်', NULL, '-', '2026-01-20 01:55:07', '2026-01-20 01:55:07', NULL, NULL, NULL, NULL, NULL),
(979, 873, 'ဦးဇော်ဇော်မြင့်', NULL, 'ဒေါ်ဇင်မာချို', NULL, '-', '2026-01-20 01:55:07', '2026-01-20 01:55:07', NULL, NULL, NULL, NULL, NULL),
(980, 874, 'ဦးခင်မောင်ဆွေ', NULL, 'ဒေါ်ဖြူပြာနွယ်', NULL, '-', '2026-01-20 01:55:07', '2026-01-20 01:55:07', NULL, NULL, NULL, NULL, NULL),
(981, 875, 'ဦးအောင်စိုးသူ', NULL, 'ဒေါ်ဇင်မိုးထွန်း', NULL, '-', '2026-01-20 01:55:07', '2026-01-20 01:55:07', NULL, NULL, NULL, NULL, NULL),
(982, 876, 'ဦးဆန်းလွင်', NULL, 'ဒေါ်သူဇာဝင်း', NULL, '-', '2026-01-20 01:55:07', '2026-01-20 01:55:07', NULL, NULL, NULL, NULL, NULL),
(983, 877, 'ဦးသိန်းဦး', NULL, 'ဒေါ်မိုးငယ်ဦး', NULL, '-', '2026-01-20 01:55:07', '2026-01-20 01:55:07', NULL, NULL, NULL, NULL, NULL),
(984, 878, 'ဦးမင်းခိုင်ဦး', NULL, 'ဒေါ်မျိုးမြင့်နိုင်', NULL, '-', '2026-01-20 01:55:07', '2026-01-20 01:55:07', NULL, NULL, NULL, NULL, NULL),
(985, 879, 'ဦးအောင်ထွန်းလေး', NULL, 'ဒေါ်ဥမ္မာဌေး', NULL, '-', '2026-01-20 01:55:07', '2026-01-20 01:55:07', NULL, NULL, NULL, NULL, NULL),
(986, 880, 'ဦးချိုလွင်', NULL, 'ဒေါ်မော်လီဝင်း', NULL, '-', '2026-01-20 01:55:07', '2026-01-20 01:55:07', NULL, NULL, NULL, NULL, NULL),
(987, 881, 'ဦးဇင်မင်းထက်', NULL, 'ဒေါ်နီနီအောင်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(988, 882, 'ဦးစိုးဝင်း', NULL, 'ဒေါ်ဝင်းတင်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(989, 883, 'ဦးထွန်းမင်းထိုက်', NULL, 'ဒေါ်တင်တင်ဆွေ', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(990, 884, 'ဦးညိမ်းမြင့်', NULL, 'ဒေါ်မြင့်ခိုင်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(991, 885, 'ဦးအောင်ကျော်လွင်', NULL, 'ဒေါ်စန်းစန်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(992, 886, 'ဦးန်ုင်ဝင်းသန့်', NULL, 'ဒေါ်အေးအေးနွယ်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(993, 887, 'ဦးပြည့်စုံဦး', NULL, 'ဒေါ်စန္ဒာဝင်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(994, 888, 'ဦးထက်ထက်အောင်', NULL, 'ဒေါ်ယဉ်ယဉ်ထွန်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(995, 889, 'ဦးဇော်မင်းဌေး', NULL, 'ဒေါ်ဝါဝါရွှေ', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(996, 890, 'ဦးဆယ်မောင်', NULL, 'ဒေါ်လှလှဝင်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(997, 891, 'ဦးဇော်မြင့်သန်း', NULL, 'ဒေါ်စန္ဒာအေး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(998, 892, 'ဦးစိုးသန်း', NULL, 'ဒေါ်ဇင်မာဆင့်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(999, 893, 'ဦးဝင်းအောင်', NULL, 'ဒေါ်ရီရီသင်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1000, 894, 'ဦးအောင်ကျော်မင်း', NULL, 'ဒေါ်ရီမြင့်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1001, 895, 'ဦးတိုးစိန်', NULL, 'ဒေါ်ဇင်မာမြင့်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1002, 896, 'ဦးမင်းအောင်စန်း', NULL, 'ဒေါ်သန်းနုဆွေ', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1003, 897, 'ဦးကျော်ရှိ', NULL, 'ဒေါ်အေးခိုင်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1004, 898, 'ဦးမျိုးမြင့်ကြူ', NULL, 'ဒေါ်ဆွေဆွေလင်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1005, 899, 'ဦးဆန်းမင်း', NULL, 'ဒေါ်ကြည်ဦး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1006, 900, 'ဦးမျိုးဇော်ဝင်း', NULL, 'ဒေါ်နီနီဝင်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1007, 901, 'ဦးခင်မောင်ထွန်း', NULL, 'ဒေါ်မြင့်မြင့်ရီ', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1008, 902, 'ဦးဆယ်ဦး', NULL, 'ဒေါ်ခင်ထားစော', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1009, 903, 'ဦးသန့်ဇင်', NULL, 'ဒေါ်ဝင်းဝင်းမော်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1010, 904, 'ဦးအောင်နေဝင်း', NULL, 'ဒေါ်ချောစုမော်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1011, 905, 'ဦးဇော်လင်းထွန်း', NULL, 'ဒေါ်မြင့်မြင့်သိန်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1012, 906, 'ဦးမျိုးဇော်', NULL, 'ဒေါ်အေးမြတ်နွယ်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1013, 907, 'ဦးလူမင်းထွန်း', NULL, 'ဒေါ်ဇင်မာဇော်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1014, 908, 'ဦးမိုးခိုင်', NULL, 'ဒေါ်ခင်မာလွင်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1015, 909, 'ဦးဇော်ငွေ', NULL, 'ဒေါ်မာမာအေး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1016, 910, 'ဦးထွန်းထွန်းဦး', NULL, 'ဒေါ်မိမိအေး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1017, 911, 'ဦးအောင်ဆန်းဦး', NULL, 'ဒေါ်ခင်မာမြင့်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1018, 912, 'ဦးဝင်းနိုင်', NULL, 'ဒေါ်အေးအေးသင်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1019, 913, 'ဦးလင်းလင်းနိုင်', NULL, 'ဒေါ်နုနုအေး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1020, 914, 'ဦးထွန်းကျော်', NULL, 'ဒေါ်ဝင်းဝင်းအေး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1021, 915, 'ဦးမင်းဆွေငြိမ်း', NULL, 'ဒေါ်ဝင်းမြင့်ဌေး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1022, 916, 'ဦးထွန်းအောင်', NULL, 'ဒေါ်လှလှ', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1023, 917, 'ဦးဝေလွင်ဦး', NULL, 'ဒေါ်သက်သက်မွန်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1024, 918, 'ဦးသိန်းထွန်း', NULL, 'ဒေါ်နွယ်နီအေး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1025, 919, 'ဦးလှတိုး', NULL, 'ဒေါ်သန္တာဝင်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1026, 920, 'ဦးအောင်မိုး', NULL, 'ဒေါ်သက်သက်အောင်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1027, 921, 'ဦးစောဝင်း', NULL, 'ဒေါ်တင်တင်ထွေး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1028, 922, 'ဦးစိုးမြင့်ဝင်း', NULL, 'ဒေါ်နှင်းနှင်းနွယ်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1029, 923, 'ဦးသန်းဇော်ဦး', NULL, 'ဒေါ်လေးသွယ်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1030, 924, 'ဦးမြင့်ထူး', NULL, 'ဒေါ်စက်ထွေး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1031, 925, 'ဦးရွှေမန်း', NULL, 'ဒေါ်ရွှေဘောရ်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1032, 926, 'ဦးဖြိုးမင်းဦး', NULL, 'ဒေါ်မြတ်မြတ်လှိုင်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1033, 927, 'ဦးသန်းထွန်းအောင်', NULL, 'ဒေါ်ဖြူဖြူဝင်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1034, 928, 'ဦးသန့်ဇင်ဝင်း', NULL, 'ဒေါ်ဝါဝါတင်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1035, 929, 'ဦးဝင်းဗိုလ်', NULL, 'ဒေါ်ဌေးဌေးဝင်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1036, 930, 'ဦးကျော်ဝေ', NULL, 'ဒေါ်စန်းမြင့်ဌေး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1037, 931, 'ဦးဝင်းကျော်', NULL, 'ဒေါ်ရီရီမြင့်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1038, 932, 'ဦးဆန်းမျိုးထွန်း', NULL, 'ဒေါ်ခင်မော်အေး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1039, 933, 'ဦးထွန်းကျော်', NULL, 'ဒေါ်ဇော်ဇော်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1040, 934, 'ဦးအောင်သင်း', NULL, 'ဒေါ်အေးမူ', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1041, 935, 'ဦးသူရိန်မင်း', NULL, 'ဒေါ်အေးအေးခင်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1042, 936, 'ဦးစိုးဝင်း', NULL, 'ဒေါ်ဝင်းတင်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1043, 937, 'ဦးကျော်ဇင်ထွန်း', NULL, 'ဒေါ်ချိုဝင်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1044, 938, 'ဦးကျော်မင်းဦး', NULL, 'ဒေါ်လဲ့လဲ့နွယ်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1045, 939, 'ဦးခင်မောင်ဆွေ', NULL, 'ဒေါ်လုံးစိန်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1046, 940, 'ဦးအောင်မင်းသန့်', NULL, 'ဒေါ်မိနွယ်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1047, 941, 'ဦးမောင်လှိုင်', NULL, 'ဒေါ်လေးလေးမြင့်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1048, 942, 'ဦးညွန့်ဇော်', NULL, 'ဒေါ်ခိုင်စန်းဦး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1049, 943, 'ဦးအောင်နိုင်ဝင်း', NULL, 'ဒေါ်ပိုရင်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1050, 944, 'ဦးဝင်းဦးနိုင်', NULL, 'ဒေါ်ဌေးမာနွယ်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1051, 945, 'ဦးအောင်သင်း', NULL, 'ဒေါ်အေးမူ', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1052, 946, 'ဦးစန်းကျော်ဝင်း', NULL, 'ဒေါ်ဌေးဌေး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1053, 947, 'ဦးထွန်းအောင်', NULL, 'ဒေါ်ခင်မြင့်ဌေး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1054, 948, 'ဦးဆန်းနိုင်', NULL, 'ဒေါ်တူးတူး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1055, 949, 'ဦးစိုးနိုင်', NULL, 'ဒေါ်ခင်စိုး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1056, 950, 'ဦးဖေသန်း', NULL, 'ဒေါ်မိုးမိုးလွင်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1057, 951, 'ဦးညိုမြင့်', NULL, 'ဒေါ်စန်းမြင့်ကြည်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1058, 952, 'ဦးမောင်လွင်', NULL, 'ဒေါ်ကျော့ကျော့ခိုင်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1059, 953, 'ဦးဝင်းအောင်', NULL, 'ဒေါ်မြခင်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1060, 954, 'ဦးတင်မောင်ဝင်း', NULL, 'ဒေါ်နှင်းကြည်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1061, 955, 'ဦးသွယ်', NULL, 'ဒေါ်လှဝေ', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1062, 956, 'ဦးသန်းမြတ်စိုး', NULL, 'ဒေါ်မိုးဥမ္မာအောင်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1063, 957, 'ဦးသန်းမြတ်စိုး', NULL, 'ဒေါ်မိုးဥမ္မာအောင်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1064, 958, 'ဦးဝင်းသန့်နိုင်', NULL, 'ဒေါ်သီတာအေး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1066, 960, 'ဦးအေးကို', NULL, 'ဒေါ်နှင်းမြ', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1067, 961, 'ဦးအောင်ဝင်း', NULL, 'ဒေါ်အေးမင်းမင်းသက်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1068, 962, 'ဦးဘိုဘိုအောင်', NULL, 'ဒေါ်နွဲ့နွဲ့ဝင်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1069, 963, 'ဦးအေင်မြင့်ဝင်း', NULL, 'ဒေါ်ခင်စန်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1071, 965, 'ဦးဝဏ္ဏဇော်', NULL, 'ဒေါ်မိုးမိုးခိုင်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1072, 966, 'ဦးဇော်နိုင်ဦး', NULL, 'ဒေါ်ဟေမာဝင်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1073, 967, 'ဦးဝင်းအောင်', NULL, 'ဒေါ်တင်မာအေး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1074, 968, 'ဦးသိန်းဌေး', NULL, 'ဒေါ်မြိုင်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1075, 969, 'ဦးဇာနည်မောင်', NULL, 'ဒေါ်စန္ဒာဝင်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1076, 970, 'ဦးမြင့်ဝင်း', NULL, 'ဒေါ်ဌေးမြင့်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1077, 971, 'ဦးမျိုးမင်းဦး', NULL, 'ဒေါ်ခင်စန်းဝင်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1078, 972, 'ဦးကျော်ကျော်ဝင်း', NULL, 'ဒေါ်ခင်နှင်းရီ', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1079, 973, 'ဦးကျော်ဝင်း', NULL, 'ဒေါ်လှလှဝင်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1080, 974, 'ဦးဝင်း', NULL, 'ဒေါ်အေးသင်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1081, 975, 'ဦးဝင်းလှိုင်', NULL, 'ဒေါ်သန်းမြင့်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1082, 976, 'ဦးထွန်းနိုင်', NULL, 'ဒေါ်သင်းအိဝင်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1083, 977, 'ဦးအောင်ကိုလတ်', NULL, 'ဒေါ်သီတာ', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1084, 978, 'ဦးအေးမြတ်', NULL, 'ဒေါ်မိုးစန္ဒာ', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1085, 979, 'ဦးဇော်လင်းထိုက်', NULL, 'ဒေါ်အိပုံ', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1086, 980, 'ဦးသိန်းဦး', NULL, 'ဒေါ်သီတာထွန်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1087, 981, 'ဦးမျိုးကျော်ထွန်း', NULL, 'ဒေါ်အေးအေးဆွေ', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1088, 982, 'ဦးတင်ထွန်း', NULL, 'ဒေါ်မာဝင်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1089, 983, 'ဦးတင်မြင့်', NULL, 'ဒေါ်စန်းစန်းဝင်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1090, 984, 'ဦးဇော်ဝင်း', NULL, 'ဒေါ်စိုးစိုး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1091, 985, 'ဦးမြသန်းနိုင်', NULL, 'ဒေါ်မြင့်မြင့်စိုး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1092, 986, 'ဦးချစ်ဦး', NULL, 'ဒေါ်ပိုင်ဌေး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1093, 987, 'ဦးမျိုးမြင့်သန်း', NULL, 'ဒေါ်ဥမ္မာ', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1094, 988, 'ဦးတင်ဇော်ဝင်း', NULL, 'ဒေါ်ဌေးမြင့်ဝင်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1095, 989, 'ဦးအေးသွင်', NULL, 'ဒေါ်အေးစန်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1096, 990, 'ဦးထိန်ဝင်း', NULL, 'ဒေါ်ဌေးဌေးဦး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1097, 991, 'ဦးသိန်းငွေ', NULL, 'ဒေါ်သင်းသင်းခိုင်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1098, 992, 'ဦးလင်းကြည်', NULL, 'ဒေါ်အေးအေးသင်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1099, 993, 'ဦးမြင့်နိုင်', NULL, 'ဒေါ်နိုင်နိုင်မော်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1100, 994, 'ဦးကျော်မြင့်', NULL, 'ဒေါ်ခင်မာအေး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1101, 995, 'ဦးမြို့မောင်', NULL, 'ဒေါ်ဝင်းသန်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1102, 996, 'ဦးမျိုးတင့်', NULL, 'ဒေါ်မော်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1103, 997, 'ဦးစိုးမိုးရွှေ', NULL, 'ဒေါ်သန်းသန်းထွေး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1104, 998, 'ဦးဇလှယ်ကပ်', NULL, 'ဒေါ်ဘွဲ့ရမ်ဆုန်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1105, 999, 'ဦးထန်ထန်ထွန်', NULL, 'ဒေါ်ကျင်ငိုက်လွန်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1106, 1000, 'ဦးဟောက်လျန်ခွါလ်', NULL, 'ဒေါ်ကျိန်လမ့်ဝုန်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1107, 1001, 'ဦးဒါးလ်ဇလျန်', NULL, 'ဒေါ်လွန်းဆန်းကျိန်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1108, 1002, 'ဦးကမ့်ခန်ခွါလ်', NULL, 'ဒေါ်ဇမ်းရှင့်နဲမ်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1109, 1003, 'ဦးခင်မောင်ထွန်း', NULL, 'ဒေါ်မိုးမိုး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1110, 1004, 'ဦးသန်ကိုဦး', NULL, 'ဒေါ်ပပလွင်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1111, 1005, 'ဦးပီလ်ကျုံး', NULL, 'ဒေါ်ဆန်းကိမ်မွှေး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1112, 1006, 'ဦးဟွမ်ပြောင်း', NULL, 'ဒေါ်ဇဒိန်းတီမ်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1113, 1007, 'ဦးနိုးဆန်ထန်', NULL, 'ဒေါ်ဗန်ရွတ်သျှန်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1114, 1008, 'ဦးငင်းဗား လမ်', NULL, 'ဒေါ်ကျိန် ငိုက် လျန်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1115, 1009, 'ဦး ‌ေ ဟာင်လျန်ပြန်း', NULL, 'ဒေါ် ထျန်နဲမ်ဆုန်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1116, 1010, 'ဦး ဇန်နယ်ဆွမ်း', NULL, 'ဒေါ်ဘွဲ ့ ထျန်သိန်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1117, 1011, 'ဦး လား ဒန်းလို', NULL, 'ဒေါ်လာလ်အဲင်ဗဲလ်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1118, 1012, 'ဦး လာလ်ချန်းဒမ်း', NULL, 'ဒေါ်လာဘီဇီအဲင်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1119, 1013, 'ဦး ဆွင်းငိုက်လျန်း', NULL, 'ဒေါ်ဒင် ့ ကို ကျိမ်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1120, 1014, 'ဦး ကျင် ဇ ဟန်', NULL, 'ဒေါ်‌ေ ညာင်ဇမ်ကျိန်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1121, 1015, 'ဦး ကျင် ဆောမ်း ခမ်', NULL, 'ဒေါ် အွဲ ဒိတ် ကိမ်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1122, 1016, 'ဦးလားနွန်‌ေ မာယာ', NULL, 'ဒေါ်လားဟရက်သီးယီး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1123, 1017, 'ဦးလားတ‌ေ ပွးယာ', NULL, 'ဒေါ်ဗန်လားရှပ်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1124, 1018, 'ဦး ကျုံး လုံး', NULL, 'ဒေါ်ညီဒွန်လွန်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1125, 1019, 'ဦး တင် အောင် လင်း', NULL, 'ဒေါ် စော မာ လာ', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1126, 1020, 'ဦးလားလူသာ', NULL, 'ဒေါ်လားရမ်ရွတ်အီး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1127, 1021, 'ဦးလားဖဲလဲလာ', NULL, 'ဒေါ်မှိန်းထန်မော်အီး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1128, 1022, 'ဦးဇားလော်မာ', NULL, 'ဒေါ်လောမ်ကိမ်အီး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1129, 1023, 'ဦးသန်းထန်းခူးမာ', NULL, 'ဒေါ်‌ေ ကျာင်ဒိတ်ဝုန်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1130, 1024, 'ဦး ဟရန်နောင်ထန်', NULL, 'ဒေါ် ရင့်နိတ်တလွဲ', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1131, 1025, 'ဦး ထန်ကျဲမ်း', NULL, 'ဒေါ် ခေါန်နဲမ်မွဲ', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1132, 1026, 'ဦး လင်းဆွေ', NULL, 'ဒေါ် ကျော်မေသန်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1133, 1027, 'ဦး ထွန်းဦး', NULL, 'ဒေါ် ညောင်ဆွန်းကျိန်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1134, 1028, 'ဦး ဝင်းဇော်ဦး', NULL, 'ဒေါ် လဲ့လဲ့သင်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1135, 1029, 'ဦး လားရမ်းငှကာ', NULL, 'ဒေါ် ဇိုးထန်သွားငီး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1136, 1030, 'ဦး အောင်ချိန်', NULL, 'ဒေါ် သန်းသန်းအေး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1137, 1031, 'ဦး ညီညီထွန်း', NULL, 'ဒေါ် ခင်မိမိလွင်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1138, 1032, 'ဦး ကျုံးလျံမွန်း', NULL, 'ဒေါ် စောနှောင်ကျွဲ', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1139, 1033, 'ဦးအောင်ကိုလင်း', NULL, '‌ဒေါ်တင်ဇာဦး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1140, 1034, 'ဦးလင်းအောင်', NULL, 'ဒေါ်နန္ဒာထွေး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL);
INSERT INTO `student_parent_infos` (`id`, `student_id`, `father_name`, `father_phone`, `mother_name`, `mother_phone`, `parent_address`, `created_at`, `updated_at`, `nrc_father`, `nrc_mother`, `father_occupation`, `mother_occupation`, `parent_address2`) VALUES
(1141, 1035, 'ဦးလွင်ဦး', NULL, 'ဒေါ်ခိုင်ခိုင်စိုး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1142, 1036, 'ဦးပုန်ခန့်တွန့်', NULL, 'ဒေါ်ကျိန်လမ့်ဟွဲ', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1143, 1037, 'ဦးခုပ်မန်', NULL, 'ဒေါ်နွမ်းဒိမ့်မန်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1144, 1038, 'ဦးဒါလ်းရှန်းဟုန်', NULL, 'ဒေါ်ကျိန်လော့နွမ်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1145, 1039, 'ဦးမင်းထွဋ်', NULL, 'ဒေါ်ဖြူဖြူဆွေ', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1146, 1040, 'ဦးအောင်နိုင်ထွန်း', NULL, 'ဒေါ်မာမာဆွေ', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1147, 1041, 'ဦးညီစိုး', NULL, 'ဒေါ်ဇာဇာ', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1148, 1042, 'ဦးအောင်ချိုမင်း', NULL, 'ဒေါ်စိုးစိုး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1149, 1043, 'ဦးဟာယော', NULL, 'ဒေါ်ရှိန်းငှိန်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1150, 1044, 'ဦးလားလော်မာ', NULL, 'ဒေါ်ကောရမ်းထန်းငီး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1151, 1045, 'ဦးဉာဏ်ထွန်း', NULL, 'ဒေါ်ထွိုင်ဇာမွေး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1152, 1046, 'ဦးကျော်ဝင်း', NULL, 'ဒေါ်မိုးမိုး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1153, 1047, 'ဦးဖေသန်း', NULL, 'ဒေါ်စိန်ဝင်းကြည်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1154, 1048, 'ဦးဆဲန်းလွယ်', NULL, 'ဒေါ်ဒါလ်နိုင်သိန်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1155, 1049, 'ဦးကပ်လျန်ဟရမ်', NULL, 'ဒေါ်သော့နယ်မွဲ', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1156, 1050, 'ဦးပါဆန်း', NULL, 'ဒေါ်ထန်းလဲမ်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1157, 1051, 'ဦးခင်မောင်လွင်', NULL, 'ဒေါ်သင်းထွေး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1158, 1052, 'ဦးတင်ဦး', NULL, 'ဒေါ်နှင်းစံပယ်ခိုင်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1159, 1053, 'ဦးဆွမ်လျန်ထန်း', NULL, 'ဒေါ်ဂင်ရှမ်းဟွန်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1160, 1054, 'ဦး ဇော်ဝင်းနိုင်', NULL, 'ဒေါ်စန်းစန်းဦး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1161, 1055, 'ဦး ဇိုင် ရင်း ထန်ငါး', NULL, 'ဒေါ်ဇူဒင် ‌ေ မာရီး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1162, 1056, 'ဦး ထရွယ်ဒိန်', NULL, 'ဒေါ်နီးဇင်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1163, 1057, 'ဦး လား ဗန် ထောင်းဒမ်', NULL, 'ဒေါ်မားလ်‌ဆော်လ်ပါရ်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1164, 1058, 'ဦး အောင် ေ ကျာ် ‌ေ ကျာ်', NULL, 'ဒေါ်လှ ဆန်း ကြွယ်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1165, 1059, 'ဦး ရဲဝင်း', NULL, 'ဒေါ်ထားထား ဝေ', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1166, 1060, 'ဦးနိုင်လင်း', NULL, 'ဒေါ်လားရင် ့ဇွာအီး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1167, 1061, 'ဦး‌ေ ရွှရ', NULL, 'ဒေါ်ဇင် ့လမ် ့ကျိန်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1168, 1062, 'ဦးစန်းပိုင်', NULL, 'ဒေါ်နှင်းသဲ', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1169, 1063, 'ဦး‌စောထွန်းနိုင်', NULL, 'ဒေါ်သီသီဦး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1170, 1064, 'ဦး‌အောင်နိုင်ဦး', NULL, 'ဒေါ်နွယ်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1171, 1065, 'ဦး‌ဇော်မင်းနိုင်', NULL, 'ဒေါ်သဲစုဇွန်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1172, 1066, 'ဦးတွန်ကျုံးနု', NULL, 'ဒေါ်အယ်လီဇဘက်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1173, 1067, 'ဦးဟွာ\'ကူးငါ', NULL, 'ဒေါ်လားရင် ့အဲ ငီး', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1174, 1068, 'ဦး ထန်ခိုခိုင်', NULL, 'ဒေါ် ဗာနိက်လိန်', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1175, 1069, 'ဦး ဟောင်းခိုလင်', NULL, 'ဒေါ် ဘုန်နိတ်ကိမ်း', NULL, '-', '2026-01-20 01:55:08', '2026-01-20 01:55:08', NULL, NULL, NULL, NULL, NULL),
(1176, 1070, 'ဦး ဆန်းခင်ဘွဲ', NULL, 'ဒေါ် လာလ်းနိုင်ကိမ်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1177, 1071, 'ဦး ဆဲမ်ဇတွာလ်', NULL, 'ဒေါ် ဆိုင်ဇမ်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1178, 1072, 'ဦး နောလ်မန်း', NULL, 'ဒေါ် ဗန်ဆွေးရှင်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1179, 1073, 'ဦး ဟရန်ဆွမ်း', NULL, 'ဒေါ် လျော်တွဲ', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1180, 1074, 'ဦး ဟဲလ်ဇငမ်', NULL, 'ဒေါ် လှိန်ဗား', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1181, 1075, 'ဦး စောလျန်ထန်း', NULL, 'ဒေါ် ကျောနွမ်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1182, 1076, 'ဦးသန့်ဇင်အေး', NULL, 'ဒေါ်နိန်ဟောက်ညောင်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1183, 1077, 'ဦးရဲထွန်းလေး', NULL, 'ဒေါ်မာမာဝင်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1184, 1078, 'ဦးဆွေလင်း', NULL, 'ဒေါ်သင်းသင်းအောင်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1185, 1079, 'ဦးအေးလွင်', NULL, 'ဒေါ်စိုးစိုး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1186, 1080, 'ဦးစိန်ဖေ', NULL, 'ဒေါ်စန်းစန်းဌေး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1187, 1081, 'ဦးဝင်းလွင်', NULL, 'ဒေါ်နုစိန်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1188, 1082, 'ဦးတင်မောင်ဌေး', NULL, 'ဒေါ်မိုးမိုး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1189, 1083, 'ဦးဇော်မင်းဌေး', NULL, 'ဒေါ်သန္တာမိုး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1190, 1084, 'ဦးအောင်မြင့်ဦး', NULL, 'ဒေါ်ဆွေဆွေဝင်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1191, 1085, 'ဦးအောင်ဆန်းလင်း', NULL, 'ဒေါ်ခင်သန္တာ', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1192, 1086, 'ဦးအောင်မြင့်ဆွေ', NULL, 'ဒေါ်ချောစု', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1193, 1087, 'ဦးရဲထွဋ်', NULL, 'ဒေါ်ခင်သီတာဝင်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1194, 1088, 'ဦးမြင့်လွင်', NULL, 'ဒေါ်နွဲ့ကြည်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1195, 1089, 'ဦးကြည်နိုင်မင်း', NULL, 'ဒေါ်ခင်သန်းရွှေ', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1196, 1090, 'ဦးကစ္စနား', NULL, 'ဒေါ်စီနားမာယာ', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1197, 1091, 'ဦစိန်ခန့်ကျင်', NULL, 'ဒေါ်ဇမ်ငိုက်လွန်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1198, 1092, 'ဦးတင်မောင်ဝင်း', NULL, 'ဒေါ်မညို', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1199, 1093, 'ဦးအောင်ကျော်မိုး', NULL, 'ဒေါ်ညိုညို', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1200, 1094, 'ဦးလွင်လွင်ဦး', NULL, 'ဒေါ်သီတာထွေး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1201, 1095, 'ဦးဖိုးအေး', NULL, 'ဒေါ်ဝင်းဌေး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1202, 1096, 'ဦးသိန်းလွင်', NULL, 'ဒေါ်အေးအေးမာ', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1203, 1097, 'ဦးအောင်ဖြိုးဝေ', NULL, 'ဒေါ်ဝါဝါမြင့်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1204, 1098, 'ဦးမင်းမင်းလေး', NULL, 'ဒေါ်ခင်ဌေးဆွေ', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1205, 1099, 'ဦးကျော်ဆန်း', NULL, 'ဒေါ်ဌေးမာ', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1206, 1100, 'ဦးနေလင်းဦး', NULL, 'ဒေါ်မူမူစန်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1207, 1101, 'ဦးအာလ်ထောင်း', NULL, 'ဒေါ်ဆွမ်းလဲင်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1208, 1102, 'ဦးလာလ်လိန်ထျဲန်း', NULL, 'ဒေါ်လွန်ဇမ်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1209, 1103, 'ဦးနိုးလှယ်ခွဲ', NULL, 'ဒေါ်ကွဲဇာလဲန်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1210, 1104, 'ဦးကျင်ကန်တန်', NULL, 'ဒေါ်ဒွန်လွန်ကျိန်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1211, 1105, 'ဦးကျင့်ရှမ်းမွန်', NULL, 'ဒေါ်ကျိန်ဇဒွန်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1212, 1106, 'ဦးရွန် လှယ်ဆန်း', NULL, 'ဒေါ် ဗန် ဆွီး ပါ  ရ်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1213, 1107, 'ဦး တီလ်သင်မန်း', NULL, 'ဒေါ် တင်ကြွယ်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1214, 1108, 'ဦး ထောင်းစင် သိုင်း', NULL, 'ဒေါ်ကျိန်ရှင့်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1215, 1109, 'ဦး ဖိုးခွား', NULL, 'ဒေါ် ‌ညောင်ဒိတ်လွန်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1216, 1110, 'ဦး မျိုး မင်း ထွန်း', NULL, 'ဒေါ် ဖြူဖြူ အေး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1217, 1111, 'ဦး ကို ကို ထွန်း', NULL, 'ဒေါ်သန္တာ ခိုင်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1218, 1112, 'ဦး စိုးမြင့်', NULL, 'ဒေါ် စန္ဒဝင်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1219, 1113, 'ဦး ကမ်းပုမ်ခိုင်', NULL, 'ဒေါ် နွမ်းငိုက်လျန်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1220, 1114, 'ဦး ဟောင်းခိုလင်', NULL, 'ဒေါ် ဘုန်နိတ်ကိမ်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1221, 1115, 'ဦး ရုန်းဘိတ်', NULL, 'ဒေါ် သူဇာမြင့်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1222, 1116, 'ဦး ထန်ဆွန်မန်း', NULL, 'ဒေါ် ခမ်ဒိတ်လျန်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1223, 1117, 'ဦး ကျင့်ဂင့်ထန်', NULL, 'ဒေါ်မန်းအင်းဝုန်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1224, 1118, 'ဦး မောင်ဝင်း', NULL, 'ဒေါ် လာလ်ဆန်မွေး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1225, 1119, 'ဦး‌အောင်‌ေ ကျာ်ထွန်း', NULL, 'ဒေါ် ‌လားထန်ပွီးရီး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1226, 1120, 'ဦးကျော်သိန်း', NULL, 'ဒေါ်အေးအေးအောင်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1227, 1121, 'ဦးဆန်းညွန့်', NULL, 'ဒေါ်ခင်စန္ဒာဦး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1228, 1122, 'ဦးလျံဘိတ်ထန်း', NULL, 'ဒေါ်အေလဲန်ပါရ်မွေး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1229, 1123, 'ဦးဆွေမြင့်', NULL, 'ဒေါ်ခင်မျိုးနွယ်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1230, 1124, 'ဦးဘိုမောင်ညွန့်', NULL, 'ဒေါ်မြင့်မြင့်မော်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1231, 1125, 'ဦးရန်ဝင်းမြတ်', NULL, 'ဒေါ်နေဇာခြည်ထွန်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1232, 1126, 'ဦးသန်းဇော်ဦး', NULL, 'ဒေါ်ထွေးထွေးဝင်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1233, 1127, 'ဦးသန်းထွန်း', NULL, 'ဒေါ်မာမာပြုံး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1234, 1128, 'ဦးဒါလ်းရှင့်ဝုန်', NULL, 'ဒေါ်ကျိန်လော့နွမ်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1235, 1129, 'ဦးကမ်းခုပ်', NULL, 'ဒေါ်လန်ဆွန်းကျိန်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1236, 1130, 'ဦးဒိုင်ဇာမာန်', NULL, 'ဒေါ်ဇမ်ဂုတ်ကျိန်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1237, 1131, 'ဦးဇေယျာ', NULL, 'ဒေါ်စန်းစန်းယု', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1238, 1132, 'ဦးဌေးနိုင်', NULL, 'ဒေါ်ဝိုင်းရှင်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1239, 1133, 'ဦးသိန်းဇော်ဌေး', NULL, 'ဒေါ်ခင်နွယ်ဦး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1240, 1134, 'ဦးရွန်လျံထန်း', NULL, 'ဒေါ်ကျုံးနိမ်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1241, 1135, 'ဦးမိုးဆွေ', NULL, 'ဒေါ်သန်းသန်းနွယ်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1242, 1136, 'ဦးထန်ခန့်တွာင်', NULL, 'ဒေါ်ကျိန်ပုန်ဟုန်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1243, 1137, 'ဦးဟရန် လျံမန်း', NULL, 'ဒေါ်‌ထောင်းကျင် သလဲမ်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1244, 1138, 'ဦးထွန် ကပ်', NULL, 'ဒေါ်ကိပ်နိုင်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1245, 1139, 'ဦး ကျော်ကျော်နိုင်', NULL, 'ဒေါ်တင်ခိုဝ', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1246, 1140, 'ဦးရမ်းလျံနာ', NULL, 'ဒေါ်ရွန်းလှူပွီး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1247, 1141, 'ဦး ပေါင်ဆောမ်ထိန်', NULL, 'ဒေါ် ဇမ်ခေါမ်းကျင်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1248, 1142, 'ဦး ဇိုးနွံမောယာ', NULL, 'ဒေါ် နှင်းဖြူဖြူ', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1249, 1143, 'ဦး အိစရဲလာ', NULL, 'ဒေါ် ဇင်းသဲ', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1250, 1144, 'ဦး ဒိုခေါလျန်', NULL, 'ဒေါ် ဆိုင်နီယမ်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1251, 1145, 'ဦး ထောင်းထန့်သွောင်', NULL, 'ဒေါ် မန်းကိုက်ညောင်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1252, 1146, 'ဦး ဆဲမ်ဇတွာလ်', NULL, 'ဒေါ် ဆိုင်ဇမ်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1253, 1147, 'ဦး ဝင်းမင်းဟိန်း', NULL, 'ဒေါ် သန်းသန်းဌေး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1254, 1148, 'ဦး ကျော်နိုင်ဝင်း', NULL, 'ဒေါ် ဆွေဇင်အေး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1255, 1149, 'ဦး ညီညီအေး', NULL, 'ဒေါ် မြမြထွေး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1256, 1150, 'ဦး အယ်ဇော်ရိန်', NULL, 'ဒေါ် လမ်းခိုနိတ်ကိမ်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1257, 1151, 'ဦး အယ်ဇော်ရိန်', NULL, 'ဒေါ် လမ်းခိုနိတ်ကိမ်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1258, 1152, 'ဦး ဒါလ်ရှင်းကမ်', NULL, 'ဒေါ် ကျိန်လော့မန်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1259, 1153, 'ဦး လာထန်ပွီးအာ', NULL, 'ဒေါ် လာလ်ကျောမောရီး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1260, 1154, 'ဦး ကီလ်ကျဲမ်', NULL, 'ဒေါ် ဒုထလျာ', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1261, 1155, 'ဦး ရုန်းဘိခ်', NULL, 'ဒေါ် သူဇာမြင့်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1262, 1156, 'ဦး မာမာ', NULL, 'ဒေါ် မေခ', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1263, 1157, 'ဦး ကမ်းပုမ်ခိုင်', NULL, 'ဒေါ် နွမ်းငိုက်လျန်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1264, 1158, 'ဦး ငမ်မင့်လျန်', NULL, 'ဒေါ် ဟွေနိတ်လှိန်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1265, 1159, 'ဦး အောင်ဝင်း', NULL, 'ဒေါ် သင်းသင်းဆွေ', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1266, 1160, 'ဦး အွန်ကျုံးနုံ', NULL, 'ဒေါ် လွန်ဇခိမ်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1267, 1161, 'ဦး ဂင်ခန့်ထန်း', NULL, 'ဒေါ် ဒွန်နိတ်ကျင်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1268, 1162, 'ဦး ဟန်နောန်ထန်', NULL, 'ဒေါ် ရင့်နိတ်တလွဲ', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1269, 1163, 'ဦး စန်းယု', NULL, 'ဒေါ် သောကိမ်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1270, 1164, 'ဦးမျိုးသန့်အောင်', NULL, 'ဒေါ်နီနီစိုး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1271, 1165, 'ဦးအောင်ဇော်လင်း', NULL, 'ဒေါ်ခင်ထွေး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1273, 1167, 'ဦးသန့်ဇင်ထွန်း', NULL, 'ဒေါ်ခင်မာကြည်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1274, 1168, 'ဦးကျော်ဆန်းဝင်း', NULL, 'ဒေါ်တင်မိုးသူ', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1275, 1169, 'ဦးအောင်သန်းဝင်း', NULL, 'ဒေါ်တင်မာဌေး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1276, 1170, 'ဦးဌေးမောင်', NULL, 'ဒေါ်ငွေရီ', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1277, 1171, 'ဦးမောင်စိုး', NULL, 'ဒေါ်နုနုဝင်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1278, 1172, 'ဦးထွန်းနိုင်', NULL, 'ဒေါ်သင်းသင်းစိုး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1279, 1173, 'ဦးဇော်မျိုးထွန်း', NULL, 'ဒေါ်ချိုဇင်ထွေး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1280, 1174, 'ဦးစိုးဝင်း', NULL, 'ဒေါ်နွဲ့ရီ', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1281, 1175, 'ဦးအောင်မြတ်လှ', NULL, 'ဒေါ်သေးသေး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1282, 1176, 'ဦးတင်ထွန်း', NULL, 'ဒေါ်ချိုချိုလင်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1283, 1177, 'ဦးငြိမ်းမင်းထိုက်', NULL, 'ဒေါ်ခင်မာဝင်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1284, 1178, 'ဦးစိုးသူ', NULL, 'ဒေါ်ခိုင်ခိုင်ဦး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1285, 1179, 'ဦးမြင့်ဆွေ', NULL, 'ဒေါ်ဝင်းမြင့်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1286, 1180, 'ဦးကပ်လျန်ထန်', NULL, 'ဒေါ်ခုပ်လမ်းညောင်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1287, 1181, 'ဦးဒိုင်ဇာမာန်', NULL, 'ဒေါ်ဇမ်ဂိုကျိန်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1288, 1182, 'ဦးအင်ခန့်ပေါင်', NULL, 'ဒေါ်ညောင်ရှမ်းဝုန်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1289, 1183, 'ဦးဝင်းကြိုင်', NULL, 'ဒေါ်မြင့်မြင့်ဝင်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1290, 1184, 'ဦးဌေးလင်း', NULL, 'ဒေါ်ဇင်မာလင်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1291, 1185, 'ဦးချောစံ', NULL, 'ဒေါ်ကြည်လင်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1292, 1186, 'ဦးစန်းဝင်း', NULL, 'ဒေါ်တင်တင်မာ', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1293, 1187, 'ဦးကျုံးနော်', NULL, 'ဒေါ်ဇာကီး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1294, 1188, 'ဦးမြင့်နိုင်', NULL, 'ဒေါ်တင်မိုးခိုင်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1295, 1189, 'ဦးမျိုးကျော်ဦး', NULL, 'ဒေါ်ကြည်ကြည်မေ', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1296, 1190, 'ဦးမောစီ', NULL, 'ဒေါ်ထန်းသင်ထွမ်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1297, 1191, 'ဦးပါဆန်း', NULL, 'ဒေါ်ထန်းလဲမ်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1298, 1192, 'ဦးထျန်လိန်ထန်း', NULL, 'ဒေါ်ဗန်လာလ်နိုင်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1299, 1193, 'ဦးရွှေငြိမ်း', NULL, 'ဒေါ်ဌေးနု', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1300, 1194, 'ဦးဆွန်ခွဲ', NULL, 'ဒေါ်လဲမ်ဟိုင်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1301, 1195, 'ဦးသျှန်နယ်မွာန်း', NULL, 'ဒေါ်ထျန်ရဲမ်မွေး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1302, 1196, 'ဦးထန်ခေါလျှန်', NULL, 'ဒေါ်ထျန်ဇလဲင်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1303, 1197, 'ဦးလာလ်လျံအဲင်း', NULL, 'ဒေါ်လာလ်ရွတ်‌ေ မာ', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1304, 1198, 'ဦး လဲလ်ဘီလ်ထွန်', NULL, 'ဒေါ်ထျန် ‌ေ နပါရ်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1305, 1199, 'ဦးဘီလ်ထန်းလျံနာ', NULL, 'ဒေါ်လားရင့်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1306, 1200, 'ဦးထျန်းလှိုင်ထန်', NULL, 'ဒေါ်ထျန်ဇာထျန်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1307, 1201, 'ဦးဗန်ချုံငါ', NULL, 'ဒေါ်လားရီထန်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1308, 1202, 'ဦး မောင် မောင် နိုင်', NULL, 'ဒေါ်‌ဌေး ဌေးကြူ', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1309, 1203, 'ဦး တင် ့ လွင်', NULL, 'ဒေါ် လတ်လတ်‌ေ ထွး', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1310, 1204, 'ဦး ချစ်ကို', NULL, 'ဒေါ်‌ေ ငွကြည်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1311, 1205, 'ဦး ထန်ဇိုး', NULL, 'ဒေါ်ညင်ရှင်းကျင်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1312, 1206, 'ဦး လားရိုပွီးယာ', NULL, 'ဒေါ် ဒေါ့ဆုံးခွန်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1313, 1207, 'ဦး ဇမ်ဇခိုင်', NULL, 'ဒေါ် ဖန်းခန့်ဟွဲ', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1314, 1208, 'ဦး ဟောက်ခန့်ပေါင်', NULL, 'ဒေါ် လျန်ခန့်အွဲ့', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1315, 1209, 'ဦး ကျော်သီဟ', NULL, 'ဒေါ် ချယ်ရီဝင်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1316, 1210, 'ဦး ကျော်သီဟ', NULL, 'ဒေါ် ချယ်ရီဝင်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1317, 1211, 'ဦး ကိုခီယား', NULL, 'ဒေါ် ငွန်ဇအဲလ်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1318, 1212, 'ဦး ထောင်လျန်စန်', NULL, 'ဒေါ် မန်းနှင်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1319, 1213, 'ဦး နန်လျန်းခိုင်', NULL, 'ဒေါ် ကျိန်စန်းလွန်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1320, 1214, 'ဦး သောင်းခိုလက်', NULL, 'ဒေါ် လက်လှိန်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1321, 1215, 'ဦး သောင်းဇခုပ်', NULL, 'ဒေါ် ဟွေ့ခိုဟတ်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1322, 1216, 'ဦး မန်တုန်းကပ်', NULL, 'ဒေါ် ညောင်လမ့်ဒိမ်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1323, 1217, 'ဦး ဇမ်ခန်နန်', NULL, 'ဒေါ် မန်းငိုက်ညန်း', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1324, 1218, 'ဦး ခင်လမ့်ထန်', NULL, 'ဒေါ် ကျိန်ရှန်းညောင်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1325, 1219, 'ဦး မန်းဌေး', NULL, 'ဒေါ် သန်းပို', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1326, 1220, 'ဦး ခန့်ဇဆွတ်', NULL, 'ဒေါ် ကျိန်ခေါလ်ဝုန်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1327, 1221, 'ဦး တင်မိုးအောင်', NULL, 'ဒေါ် တင်မိုးအောင်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1328, 1222, 'ဦး ဗန်လားဒီကာ', NULL, 'ဒေါ် ရဲမ်အိန်ပါရ်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1329, 1223, 'ဦး ဂင်လျန်စိန်', NULL, 'ဒေါ် ခွါလ်ဇငိုင်', NULL, '-', '2026-01-20 01:55:45', '2026-01-20 01:55:45', NULL, NULL, NULL, NULL, NULL),
(1330, 1224, 'ဦး ဝုန်ခင်းပေါင်', NULL, 'ဒေါ် ကျောင်ခန့်မန်', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1331, 1225, 'ဦး ထန်ဇခွါလ်', NULL, 'ဒေါ် ကျိန်ခန့်ငွေ့', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1332, 1226, 'ဦး ပဲန်းသင်ထန်း', NULL, 'ဒေါ် ခင်ထားဝေ', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1333, 1227, 'ဦး ဇမှုန်း', NULL, 'ဒေါ် နီအီယာန်း', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1334, 1228, 'ဦး ကျင့်ခေါမ်းထန်', NULL, 'ဒေါ် ထန်ကျင်းနိန်', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1335, 1229, 'ဦး ငိုင်းဂေလိန်း', NULL, 'ဒေါ် နိန်စိမ်း', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1336, 1230, 'ဦး ခန့်ကျုံးနုံ', NULL, 'ဒေါ် ဇန်းလျန်ဆုန်း', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1337, 1231, 'ဦးဝင်းမောင်', NULL, 'ဒေါ်မြမြအေး', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1338, 1232, 'ဦးသိန်းထွန်းအောင်', NULL, 'ဒေါ်ထွေးကြည်', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1339, 1233, 'ဦးခင်မောင်ချင်', NULL, 'ဒေါ်ခင်ခင်ထွာ', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1340, 1234, 'ဦးတင့်လွင်', NULL, 'ဒေါ်လတ်လတ်ထွေး', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1341, 1235, 'ဦးတင်အောင်', NULL, 'ဒေါ်သန်းသန်းအေး', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1342, 1236, 'ဦးမျိုးအောင်', NULL, 'ဒေါ်ယဉ်ယဉ်အေး', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1343, 1237, 'ဦးဇော်ဝင်းထွန်း', NULL, 'ဒေါ်နှင်းနှင်းနွယ်', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1344, 1238, 'ဦးရှင်ဇဒါးလ်', NULL, 'ဒေါ်ဌေးဌေးဝင်း', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1345, 1239, 'ဦးမြင့်ဝင်း', NULL, 'ဒေါ်စန်းစန်းမော်', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1346, 1240, 'ဦးလွှမ်းမိုး', NULL, 'ဒေါ်စံပယ်', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1347, 1241, 'ဦးကျော်ဦးနိုင်', NULL, 'ဒေါ်ခင်သဲစုမိုး', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1348, 1242, 'ဦးကိုလိုထန်', NULL, 'ဒေါ်သန်းဌေး', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1349, 1243, 'ဦးမျိုးဝင်း', NULL, 'ဒေါ်အေးမြင့်ခိုင်', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1350, 1244, 'ဦးဇော်သိန်း', NULL, 'ဒေါ်သောင်းပို', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1351, 1245, 'ဦးလျန်ဇကမ်', NULL, 'ဒေါ်ခင်ခင်အေး', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1353, 1247, 'ဦးမျိုးမင်းသူ', NULL, 'ဒေါ်လေးလေးနွယ်', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1354, 1248, 'ဦးမိုးဝင်း', NULL, 'ဒေါ်သန္တာဆွေ', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1355, 1249, 'ဦးအောင်သက်', NULL, 'ဒေါ်နှင်းနှင်းမာ', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1356, 1250, 'ဦးကျော်နိုင်', NULL, 'ဒေါ်ကြည်ကြည်ဌေး', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1357, 1251, 'ဦးဇော်မင်းလေး', NULL, 'ဒေါ်တင်သန်းဦး', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1358, 1252, 'ဦးအောင်မျိုးဝင်း', NULL, 'ဒေါ်သီတာဆွေ', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1359, 1253, 'ဦးနေဝင်းအောင်', NULL, 'ဒေါ်ခင်လှမင်း', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1360, 1254, 'ဦးရာဇာ', NULL, 'ဒေါ်သူဇာစိုး', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1361, 1255, 'ဦးကျော်ဌေး', NULL, 'ဒေါ်ခင်လှ', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1362, 1256, 'ဦးအောင်မျိုးဆွေ', NULL, 'ဒေါ်မြတ်မို့မို့လင်း', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1363, 1257, 'ဦးထန်ခန်းခုတ်', NULL, 'ဒေါ်နဲမ်ခန့်ဟွဲ့', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1364, 1258, 'ဦးဖီလ်ကျုံး', NULL, 'ဒေါ်ဆန်းလိပ်မွဲ', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1365, 1259, 'ဦးထောင်းလှေဒွန်', NULL, 'ဒေါ်ရေဗက္ကာဆွီးကျဲရ်ချင်', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1366, 1260, 'ဦးငိုခန့်ပေါင်', NULL, 'ဒေါ်ဒိမ်ဇလွန်း', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1367, 1261, 'ဦးနွန်ကန်ထန်း', NULL, 'ဒေါ်ယဉ်ယဉ်မျိုး', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1368, 1262, 'ဦးစိုးဝင်း', NULL, 'ဒေါ်ပြုံးခင်', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1369, 1263, 'ဦးစောနိုင်ထန်း', NULL, 'ဒေါ်ခင်လှိုင်', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1370, 1264, 'ဦးထန်လမ်းမုန်', NULL, 'ဒေါ်ဟောက်ဆွမ်းကျိန်', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1371, 1265, 'ဦး ‌ေ ပါင် လျန်း', NULL, 'ဒေါ်‌ေ ကြာင်‌ေ ခွာမ်းကျိန်', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1372, 1266, 'ဦး လား မှိန်း မော ယာ', NULL, 'ဒေါ်လိုင်းထန် ငူး ရီး', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1373, 1267, 'ဦး ဗန်လား ေကျာလျံ', NULL, 'ဒေါ်ရှီရန်ရာန်ရီ‌ေ မာ', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1374, 1268, 'ဦးဇမ်ရှမ်မန်', NULL, 'ဒေါ် ‌ေ နာ ့ ခ်ဟွဲမ်', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1375, 1269, 'ဦး ခိုင် ငင် ့ ဟန်', NULL, 'ဒေါ် ကျိန်ငိုက််ဆွမ်း', NULL, '-', '2026-01-20 01:55:46', '2026-01-20 01:55:46', NULL, NULL, NULL, NULL, NULL),
(1376, 1270, 'ဦး ထန်ဆွင် ခွာလ်', NULL, 'ဒေါ်ဇင် ့ နွမ်းကျိန်', NULL, '-', '2026-01-20 01:56:08', '2026-01-20 01:56:08', NULL, NULL, NULL, NULL, NULL),
(1377, 1271, 'ဦး လန် ရှန် ကပ်', NULL, 'ဒေါ် လာလ်အဲန်ဗွီး', NULL, '-', '2026-01-20 01:56:08', '2026-01-20 01:56:08', NULL, NULL, NULL, NULL, NULL),
(1378, 1272, 'ဦး ဂင်တူလ်မာန်', NULL, 'ဒေါ်ဒွန်စန်‌ေ ညာင်', NULL, '-', '2026-01-20 01:56:08', '2026-01-20 01:56:08', NULL, NULL, NULL, NULL, NULL),
(1379, 1273, 'ဦး ထွန်းမြင် ့အေး', NULL, 'ဒေါ်ဝင်း ဝင်း ေ ရွှ', NULL, '-', '2026-01-20 01:56:08', '2026-01-20 01:56:08', NULL, NULL, NULL, NULL, NULL),
(1380, 1274, 'ဦး ထွန်း သန်း', NULL, 'ဒေါ်တူးတူး‌ေ မာ်', NULL, '-', '2026-01-20 01:56:08', '2026-01-20 01:56:08', NULL, NULL, NULL, NULL, NULL),
(1381, 1275, 'ဦး ဒါလ်းရှင်းမုန်', NULL, 'ဒေါ် ကျိန်ဒိတ်လျန်း', NULL, '-', '2026-01-20 01:56:08', '2026-01-20 01:56:08', NULL, NULL, NULL, NULL, NULL),
(1382, 1276, 'ဦး ထန်မွမ်', NULL, 'ဒေါ် ကျုံးနှဲမ်', NULL, '-', '2026-01-20 01:56:08', '2026-01-20 01:56:08', NULL, NULL, NULL, NULL, NULL),
(1383, 1277, 'ဦး ဆန်ကျုံးနောလ်', NULL, 'ဒေါ် ဗန်ဘွေအီယန်း', NULL, '-', '2026-01-20 01:56:08', '2026-01-20 01:56:08', NULL, NULL, NULL, NULL, NULL),
(1384, 1278, 'ဦး ထန်ဆွန်းမန်', NULL, 'ဒေါ် ခမ်ဒိတ်လွန်', NULL, '-', '2026-01-20 01:56:08', '2026-01-20 01:56:08', NULL, NULL, NULL, NULL, NULL),
(1385, 1279, 'ဦး ကပ်ကျုံး', NULL, 'ဒေါ် ဇဒိမ်မွေး', NULL, '-', '2026-01-20 01:56:08', '2026-01-20 01:56:08', NULL, NULL, NULL, NULL, NULL),
(1386, 1280, 'ဦး ငွန်ဇမန်း', NULL, 'ဒေါ် ဇောနိုင်ဆုန်း', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1387, 1281, 'ဦး သိန်းထွေး', NULL, 'ဒေါ် ကျူးလွှန်ရဲမ်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1388, 1282, 'ဦး ခုတ်ကျင်းမန်', NULL, 'ဒေါ် ခင်မာဝင်း', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1389, 1283, 'ဦး ဆွန်လမ်ထန်', NULL, 'ဒေါ် နိန်ဆန့်ဝုန်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1390, 1284, 'ဦး ဟောက်ဒို့ပေါင်', NULL, 'ဒေါ် ကမ်လမ်းကျိန်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1391, 1285, 'ဦး ဂိုထွန်းလျန်', NULL, 'ဒေါ် နန်ခေါကိမ်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1392, 1286, 'ဦး နိုးထလှဲန်', NULL, 'ဒေါ် လှောန်လှယ်ဒိန်း', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1393, 1287, 'ဦး ခင်လမ်ထန်', NULL, 'ဒေါ် ကျိန်ရှန်းညောင်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1394, 1288, 'ဦး ဇမ်ဇခိုင်', NULL, 'ဒေါ် ဖန်းခန့်ဟွဲ', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1395, 1289, 'ဦး ခိုင်ကျင့်ပေါင်', NULL, 'ဒေါ် ထန်ကန်ကျိန်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1396, 1290, 'ဦး ထန်ဆန်းမန်', NULL, 'ဒေါ် ကျိန်ခေါမာန်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1397, 1291, 'ဦး ကျော်ဌေး', NULL, 'ဒေါ် ချယ်ရီ', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1398, 1292, 'ဦး ကမ်ဇမုန်', NULL, 'ဒေါ် နိန်လမ်းဒိမ့်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1399, 1293, 'ဦး ဒါလ်ခန့်ဇမ်', NULL, 'ဒေါ် နန်မွန်နွား', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1400, 1294, 'ဦး ကျုံးမန်း', NULL, 'ဒေါ် ဗန်အိုင်ဟွေ', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1401, 1295, 'ဦး ထန်ဇလန့်', NULL, 'ဒေါ် ဒိမ်းဒိတ်ကျိန်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1402, 1296, 'ဦး ဟောက်အိုလျန်ဘီလ်', NULL, 'ဒေါ် လာလ်ရွယ်နိတ်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1403, 1297, 'ဦး လားနွန်မော', NULL, 'ဒေါ် ငွေသန္တာ', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1404, 1298, 'ဦး ဟန်ဆွင်းကပ်', NULL, 'ဒေါ် ဒိမ်းလော့နွမ်း', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1405, 1299, 'ဦး ခုပ်လှံ', NULL, 'ဒေါ် ဗန်လားလျန်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1406, 1300, 'ဦး မျိုးလွင်', NULL, 'ဒေါ် နိုက်ဇခိမ်း', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1407, 1301, 'ဦး သိုးဇထန်', NULL, 'ဒေါ် သျန်ဗျက်ကုံး', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1408, 1302, 'ဦး ဇမ်းခန့်ခွါလ်', NULL, 'ဒေါ် ဇင့်ရှန်းဒိမ်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1409, 1303, 'ဦး လာပွတ်ပွီးယာ', NULL, 'ဒေါ် လားရော်ဗောလီး', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1410, 1304, 'ဦး လွန်ခိုဆေး', NULL, 'ဒေါ် ဖါလှိန်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1411, 1305, 'ဦး ငူလ်ခန်မန်', NULL, 'ဒေါ် ဒွန်ငိုက်ကျိန်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1412, 1306, 'ဦး ဟောင်းဒိုးလျန်း', NULL, 'ဒေါ် ဒမ်ငိုက်လွန်း', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1413, 1307, 'ဦး ဆလျံဟရမ်းငါ', NULL, 'ဒေါ် လားနွံမောရီး', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1414, 1308, 'ဦး နိန်ငိုက်ထန်', NULL, 'ဒေါ် အွဲငိုက်ဟွဲ', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1415, 1309, 'ဦး ထလျံကိမ်', NULL, 'ဒေါ် ဆွီးဇသိန်း', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1416, 1310, 'ဦး ကံအုပ်', NULL, 'ဒေါ် လဲင်ထွေး', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1417, 1311, 'ဦး ငူလ်ခန်ထန်', NULL, 'ဒေါ် ညောင်ငိုက်ကျိန်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1418, 1312, 'ဦး ခမ်ဒိုဒါးလ်', NULL, 'ဒေါ် ကျင်းလွန်းလမ့်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1419, 1313, 'ဦး စတီဗင်', NULL, 'ဒေါ် ထွေးဆုန်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1420, 1314, 'ဦး ငင့်ခန့်ခမ်', NULL, 'ဒေါ် ဇမ်ဒွန့်ဝုန်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1421, 1315, 'ဦး ထျန်းလျန်ဆုမ်း', NULL, 'ဒေါ် ဝုန်လမ်းဒိမ်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1422, 1316, 'ဦး ငမ်ခိုခိုင်', NULL, 'ဒေါ် ဟွေ့ခိုလှိန်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1423, 1317, 'ဦး ပုမ်လျန်းခိုင်', NULL, 'ဒေါ် နဲမ်ခိုလှိန်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1424, 1318, 'ဦး နယူးကျင့်ထန်', NULL, 'ဒေါ်ရဲမ်လှိုင်ဗန်း', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1425, 1319, 'ဦး မုန်ရှင်းလျန်', NULL, 'ဒေါ် အွဲ့ဟွဲမန်း', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1426, 1320, 'ဦး ပေါင်ဆွမ်းမုန်', NULL, 'ဒေါ် ဒွန့််ငိုက်လွန်း', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1427, 1321, 'ဦး ဒါလ်ရှမ်းမုန်', NULL, 'ဒေါ်ကျိန်ဒိတ်လျန်း', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1428, 1322, 'ဦး ခုပ်ဇတွန့်', NULL, 'ဒေါ် ငူလ်လမ်ဒိမ်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1429, 1323, 'ဦး လျန်းလမ့်ပေါင်', NULL, 'ဒေါ် ကျိန်ဆွမ်းဒိမ်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1430, 1324, 'ဦး အောင်ငိုက်ဖောင်', NULL, 'ဒေါ်ဒိုင်ငိုက်ဒွန်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1431, 1325, 'ဦး ထန်ဒိုလမ်', NULL, 'ဒေါ် ဇင်ရှမ်းမွောင်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1432, 1326, 'ဦး နိုင်ရိုလ်', NULL, 'ဒေါ် ထောင်းလွန်း', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1433, 1327, 'ဦး ကျော်ဦး', NULL, 'ဒေါ် မော်လီဒိုလမ်ကျိန်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1434, 1328, 'ဦး ခွါလ်ခန့်ကမ်း', NULL, 'ဒေါ် ကျိန်ခန့်မာန်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1435, 1329, 'ဦး ကပ်ဆောမ်ကျင့်', NULL, 'ဒေါ် အွဲလွန်းကျိန်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1436, 1330, 'ဦး ထန်းချင့်ခမ်', NULL, 'ဒေါ် ညောင်ငိုက်ကျိန်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1437, 1331, 'ဦး ဒါးလ်ခန့်ပေါင်', NULL, 'ဒေါ် ဇမ်းအင်းဒိမ့်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1438, 1332, 'ဦး ကျင့်လျန်း', NULL, 'ဒေါ်ငိုက်ဒိတ်ကျိန်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1439, 1333, 'ဦးစည်သူအောင်', NULL, 'ဒေါ်မေဇင်ခိုင်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1440, 1334, 'ဦးလာလ်ကျုံးနုံး', NULL, 'ဒေါ်လာလ်နွမ်ကျမ်း', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1441, 1335, 'ဦးဗန်ခန့်ထန်', NULL, 'ဒေါ်ဆွန်ကျဲရ်ကီး', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1442, 1336, 'ဦးမျိုးမင်း', NULL, 'ဒေါ်ရီရီဝင်း', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1443, 1337, 'ဦးအောင်မြင့်စန်း', NULL, 'ဒေါ်ဝင်းကြိုင်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1444, 1338, 'ဦးသန်းနိုင်', NULL, 'ဒေါ်ပပရည်', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1445, 1339, 'ဦးစန်းဝင်း', NULL, 'ဒေါ်မူမူထွေး', NULL, '-', '2026-01-20 01:56:09', '2026-01-20 01:56:09', NULL, NULL, NULL, NULL, NULL),
(1446, 1340, 'ဦးအောင်မျိုးထွန်း', NULL, 'ဒေါ်တင်တင်စန်း', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1447, 1341, 'ဦးအောင်မင်းဦး', NULL, 'ဒေါ်စုသက်မွန်', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1448, 1342, 'ဦးကျော်သန်း', NULL, 'ဒေါ်မိကေ', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1449, 1343, 'ဦးမြင့်နိုင်ထွန်း', NULL, 'ဒေါ်ဝင်းဌေး', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1450, 1344, 'ဦးနေဇော်အောင်', NULL, 'ဒေါ်ဇင်မီခိုင်', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1451, 1345, 'ဦးပြေငြိမ်း', NULL, 'ဒေါ်ခွေးစိန်', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1452, 1346, 'ဦးအောင်မြိုင်', NULL, 'ဒေါ်အေးအေး', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1453, 1347, 'ဦးဝင်းကိုဦး', NULL, 'ဒေါ်စိုးစိုးအေး', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1454, 1348, 'ဦးထွန်းထွန်းနိုင်', NULL, 'ဒေါ်ခင်ရှု', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1455, 1349, 'ဦးမောင်ပို', NULL, 'ဒေါ်ခင်စန်းမြင့်', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1456, 1350, 'ဦးအောင်ကိုဝင်း', NULL, 'ဒေါ်ခင်ထားလွင်', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1457, 1351, 'ဦးဇော်မင်း', NULL, 'ဒေါ်မိချော', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1458, 1352, 'ဦးတင်မောင်စိုး', NULL, 'ဒေါ်မြင့်မြင့်မူ', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1459, 1353, 'ဦးဇော်မိုး', NULL, 'ဒေါ်မိုးမိုး', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1460, 1354, 'ဦးမောင်မောင်', NULL, 'ဒေါ်မြဌေး', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1461, 1355, 'ဦးရန်နိုင်ဦး', NULL, 'ဒေါ်တင်တင်ဝေ', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1462, 1356, 'ဦးထွန်းထွန်းဦး', NULL, 'ဒေါ်ပန်းနွယ်', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1463, 1357, 'ဦးခိုင်ထွန်းဦး', NULL, 'ဒေါ်ဇာဇာစန်း', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1464, 1358, 'ဦးသိန်းအောင်', NULL, 'ဒေါ်စောဌေး', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1465, 1359, 'ဦးစန်းကို', NULL, 'ဒေါ်စောကြည်', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1466, 1360, 'ဦးသူရိန်မျိုး', NULL, 'ဒေါ်မိုးမိုးသူ', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1467, 1361, 'ဦးစိုးသိန်း', NULL, 'ဒေါ်လင်းအေး', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1468, 1362, 'စောတာဒါး', NULL, 'နော်ပတ်ဒေး', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1469, 1363, 'စောဒါးမေ', NULL, 'နော်မူ', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1470, 1364, 'ဦးထွန်းဝေ', NULL, 'ဒေါ်စန်းစန်းမြင့်', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1471, 1365, 'ဦးမြင့်စံ', NULL, 'ဒေါ်ကေသီ', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1472, 1366, 'ဦးကျော်ထိုက်', NULL, 'ဒေါ်သန်းသန်းမော်', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1473, 1367, 'ဦးမင်းလွင်ဦး', NULL, 'ဒေါ်စန်းစန်းအိ', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1474, 1368, 'ဦးထင်အောင်', NULL, 'ဒေါ်ဌေးဌေးယု', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1475, 1369, 'ဦးမျိုးနိုင်', NULL, 'ဒေါ်လေးလေးနွယ်', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1476, 1370, 'ဦးနွယ်ရှိန်', NULL, 'ဒေါ်စောသီ', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1477, 1371, 'ဦးသန့်ဇင်ဦး', NULL, 'ဒေါ်အေးအေးသူ', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1478, 1372, 'ဦးလင်းထိုက်', NULL, 'ဒေါ်မီးဟွယ်', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1479, 1373, 'စောလှထွေး', NULL, 'နော်သက်သက်ခိုင်', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1480, 1374, 'ဦးကျော်မင်းနိုင်', NULL, 'ဒေါ်မြင့်ချို', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1481, 1375, 'ဦးဝင်းနိုင်', NULL, 'ဒေါ်နွယ်နွယ်အေး', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1482, 1376, 'ဦးသန့်စင်', NULL, 'ဒေါ်သူဇာဝင်း', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1483, 1377, 'ဦးဌေးမြင့်', NULL, 'ဒေါ်မော်မော်အေး', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1484, 1378, 'ဦးစိုးဝင်း', NULL, 'ဒေါ်ကေသီလှိုင်', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1485, 1379, 'ဦးထွန်းဝင်း', NULL, 'ဒေါ်စီစီသန်း', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1486, 1380, 'ဦးအေးသိန်း', NULL, 'ဒေါ်ကြယ်ဖြူ', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1487, 1381, 'ဦးငွေတင်', NULL, 'ဒေါ်ထွေးရီ', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1488, 1382, 'ဦးလှစိုးဝင်း', NULL, 'ဒေါ်တင်တင်နွယ်', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1489, 1383, 'စောအာရာဂျူး', NULL, 'နော်ဒါးမူး', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1490, 1384, 'ဦးမောင်ဖြူ', NULL, 'ဒေါ်အေးမူ', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1491, 1385, 'ဦးအောင်မြတ်', NULL, 'ဒေါ်နန္ဒာဝင်း', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1492, 1386, 'ဦးကျင်လင်း', NULL, 'ဒေါ်သက်သက်မိုး', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1493, 1387, 'ဦးအေးမင်း', NULL, 'ဒေါ်သန်းစုမိုး', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1494, 1388, 'ဦးနိုင်ဝင်း', NULL, 'ဒေါ်နွဲ့နွဲ့စန်း', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1495, 1389, 'ဦးထွန်းသိန်း', NULL, 'ဒေါ်အေးအေးစု', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL);
INSERT INTO `student_parent_infos` (`id`, `student_id`, `father_name`, `father_phone`, `mother_name`, `mother_phone`, `parent_address`, `created_at`, `updated_at`, `nrc_father`, `nrc_mother`, `father_occupation`, `mother_occupation`, `parent_address2`) VALUES
(1496, 1390, 'ဦးယုရှိန်', NULL, 'ဒေါ်သန်းသန်းဆင့်', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1497, 1391, 'ဦးကျော်ကျော်', NULL, 'ဒေါ်အင်ကြည်', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1498, 1392, 'ဦးစိုးဝင်း', NULL, 'ဒေါ်မီးချော', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1499, 1393, 'ဦးရဲအောင်', NULL, 'ဒေါ်သဇင်ဝင်းထွန်း', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1500, 1394, 'ဦးရဲအောင်', NULL, 'ဒေါ်သဇင်ဝင်းထွန်း', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1501, 1395, 'ဦးအောင်ဇော်ထိုက်', NULL, 'ဒေါ်မြင့်မြင့်ရှိန်', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1502, 1396, 'ဦးဇော်ဇော်နိုင်', NULL, 'ဒေါ်ခင်မာသက်', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1503, 1397, 'ဦးဇော်သိန်း', NULL, 'ဒေါ်ချိုချိုဝင်း', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1504, 1398, 'ဦးမြတ်စိုး', NULL, 'ဒေါ်ခင်နှောင်း', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1505, 1399, 'ဦးဝင်းအောင်', NULL, 'ဒေါ်အေးမြင့်', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1506, 1400, 'ဦးသိန်းနိုင်', NULL, 'ဒေါ်သန္တာ', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1507, 1401, 'ဦးသန်းဝင်း', NULL, 'ဒေါ်မြင့်ဌေး', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1508, 1402, 'ဦးသီဟလွင်', NULL, 'ဒေါ်အေးကြူ', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1509, 1403, 'ဦးနေမျိုးဇော်', NULL, 'ဒေါ်ကေသွယ်မိုး', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1510, 1404, 'ဦးစိုးပိုင်', NULL, 'ဒေါ်မိမိမင်း', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1511, 1405, 'ဦးသီးစိန်', NULL, 'ဒေါ်ယူဝင်း', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1512, 1406, 'ဦးသန်းဇော်', NULL, 'ဒေါ်အေးအေးသိန်း', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1513, 1407, 'ဦးမောင်ထွေး', NULL, 'ဒေါ်မူမူအေး', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1514, 1408, 'ဦးထွန်းအေး', NULL, 'ဒေါ်ချောစုလှိုင်ထွန်း', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1515, 1409, 'ဦးလှိုင်ဇာဦး', NULL, 'ဒေါ်လွင်စန်း', NULL, '-', '2026-01-20 01:56:10', '2026-01-20 01:56:10', NULL, NULL, NULL, NULL, NULL),
(1516, 1410, 'ဦးအောင်ဆန်း', NULL, 'ဒေါ်ဇင်မာလာကျော်', NULL, '-', '2026-01-20 01:56:11', '2026-01-20 01:56:11', NULL, NULL, NULL, NULL, NULL),
(1517, 1411, 'ဦးကျော်စွာဝင်း', NULL, 'ဒေါ်သန်းနွဲ့', NULL, '-', '2026-01-20 01:56:11', '2026-01-20 01:56:11', NULL, NULL, NULL, NULL, NULL),
(1518, 1412, 'ဦးသန်းဇော်ဦး', NULL, 'ဒေါ်စုစုသွယ်', NULL, '-', '2026-01-20 01:56:11', '2026-01-20 01:56:11', NULL, NULL, NULL, NULL, NULL),
(1519, 1413, 'ဦးခင်မောင်ထွန်း', NULL, 'ဒေါ်ရီရီအေး', NULL, '-', '2026-01-20 01:56:11', '2026-01-20 01:56:11', NULL, NULL, NULL, NULL, NULL),
(1520, 1414, 'ဦးအောင်ကို', NULL, 'ဒေါ်တင်တင်ထွေး', NULL, '-', '2026-01-20 01:56:11', '2026-01-20 01:56:11', NULL, NULL, NULL, NULL, NULL),
(1521, 1415, 'ဦးကိုကိုကြီး', NULL, 'ဒေါ်ချစ်ချစ်ချော', NULL, '-', '2026-01-20 01:56:11', '2026-01-20 01:56:11', NULL, NULL, NULL, NULL, NULL),
(1522, 1416, 'ဦးစောရန်ပိုင်', NULL, 'ဒေါ်မူစန်း', NULL, '-', '2026-01-20 01:56:11', '2026-01-20 01:56:11', NULL, NULL, NULL, NULL, NULL),
(1523, 1417, 'ဦးသန်းစိုး', NULL, 'ဒေါ်စန်းစန်းအေး', NULL, '-', '2026-01-20 01:56:11', '2026-01-20 01:56:11', NULL, NULL, NULL, NULL, NULL),
(1524, 1418, 'ဦးလှစန်း', NULL, 'ဒေါ်မိုးမိုးခိုင်', NULL, '-', '2026-01-20 01:56:11', '2026-01-20 01:56:11', NULL, NULL, NULL, NULL, NULL),
(1525, 1419, 'ဦးသန်းဇော်', NULL, 'ဒေါ်သင်းသင်းစိုး', NULL, '-', '2026-01-20 01:56:11', '2026-01-20 01:56:11', NULL, NULL, NULL, NULL, NULL),
(1526, 1420, 'ဦးအောင်သူ', NULL, 'ဒေါ်ဝေဝေစိုး', NULL, '-', '2026-01-20 01:56:11', '2026-01-20 01:56:11', NULL, NULL, NULL, NULL, NULL),
(1527, 1421, 'ဦးအေးကို', NULL, 'ဒေါ်တင်ခိုင်', NULL, '-', '2026-01-20 01:56:11', '2026-01-20 01:56:11', NULL, NULL, NULL, NULL, NULL),
(1528, 1422, 'ဦးဇော်သက်', NULL, 'ဒေါ်ခင်စန်း', NULL, '-', '2026-01-20 01:56:11', '2026-01-20 01:56:11', NULL, NULL, NULL, NULL, NULL),
(1529, 1423, 'ဦးလွင်မောင်စိုး', NULL, 'ဒေါ်အိအိမာ', NULL, '-', '2026-01-20 01:56:11', '2026-01-20 01:56:11', NULL, NULL, NULL, NULL, NULL),
(1530, 1424, 'ဦးကိုကိုလှိုင်', NULL, 'ဒေါ်ပန်းသက်လယ်', NULL, '-', '2026-01-20 01:56:11', '2026-01-20 01:56:11', NULL, NULL, NULL, NULL, NULL),
(1531, 1425, 'ဦးသိန်းအောင်', NULL, 'ဒေါ်သောင်းခိုင်', NULL, '-', '2026-01-20 01:56:11', '2026-01-20 01:56:11', NULL, NULL, NULL, NULL, NULL),
(1532, 1426, 'ဦးမြင့်အောင်', NULL, 'ဒေါ်စန်းစန်းစိန်', NULL, '-', '2026-01-20 01:56:11', '2026-01-20 01:56:11', NULL, NULL, NULL, NULL, NULL),
(1533, 1427, 'ဦးအောင်မင်းစိုး', NULL, 'ဒေါ်စုစုထွေး', NULL, '-', '2026-01-20 01:56:11', '2026-01-20 01:56:11', NULL, NULL, NULL, NULL, NULL),
(1534, 1428, 'ဦးဆန်းနိုင်', NULL, 'ဒေါ်ယုမာ', NULL, '-', '2026-01-20 01:56:13', '2026-01-20 01:56:13', NULL, NULL, NULL, NULL, NULL),
(1535, 1429, 'ဦးညီညီလတ်', NULL, 'ဒေါ်မို့မို့', NULL, '-', '2026-01-20 01:56:13', '2026-01-20 01:56:13', NULL, NULL, NULL, NULL, NULL),
(1536, 1430, 'ဦးလှထွေး', NULL, 'ဒေါ်မီးမီး', NULL, '-', '2026-01-20 01:56:13', '2026-01-20 01:56:13', NULL, NULL, NULL, NULL, NULL),
(1537, 1431, 'ဦးအောင်ဝင်းဌေး', NULL, 'ဒေါ်အေးဌေး', NULL, '-', '2026-01-20 01:56:13', '2026-01-20 01:56:13', NULL, NULL, NULL, NULL, NULL),
(1538, 1432, 'ဦးစိုးနိုင်', NULL, 'ဒေါ်စန်းကြူ', NULL, '-', '2026-01-20 01:56:13', '2026-01-20 01:56:13', NULL, NULL, NULL, NULL, NULL),
(1539, 1433, 'ဦးအောင်အောင်', NULL, 'ဒေါ်ဝါဝါချို', NULL, '-', '2026-01-20 01:56:13', '2026-01-20 01:56:13', NULL, NULL, NULL, NULL, NULL),
(1540, 1434, 'ဦးမြင့်နိုင်', NULL, 'ဒေါ်အေးအေးမိုး', NULL, '-', '2026-01-20 01:56:13', '2026-01-20 01:56:13', NULL, NULL, NULL, NULL, NULL),
(1541, 1435, 'ဦးခင်မောင်လတ်', NULL, 'ဒေါ်အေးအေးစိုး', NULL, '-', '2026-01-20 01:56:13', '2026-01-20 01:56:13', NULL, NULL, NULL, NULL, NULL),
(1542, 1436, 'ဦးကျော်ဦး', NULL, 'ဒေါ်သီတာအေး', NULL, '-', '2026-01-20 01:56:13', '2026-01-20 01:56:13', NULL, NULL, NULL, NULL, NULL),
(1543, 1437, 'ဦးယုကြည်', NULL, 'ဒေါ်ခင်လွမ်းဇီဇီခမ်း', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1544, 1438, 'ဦးမြင့်နိုင်', NULL, 'ဒေါ်မီးချော', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1545, 1439, 'ဦးထိန်လင်း', NULL, 'ဒေါ်တင်မာချို', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1546, 1440, 'ဦးစံလင်း', NULL, 'ဒေါ်ယုယု', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1547, 1441, 'ဦးလှအေး', NULL, 'ဒေါ်သိန်းပေါ်', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1548, 1442, 'ဦးအောင်မျိုး', NULL, 'ဒေါ်ဖြူဖြူသက်', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1549, 1443, 'ဦးလှအေး', NULL, 'ဒေါ်သိန်းပေါ်', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1550, 1444, 'ဦးစိုးမင်းထိုက်', NULL, 'ဒေါ်စန်းစန်းမော်', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1551, 1445, 'ဦးကျော်ဌေး', NULL, 'ဒေါ်ဝင်းအေး', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1552, 1446, 'ဦးဌေးနိုင်', NULL, 'ဒေါ်ယုယုဌေး', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1553, 1447, 'ဦးအောင်ထွေး', NULL, 'ဒေါ်ခင်စိမ်း', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1554, 1448, 'ဦးဉာဏ်ပို', NULL, 'ဒေါ်မြသန်း', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1555, 1449, 'ဦးသန်းစိုး', NULL, 'ဒေါ်အေးအေးမူ', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1556, 1450, 'ဦးဝင်းအောင်', NULL, 'ဒေါ်အေးမြင့်', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1557, 1451, 'ဦးကျော်လွင်', NULL, 'ဒေါ်အေးယု', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1558, 1452, 'ဦးလှစိုး', NULL, 'ဒေါ်သန်းသန်းဌေး', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1559, 1453, 'ဦးထွေးအောင်', NULL, 'ဒေါ်ဝင်းဝင်းမော်', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1560, 1454, 'ဦးကျော်ပိုက်', NULL, 'ဒေါ်ခင်ချိုဆင့်', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1561, 1455, 'ဦးအောင်ကျော်ထွေး', NULL, 'ဒေါ်ဖြူဖြူနိုင်', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1562, 1456, 'ဦးကိုကိုထိုက်', NULL, 'ဒေါ်နှင်းသန်း', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1563, 1457, 'ဦးဌေးမောင်', NULL, 'ဒေါ်ရီစိန်', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1564, 1458, 'ဦးမျိုး', NULL, 'ဒေါ်ယုယုထွေး', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1565, 1459, 'ဦးအောင်ထွန်း', NULL, 'ဒေါ်အိအိထွေး', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1566, 1460, 'ဦးတင်ဆွေ', NULL, 'ဒေါ်လွင်လွင်ခိုင်', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1567, 1461, 'ဦးဝင်းထွန်းလတ်', NULL, 'ဒေါ်သူဇာဌေး', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1568, 1462, 'ဦးခင်ဦး', NULL, 'ဒေါ်မိုးဝါ', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1569, 1463, 'ဦးမျိုးမင်း', NULL, 'ဒေါ်နီနီရှိန်', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1570, 1464, 'ဦးချစ်လှ', NULL, 'ဒေါ်သန်းနွဲ့', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1571, 1465, 'ဦးသန်းဇော်', NULL, 'ဒေါ်မူမူခိုင်', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1572, 1466, 'ဦးညီညီ', NULL, 'ဒေါ်သီတာဦး', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1573, 1467, 'ဦးအောင်ဇော်ထွေး', NULL, 'ဒေါ်စန္ဒာဖြူ', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1574, 1468, 'ဦးထိုက်ထိုက်', NULL, 'ဒေါ်လှထွေး', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1575, 1469, 'ဦးစိုးမင်း', NULL, 'ဒေါ်ဝါဝါသန်း', NULL, '-', '2026-01-20 01:56:14', '2026-01-20 01:56:14', NULL, NULL, NULL, NULL, NULL),
(1576, 1470, 'ဦးအောင်နိုင်', NULL, 'ဒေါ်မို့မို့ဇင်', NULL, '-', '2026-01-20 01:56:30', '2026-01-20 01:56:30', NULL, NULL, NULL, NULL, NULL),
(1577, 1471, 'ဦးအေးနိုင်', NULL, 'ဒေါ်စန်းစန်းနု', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1578, 1472, 'ဦးမျိုးစိုး', NULL, 'ဒေါ်ညိုညိုလွင်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1579, 1473, 'ဦးအောင်ဝင်း', NULL, 'ဒေါ်ခင်မာကြူ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1580, 1474, 'ဦးအောင်စိန်', NULL, 'ဒေါ်မိုးမိုးစန်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1581, 1475, 'ဦးသက်ဦး', NULL, 'ဒေါ်စန်းကြူ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1582, 1476, 'ဦးဟန်ဝင်းအောင်', NULL, 'ဒေါ်ခင်မူသန်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1583, 1477, 'ဦးကျော်မင်းထွေး', NULL, 'ဒေါ်ဌေးဌေးဝင်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1584, 1478, 'ဦးသက်စိုး', NULL, 'ဒေါ်စန်းလေး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1585, 1479, 'ဦးမျိုးမြင့်လွင်', NULL, 'ဒေါ်သန်းသန်းခိုင်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1586, 1480, 'ဦးသိန်းမြင့်', NULL, 'ဒေါ်မာမာစန်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1587, 1481, 'ဦးအောင်ဝင်း', NULL, 'ဒေါ်ဆန်းသူ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1588, 1482, 'ဦးအောင်ဝင်း', NULL, 'ဒေါ်ဆန်းသူ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1589, 1483, 'ဦးသီစိုင်', NULL, 'ဒေါ်နီလာဝင်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1590, 1484, 'ဦးဝင်းမြင့်', NULL, 'ဒေါ်လေးလေးနွယ်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1591, 1485, 'ဦးပိုင်အောင်', NULL, 'ဒေါ်သွယ်သွယ်ဝင်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1592, 1486, 'ဦးမင်းမင်း', NULL, 'ဒေါ်ဟေမာန်ဦး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1593, 1487, 'ဦးညီညီထွေး', NULL, 'ဒေါ်ဝါဝါလွင်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1594, 1488, 'ဦးစိုးမောင်', NULL, 'ဒေါ်ဖြူဖြူသွယ်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1595, 1489, 'ဦးရန်နိုင်', NULL, 'ဒေါ်မီမီလွင်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1596, 1490, 'ဦးနိုင်ဝင်း', NULL, 'ဒေါ်သိန်းချို', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1597, 1491, 'ဦးသန်းထိုက်', NULL, 'ဒေါ်စန်းမြ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1598, 1492, 'ဦးမင်းသိန်း', NULL, 'ဒေါ်ဝင်းဝင်းလဲ့', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1599, 1493, 'ဦးဇော်ဇော်ထွေး', NULL, 'ဒေါ်နိုင်နိုင်သန်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1600, 1494, 'ဦးထွန်းကျင်', NULL, 'ဒေါ်သန်းသန်းအေး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1601, 1495, 'ဦးကြည်စိုး', NULL, 'ဒေါ်တင်တင်နိုင်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1602, 1496, 'ဦးဇော်ထူး', NULL, 'ဒေါ်ခင်ရီ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1603, 1497, 'ဦးအောင်ကျော်', NULL, 'ဒေါ်အေးစန်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1604, 1498, 'ဦးစိုင်းကျော်ကျော်', NULL, 'ဒေါ်တင်မိုးဝါ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1605, 1499, 'ဦးမိုးဦး', NULL, 'ဒေါ်မာမာဦး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1606, 1500, 'ဦးကျော်နိုင်မြင့်', NULL, 'ဒေါ်စန်းဝင်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1607, 1501, 'ဦးသန်းစိန်', NULL, 'ဒေါ်သင်းသင်းယု', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1608, 1502, 'ဦးဇော်မျိုးဦး', NULL, 'ဒေါ်မိုးမိုးကြည်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1609, 1503, 'ဦးဝင်းထွန်း', NULL, 'ဒေါ်စန်းသီတာ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1610, 1504, 'ဦးဇော်ဝင်း', NULL, 'ဒေါ်ခင်မာယဉ်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1611, 1505, 'ဦးထက်ဝင်း', NULL, 'ဒေါ်နုနုဝင်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1612, 1506, 'ဦးကျော်နိုင်', NULL, 'ဒေါ်ရီရီနွယ်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1613, 1507, 'ဦးဖေစိုး', NULL, 'ဒေါ်နီလေး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1614, 1508, 'ဦးမျိုးလွင်', NULL, 'ဒေါ်ခင်သန်းညို', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1615, 1509, 'ဦးဇေယျာဝင်း', NULL, 'ဒေါ်အိအိဖြူ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1616, 1510, 'ဦးဇော်မင်းဦး', NULL, 'ဒေါ်ဝင်းကြည်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1617, 1511, 'စောဒါယမ်း', NULL, 'နော်ဂျဲရေမူး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1618, 1512, 'ဦးဟိန်းလတ်', NULL, 'ဒေါ်တင်တင်မော်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1619, 1513, 'ဦးစိုးကျော်', NULL, 'ဒေါ်ကေသီချော', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1620, 1514, 'ဦးအောင်သိန်း', NULL, 'ဒေါ်သင်းသင်းခိုင်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1621, 1515, 'ဦးစောဌေး', NULL, 'ဒေါ်နီနီဝင်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1622, 1516, 'ဦးခင်အေး', NULL, 'ဒေါ်အေးဝင်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1623, 1517, 'ဦးဇော်မင်းထွန်း', NULL, 'ဒေါ်လဲ့လဲ့ဝင်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1624, 1518, 'ဦးအောင်ကြည်သိန်း', NULL, 'ဒေါ်ချိုမာ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1625, 1519, 'ဦးညီညီထွေး', NULL, 'ဒေါ်သီတာနှင်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1626, 1520, 'ဦးမျိုးမင်းထွန်း', NULL, 'ဒေါ်အေးမူ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1627, 1521, 'ဦးဇော်ဇော်လင်း', NULL, 'ဒေါ်မိုးနန်းသူဇာ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1628, 1522, 'ဦးမိုးဦး', NULL, 'ဒေါ်သက်သက်လွင်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1629, 1523, 'ဦးထွေးမောင်', NULL, 'ဒေါ်အေးအေးစန်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1630, 1524, 'ဦးဝင်းဇော်လေး', NULL, 'ဒေါ်အေးစံ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1631, 1525, 'ဦးဝင်းစိုး', NULL, 'ဒေါ်ခင်မာဆွေ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1632, 1526, 'ဦးနိုင်စိုး', NULL, 'ဒေါ်ကျင်ဝိုင်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1633, 1527, 'ဦးဇော်မင်းအောင်', NULL, 'ဒေါ်ဇင်မာဦး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1634, 1528, 'ဦးသက်နိုင်ဦး', NULL, 'ဒေါ်ဆွေဆွေဝင်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1635, 1529, 'ဦးကျော်ငွေ', NULL, 'ဒေါ်အေးသီး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1636, 1530, 'ဦးယဉ်အေး', NULL, 'ဒေါ်ချိုချိုမြင့်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1637, 1531, 'ဦးမျိုးအောင်', NULL, 'ဒေါ်နွယ်ဖြူအောင်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1638, 1532, 'ဦးသက်စိုးထိုက်', NULL, 'ဒေါ်သီတာအေး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1639, 1533, 'ဦးညီညီညွန့်', NULL, 'ဒေါ်စန်းစန်းဝေ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1640, 1534, 'ဦးဆန်းဦးမောင်', NULL, 'ဒေါ်အေးစုလှိုင်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1641, 1535, 'ဦးခင်မောင်ဦး', NULL, 'ဒေါ်ညွန့်တင်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1642, 1536, 'ဦးစန်းသိန်း', NULL, 'ဒေါ်ညွန့်ညွန့်စန်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1643, 1537, 'ဦးအေးစွမ်', NULL, 'ဒေါ်မြင့်မြင့်ယူ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1644, 1538, 'ဦးအောင်ရှိန်', NULL, 'ဒေါ်သန်းစိုး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1645, 1539, 'ဦးတင်အောင်ဦး', NULL, 'ဒေါ်တင်တင်ဌေး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1646, 1540, 'ဦးအောင်လတ်', NULL, 'ဒေါ်စုစုလတ်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1647, 1541, 'ဦးရှိန်ဝင်း', NULL, 'ဒေါ်ခင်နွဲ့', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1648, 1542, 'ဦးဝင်းဇော်', NULL, 'ဒေါ်စန်းစန်းအေး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1649, 1543, 'ဦးအောင်မြင့်', NULL, 'ဒေါ်စန်းမွှေး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1650, 1544, 'ဦးမင်းနိုင်', NULL, 'ဒေါ်မီမီလှိုင်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1651, 1545, 'ဦးထွေးငယ်', NULL, 'ဒေါ်ချိုချိုသန်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1652, 1546, 'ဦးတင်မိုး', NULL, 'ဒေါ်မိုးချို', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1653, 1547, 'ဦးစိုးမင်း', NULL, 'ဒေါ်သက်သက်ဝင်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1654, 1548, 'ဦးအောင်ထွန်းလင်း', NULL, 'ဒေါ်သန်းသန်းဌေး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1655, 1549, 'ဦးကျော်ငြိမ်းလတ်', NULL, 'ဒေါ်အေးအေးမာ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1656, 1550, 'ဦးစိုင်းမျိုးလတ်', NULL, 'ဒေါ်အေးအေးအောင်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1657, 1551, 'ဦးစေးဖော', NULL, 'ဒေါ်နော်ရှဲဒေး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1658, 1552, 'ဦးမြင့်စိုး', NULL, 'ဒေါ်အင်ကြည်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1659, 1553, 'ဦးစိုးလွင်', NULL, 'ဒေါ်စန်းညို', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1660, 1554, 'ဦးကောင်းဆက်ယဏ်', NULL, 'ဒေါ်နှင်းလှ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1661, 1555, 'ဦးစိုးဇော်ဦး', NULL, 'ဒေါ်စန်းစန်းမိုး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1662, 1556, 'ဦးခင်ဝင်း', NULL, 'ဒေါ်စန်းစန်းဖြူ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1663, 1557, 'ဦးဟန်ဝင်း', NULL, 'ဒေါ်ချစ်စု', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1664, 1558, 'ဦးအောင်နိုင်', NULL, 'ဒေါ်နွယ်နွယ်အေး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1665, 1559, 'ဦးအောင်ဦးမြတ်', NULL, 'ဒေါ်ဇာဇာထွေး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1666, 1560, 'ဦးသီဟကျော်', NULL, 'ဒေါ်လွင်လွင်စိုး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1667, 1561, 'ဦးအောင်မိုး', NULL, 'ဒေါ်ခင်မာချို', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1668, 1562, 'ဦးဝင်းတင်', NULL, 'ဒေါ်စန်းယု', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1669, 1563, 'ဦးမြင့်သန်း', NULL, 'ဒေါ်ဖြူဖြူဝင်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1670, 1564, 'ဦးဉာဏ်စိုး', NULL, 'ဒေါ်သိန်းယူ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1671, 1565, 'ဦးဝင်းရှိန်', NULL, 'ဒေါ်ညိုထွေး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1672, 1566, 'ဦးကျော်ဦး', NULL, 'ဒေါ်လဲ့လဲ့ဝင်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1673, 1567, 'ဦးဇော်ထွန်း', NULL, 'ဒေါ်ရွှေဝါထွန်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1674, 1568, 'ဦးစိုးနိုင်ထွေး', NULL, 'ဒေါ်လဲ့လဲ့ဝင်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1675, 1569, 'ဦးခင်မောင်သန်း', NULL, 'ဒေါ်စုစုငြိမ်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1676, 1570, 'ဦးနန်းထိုက်', NULL, 'ဒေါ်သက်သက်မာ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1677, 1571, 'ဦးဇော်မင်းမင်း', NULL, 'ဒေါ်စောကျင်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1678, 1572, 'ဦးမိုးအောင်', NULL, 'ဒေါ်ချိုချိုစန်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1679, 1573, 'ဦးစောအောင်မျိုး', NULL, 'ဒေါ်လဲ့လဲ့မာ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1680, 1574, 'ဦးညီညီစိုး', NULL, 'ဒေါ်ယုဌေး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1681, 1575, 'ဦးမင်းဦး', NULL, 'ဒေါ်ဟန်အေး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1682, 1576, 'ဦးသန်းဝင်းထွန်း', NULL, 'ဒေါ်ကျင်လှ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1683, 1577, 'ဦးဘကြွယ်', NULL, 'ဒေါ်စမ်းဌေး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1684, 1578, 'ဦးအေးနိုင်', NULL, 'ဒေါ်မြင့်မြင့်နွယ်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1685, 1579, 'ဦးဘစိန်', NULL, 'ဒေါ်ရီရီဆွေ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1686, 1580, 'ဦးသိန်းငွေ', NULL, 'ဒေါ်နှင်းလှ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1687, 1581, 'ဦးမိုးနိုင်စိုး', NULL, 'ဒေါ်တင်သိန်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1688, 1582, 'ဦးဝင်းလွင်', NULL, 'ဒေါ်သန်းသန်းဝင်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1689, 1583, 'ဦးနိုင်စိုး', NULL, 'ဒေါ်မြတ်သွယ်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1690, 1584, 'ဦးနိုင်စိုး', NULL, 'ဒေါ်ဟေမာစိုး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1691, 1585, 'ဦးအောင်ဇော်', NULL, 'ဒေါ်သဲသဲစု', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1692, 1586, 'ဦးကျော်နိုင်', NULL, 'ဒေါ်ဌေးဌေးလွင်', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1693, 1587, 'ဦးသက်ဇော်ဦး', NULL, 'ဒေါ်အိအိမိုး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1694, 1588, 'ဦးသန်းထိုက်', NULL, 'ဒေါ်သိန်းရီ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1695, 1589, 'ဦးသိန်းဇော်ဦး', NULL, 'ဒေါ်တင်မိုး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1696, 1590, 'ဦးအောင်ဇင်', NULL, 'ဒေါ်ဖြူသက်မာ', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1697, 1591, 'ဦးဇော်လေး', NULL, 'ဒေါ်ဇင်မာအေး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1698, 1592, 'ဦးသန်းဝင်း', NULL, 'ဒေါ်သိန်းယု', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1699, 1593, 'ဦးတင်မြင့်', NULL, 'ဒေါ်မြသီတာထွေး', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1700, 1594, 'ဦးအောင်ဝင်း', NULL, 'ဒေါ်ခင်ဝင်း', NULL, '-', '2026-01-20 01:56:32', '2026-01-20 01:56:32', NULL, NULL, NULL, NULL, NULL),
(1701, 1595, 'ဦးလှမောင်', NULL, 'ဒေါ်လဲ့လဲ့ဝင်း', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1702, 1596, 'ဦးသန်းထွန်း', NULL, 'ဒေါ်ခင်သီး', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1703, 1597, 'ဦးစိုးမိုးကျော်', NULL, 'ဒေါ်ခင်သီတာဝင်း', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1704, 1598, 'ဦးဝင်းဇော်', NULL, 'ဒေါ်သင်းသင်းယု', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1705, 1599, 'ဦးစိုးသိန်း', NULL, 'ဒေါ်ရီထွေး', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1706, 1600, 'ဦးမြင့်စိန်', NULL, 'ဒေါ်လဲ့လဲ့ဝင်း', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1707, 1601, 'ဦးကျော်မျိုး', NULL, 'ဒေါ်ဆန္ဒမယ်', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1708, 1602, 'ဦးဝင်ထွေး', NULL, 'ဒေါ်စန်းစန်းတင့်', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1709, 1603, 'ဦးဟိန်းကိုကို', NULL, 'ဒေါ်တင်နီလာမြင့်', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1710, 1604, 'ဦးရန်အောင်', NULL, 'ဒေါ်ဝင်းကြူ', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1711, 1605, 'ဦးထွန်းထွန်းဇော်', NULL, 'ဒေါ်စန္ဒာခိုင်', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1712, 1606, 'ဦးအောင်ကြိုင်', NULL, 'ဒေါ်အိအိဖြူ', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1713, 1607, 'ဦးလှစိုး', NULL, 'ဒေါ်ဆန်းတင်', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1714, 1608, 'ဦးမင်းသူရ', NULL, 'ဒေါ်အိအိမွန်', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1715, 1609, 'ဦးဇော်မင်းဦး', NULL, 'ဒေါ်ရီကြည်', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1716, 1610, 'ဦးတင်ထွန်းအောင်', NULL, 'ဒေါ်သီတာအေး', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1717, 1611, 'ဦးမျိုးဦး', NULL, 'ဒေါ်မိုးမိုးယု', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1718, 1612, 'ဦးရွှေနန်းတင်', NULL, 'ဒေါ်မြတ်စိုး', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1719, 1613, 'ဦးအောင်ထွေး', NULL, 'ဒေါ်ရွှေဝင်း', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1720, 1614, 'ဦးကျော်မိုး', NULL, 'ဒေါ်အောင်မြရီ', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1721, 1615, 'ဦးစိုအောင်', NULL, 'ဒေါ်စန္ဒာဝင်း', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1722, 1616, 'ဦးဝင်းခိုင်', NULL, 'ဒေါ်ဝင်းညွန့်', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1723, 1617, 'ဦးထွန်းထွန်းဝင်း', NULL, 'ဒေါ်ရွှေလှ', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1724, 1618, 'ဦးသန်းဝင်း', NULL, 'ဒေါ်အေးဇာရီ', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1725, 1619, 'ဦးစိုးသန်းဦး', NULL, 'ဒေါ်ယဉ်ယဉ်ဌေး', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1726, 1620, 'ဦးတင်လေးအောင်', NULL, 'ဒေါ်တင်တင်ခိုင်', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1727, 1621, 'ဦးစံသိန်း', NULL, 'ဒေါ်ချိုချိုစန်း', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1728, 1622, 'ဦးအောင်မင်း', NULL, 'ဒေါ်သက်သက်မော်', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1729, 1623, 'ဦးမင်းအောင်', NULL, 'ဒေါ်ရီဝေ', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1730, 1624, 'ဦးမင်းမင်းအောင်', NULL, 'ဒေါ်အေးအေးယု', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1731, 1625, 'ဦးဝင်းနိုင်ဦး', NULL, 'ဒေါ်သီတာအေး', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1732, 1626, 'ဦးတင်စိုး', NULL, 'ဒေါ်နှင်းငွေ', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1733, 1627, 'ဦးဇော်မင်းထိုက်', NULL, 'ဒေါ်ရင်ရင်အောင်', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1734, 1628, 'ဦးအောင်သန်း', NULL, 'ဒေါ်တင်မိုးခိုင်', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1735, 1629, 'ဦးနန်းအောင်', NULL, 'ဒေါ်ညွန့်စိန်', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1736, 1630, 'ဦးဖေညွန့်', NULL, 'ဒေါ်ချိုလေး', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1737, 1631, 'ဦးသက်စိုး', NULL, 'ဒေါ်ဖြူဖြူသင်း', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1738, 1632, 'ဦးကျော်ထူး', NULL, 'ဒေါ်သက်သက်နွယ်', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1739, 1633, 'ဦးတင်အောင်', NULL, 'ဒေါ်ထွန်းမြင့်', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1740, 1634, 'ဦးတင်မောင်ဌေး', NULL, 'ဒေါ်စိန်ယူ', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1741, 1635, 'ဦးမောင်သန်း', NULL, 'ဒေါ်လှထွေး', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1742, 1636, 'ဦးတင်မြင့်', NULL, 'ဒေါ်လေးပို', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1743, 1637, 'ဦးဟိုစွမ်', NULL, 'ဒေါ်ယဉ်ယဉ်အေး', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1744, 1638, 'ဦးရေချမ်း', NULL, 'ဒေါ်ယဉ်ယဉ်ခိုင်', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1745, 1639, 'ဦးရေချမ်း', NULL, 'ဒေါ်ယဉ်ယဉ်ခိုင်', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1747, 1641, 'ဦးညီညီထွေး', NULL, 'ဒေါ်နွဲ့သန်း', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1748, 1642, 'ဦးကျော်စွာထွန်း', NULL, 'ဒေါ်ဝင်းကြူ', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1749, 1643, 'ဦးသက်စိုး', NULL, 'ဒေါ်စန်းထိုက်', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1750, 1644, 'ဦးအောင်စိုး', NULL, 'ဒေါ်ကြည်ညွန့်', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1751, 1645, 'ဦးကျော်သိန်း', NULL, 'ဒေါ်ဇင်မာအောင်', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1752, 1646, 'ဦးနေလင်းထွန်း', NULL, 'ဒေါ်ကြူကြူမွှေး', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1753, 1647, 'ဦးသန်းဇော်', NULL, 'ဒေါ်မီးမီးငယ်', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1754, 1648, 'ဦးမြတ်ကြည်', NULL, 'ဒေါ်ထွေးထွေးဇော်', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1755, 1649, 'ဦးဟန်ဝင်းနိုင်', NULL, 'ဒေါ်ခင်သန္တာလွင်', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1756, 1650, 'ဦးဟန်ထွန်း', NULL, 'ဒေါ်စိန်အေး', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1757, 1651, 'ဦးတင်အောင်မိုး', NULL, 'ဒေါ်ခင်သက်မာ', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1758, 1652, 'ဦးတင်ဌေး', NULL, 'ဒေါ်ခင်သန်းဆင့်', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1759, 1653, 'ဦးသိန်းမင်းအောင်', NULL, 'ဒေါ်တင်မိုး', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1760, 1654, 'ဦးအေးမောင်', NULL, 'ဒေါ်ခင်မြင့်ကြည်', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1761, 1655, 'ဦးစိုးလွင်', NULL, 'ဒေါ်ချိုချိုစန်း', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1762, 1656, 'ဦးသိန်းဇော်', NULL, 'ဒေါ်ဝင်းဝင်းစန်း', NULL, '-', '2026-01-20 01:56:33', '2026-01-20 01:56:33', NULL, NULL, NULL, NULL, NULL),
(1763, 1657, 'ဦးလွင်ကျော်အောင်', NULL, 'ဒေါ်ယုယုထွေး', NULL, '-', '2026-01-20 01:56:34', '2026-01-20 01:56:34', NULL, NULL, NULL, NULL, NULL),
(1764, 1658, 'ဦးမောင်လှိုင်', NULL, 'ဒေါ်အေးရီ', NULL, '-', '2026-01-20 01:56:34', '2026-01-20 01:56:34', NULL, NULL, NULL, NULL, NULL),
(1765, 1659, 'ဦးကျော်ဦး', NULL, 'ဒေါ်မျိုးအေး', NULL, '-', '2026-01-20 01:56:34', '2026-01-20 01:56:34', NULL, NULL, NULL, NULL, NULL),
(1766, 1660, 'ဦးအောင်ကိုလတ်', NULL, 'ဒေါ်သက်မာစိုး', NULL, '-', '2026-01-20 01:56:34', '2026-01-20 01:56:34', NULL, NULL, NULL, NULL, NULL),
(1767, 1661, 'ဦးသန်းဇော်', NULL, 'ဒေါ်သက်မိုးခိုင်', NULL, '-', '2026-01-20 01:56:34', '2026-01-20 01:56:34', NULL, NULL, NULL, NULL, NULL),
(1768, 1662, 'ဦးထွန်းဦး', NULL, 'ဒေါ်အိအိမွန်', NULL, '-', '2026-01-20 01:56:34', '2026-01-20 01:56:34', NULL, NULL, NULL, NULL, NULL),
(1769, 1663, 'ဦးဇော်မင်း', NULL, 'ဒေါ်အေးနွဲ့', NULL, '-', '2026-01-20 01:56:34', '2026-01-20 01:56:34', NULL, NULL, NULL, NULL, NULL),
(1770, 1664, 'ဦးကဗျူး', NULL, 'ဒေါ်စောရှင်', NULL, '-', '2026-01-20 01:56:34', '2026-01-20 01:56:34', NULL, NULL, NULL, NULL, NULL),
(1771, 1665, 'ဦးသန်းထွန်း', NULL, 'ဒေါ်မိုးယဉ်ဝင်း', NULL, '-', '2026-01-20 01:56:34', '2026-01-20 01:56:34', NULL, NULL, NULL, NULL, NULL),
(1772, 1666, 'ဦးသိန်းဇော်', NULL, 'ဒေါ်အေးအေးဆင့်', NULL, '-', '2026-01-20 01:56:34', '2026-01-20 01:56:34', NULL, NULL, NULL, NULL, NULL),
(1773, 1667, 'ဦးဝင်းဇော်', NULL, 'ဒေါ်သင်းသင်းယု', NULL, '-', '2026-01-20 01:56:34', '2026-01-20 01:56:34', NULL, NULL, NULL, NULL, NULL),
(1774, 1668, 'ဦးစိုးထိုက်', NULL, 'ဒေါ်စန်းယု', NULL, '-', '2026-01-20 01:56:34', '2026-01-20 01:56:34', NULL, NULL, NULL, NULL, NULL),
(1775, 1669, 'ဦးဖေဝင်း', NULL, 'ဒေါ်သန်းအေး', NULL, '-', '2026-01-20 01:56:34', '2026-01-20 01:56:34', NULL, NULL, NULL, NULL, NULL),
(1776, 1670, 'ဦးခင်မောင်ထွန်း', NULL, 'ဒေါ်မိုးမိုးမြတ်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1777, 1671, 'ဦးတင်ဦး', NULL, 'ဒေါ်သိန်းချော', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1778, 1672, 'ဦးမြင့်အောင်', NULL, 'ဒေါ်စန်းတင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1779, 1673, 'ဦးအောင်ကျော်ဦး', NULL, 'ဒေါ်သာညီး', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1780, 1674, 'ဦးဇော်မင်းဦး', NULL, 'ဒေါ်လှိုင်လှိုင်ဝင်း', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1781, 1675, 'ဦးဝင်းဝင်း', NULL, 'ဒေါ်သိန်းမူ', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1782, 1676, 'ဦးကြည်အောင်', NULL, 'ဒေါ်ခင်သန်းဌေး', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1783, 1677, 'ဦးသောင်းထွေး', NULL, 'ဒေါ်စန်းယု', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1784, 1678, 'ဦးအောင်မြင့်သိန်း', NULL, 'ဒေါ်မိုးအောင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1785, 1679, 'ဦးကျော်မျိုးသွင်', NULL, 'ဒေါ်သီတာလွင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1786, 1680, 'စောဖြူမင်းဘို', NULL, 'နော်မီးရီးယာ', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1787, 1681, 'ဦးဖေသောင်း', NULL, 'ဒေါ်တင်ရှိန်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1788, 1682, 'ဦးသိန်းဇော်', NULL, 'ဒေါ်ရီချို', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1789, 1683, 'ဦးကိုလတ်', NULL, 'ဒေါ်တင်မိုးဝါ', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1790, 1684, 'ဦးနေလင်း', NULL, 'ဒေါ်လေးမူ', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1791, 1685, 'ဦးယုစိန်', NULL, 'ဒေါ်သန်းသန်းဌေး', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1792, 1686, 'ဦ;လှထွေး', NULL, 'ဒေါ်မီးမီး', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1793, 1687, 'စောဆာမိုးလို', NULL, 'နော်ဘီဘီစိမ်း', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1794, 1688, 'ဦးကျော်မင်းနိုင်', NULL, 'ဒေါ်သန္တာအောင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1795, 1689, 'ဦးစိုး', NULL, 'ဒေါ်ဌေးလှ', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1796, 1690, 'ဦးအောင်နိုင်ဦး', NULL, 'ဒေါ်အေးအေးသီ', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1797, 1691, 'ဦးစိုးတင့်', NULL, 'ဒေါ်ခင်ချို', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1798, 1692, 'ဦးနိုင်စိုး', NULL, 'ဒေါ်အိအိပြုံး', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1799, 1693, 'ဦးလှဇော်', NULL, 'ဒေါ်အေးအေးမူ', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1800, 1694, 'ဦးမျိုးသိန်း', NULL, 'ဒေါ်လှသန်း', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1801, 1695, 'ဦးစောဘွေထူး', NULL, 'နော်လေးလဲယာ', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1802, 1696, 'ဦးအောင်နိုင်', NULL, 'ဒေါ်သီတာစန်း', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1803, 1697, 'ဦးအောင်နိုင်ဦး', NULL, 'ဒေါ်ခင်စုမော်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1804, 1698, 'ဦးဇော်ဝင်း', NULL, 'ဒေါ်သိန်းတင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1805, 1699, 'ဦးသိန်းဝေ', NULL, 'ဒေါ်မာမာလွင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1806, 1700, 'ဦးကျော်စွာဝင်း', NULL, 'ဒေါ်စန်းနှင်း', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1807, 1701, 'ဦးဝင်းကျော်ဦး', NULL, 'ဒေါ်ခင်မာနွယ်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1808, 1702, 'ဦးအောင်ဇော်', NULL, 'ဒေါ်ကြည်ဝင်း', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1809, 1703, 'ဦးပိုက်သန်း', NULL, 'ဒေါ်အေးသက်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1810, 1704, 'ဦးကျင်ဟို', NULL, 'ဒေါ်စန်းစန်းမော်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1811, 1705, 'ဦးမျိုးဦး', NULL, 'ဒေါ်စန်းစန်းဝေ', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1812, 1706, 'ဦးခင်နိုင်', NULL, 'ဒေါ်ခင်ချို', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1813, 1707, 'ဦးစိုးဝင်း', NULL, 'ဒေါ်သိင်္ဂီသန်း', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1814, 1708, 'ဦးအောင်မိုး', NULL, 'ဒေါ်ခင်ယုမေ', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1815, 1709, 'ဦးဆန်းသစ်', NULL, 'ဒေါ်အေးစန်း', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1816, 1710, 'ဦးဇော်အေး', NULL, 'ဒေါ်မို့မို့လွင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1817, 1711, 'ဦးနေမင်းထွန်း', NULL, 'ဒေါ်နန်းသူဇာ', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1818, 1712, 'စောဘာဆိုဝါး', NULL, 'နော်ဖောလောအယ်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1819, 1713, 'ဦးအောင်နိုင်', NULL, 'ဒေါ်မေမေသက်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1820, 1714, 'ဦးတင်မိုးဇော်', NULL, 'ဒေါ်ယဉ်မျိုးစု', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1821, 1715, 'ဦးမျိုးနိုင်', NULL, 'ဒေါ်သန္တာသန်းထွန်း', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1822, 1716, 'ဦးစံမြင့်', NULL, 'ဒေါ်မေကြည်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1823, 1717, 'ဦးလှဝင်း', NULL, 'ဒေါ်မို့မို့လွင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1824, 1718, 'ဦးမောင်စိုး', NULL, 'ဒေါ်လှရီ', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1825, 1719, 'ဦးအောင်နိုင်ဦး', NULL, 'ဒေါ်အေးအေးသီ', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1826, 1720, 'ဦးတင်ကိုကို', NULL, 'ဒေါ်ဝါဝါကြည်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1827, 1721, 'ဦးတင်အောင်မိုး', NULL, 'ဒေါ်စန်းချို', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1828, 1722, 'ဦးခင်မောင်လတ်', NULL, 'ဒေါ်မိုးမိုးဝင်း', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1829, 1723, 'ဦးဝင်းခိုင်', NULL, 'ဒေါ်ဝင်းညွန့်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1830, 1724, 'ဦးမြင့်သိန်း', NULL, 'ဒေါ်အေးအေးနိုင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1831, 1725, 'ဦးဝင်းနိုင်', NULL, 'ဒေါ်အိဖြူ', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1832, 1726, 'ဦးဌေးဝင်း', NULL, 'ဒေါ်ပန်းဝေကျော်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1833, 1727, 'ဦးမျိုးမင်းစိုး', NULL, 'ဒေါ်သူဇာဝင်း', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1834, 1728, 'ဦးမျိုးမင်းစိုး', NULL, 'ဒေါ်သူဇာဝင်း', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1835, 1729, 'ဦးအောင်ဇော်မျိုး', NULL, 'ဒေါ်အိအိခိုင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1836, 1730, 'ဦးအောင်ဇော်မျိုး', NULL, 'ဒေါ်အိအိခိုင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1837, 1731, 'ဦးကိုကိုမောင်', NULL, 'ဒေါ်မြသီတာလွင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1838, 1732, '‌ဦးဇော်မျိုးလွင်', NULL, 'ဒေါ်ချစ်ပို့ပို့လှိုင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1839, 1733, 'ဦးသက်ထွဋ်စိုး', NULL, 'ဒေါ်အေးစည်သူ', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1840, 1734, 'ဦးမျိုးမင်းဦး', NULL, 'ဒေါ်နှင်းဆီကိုကို', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1841, 1735, 'ဦးမျိုးအောင်', NULL, 'ဒေါ်ဝင်းဝင်းနိုင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1842, 1736, 'ဦးထွန်းထွန်းဝေ', NULL, 'ဒေါ်မာမာစန်း', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1843, 1737, 'ဦးအောင်မင်းဦး', NULL, 'ဒေါ်သန်းသန်းဌေး', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1844, 1738, 'ဦးစောထွန်းဝင်း', NULL, 'ဒေါ်မေသူလင်း', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1845, 1739, 'ဦးစိုးပိုင်ဦး', NULL, 'ဒေါ်နုနုလွင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1846, 1740, 'ဦးဝေဖြိုးပိုင်', NULL, 'ဒေါ်ခင်မာခိုင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1847, 1741, 'ဦးစည်သူစိုး', NULL, 'ဒေါ်ခိုင်နွယ်ရီ', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1848, 1742, '‌ဦးမောင်ဦး', NULL, 'ဒေါ်ဇင်ဇင်အေး', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1849, 1743, 'ဦးကျော်နိုင်ဦး', NULL, 'ဒေါ်မူမူဝင်း', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1850, 1744, 'ဦးအောင်ဗိုလ်ဗိုလ်', NULL, 'ဒေါ်အိအိမွန်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1851, 1745, 'ဦးကျော်ငွေ', NULL, 'ဒေါ်ခင်ဌေးကြည်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1852, 1746, 'ဦးဇော်ဝင်း', NULL, 'ဒေါ်သီတာခိုင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1853, 1747, 'ဦးအောင်မြတ်ခိုင်', NULL, 'ဒေါ်ငြိမ်းငြိမ်းအိ', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1854, 1748, 'ဦးသန်းဇော်ဦး', NULL, 'ဒေါ်အေးအေးသင်း', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1855, 1749, 'ဦးဝင်းခိုင်', NULL, 'ဒေါ်အေးမို့မို့လွင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1856, 1750, 'ဦးဟိန်းလတ်ဦး', NULL, 'ဒေါ်ကေသီခိုင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1857, 1751, 'ဦးမျိုးမင်းထွန်း', NULL, 'ဒေါ်မာမာအေး', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1858, 1752, 'ဦးဝင်းဆွေ', NULL, 'ဒေါ်ခင်မာချို', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL);
INSERT INTO `student_parent_infos` (`id`, `student_id`, `father_name`, `father_phone`, `mother_name`, `mother_phone`, `parent_address`, `created_at`, `updated_at`, `nrc_father`, `nrc_mother`, `father_occupation`, `mother_occupation`, `parent_address2`) VALUES
(1859, 1753, 'ဦးသန်းလွင်ဦး', NULL, 'ဒေါ်ကြူကြူဆွေ', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1860, 1754, 'ဦးရဲမြင့်ဦး', NULL, 'ဒေါ်မေရီဝင်း', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1861, 1755, 'ဦးဝင်းဇော်ဦး', NULL, 'ဒေါ်မဉ္ဇူမြိုင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1862, 1756, 'ဦးဝင်းဇော်ဦး', NULL, 'ဒေါ်မဉ္ဇူမြိုင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1863, 1757, 'ဦးကျော်မင်းဌေး', NULL, 'ဒေါ်ယဉ်မာဦး', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1864, 1758, 'ဦးအောင်ကျော်ထွေး', NULL, 'ဒေါ်လဲ့ရီဝင်း', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1865, 1759, 'ဦးစည်သူ', NULL, 'ဒေါ်ထားထားလှိုင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1866, 1760, 'ဦးအောင်သန်း', NULL, 'ဒေါ်မိမိငယ်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1867, 1761, 'ဦးဇော်မင်းဌေး', NULL, 'ဒေါ်စုယဉ်နွယ်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1868, 1762, 'ဦးအောင်ကိုဝင်း', NULL, 'ဒေါ်စောမြနန်းနွယ်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1869, 1763, 'ဦးထွန်းနောင်', NULL, 'ဒေါ်လှလှဝင်း', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1870, 1764, 'ဦးမင်းမင်း', NULL, 'ဒေါ်ခင်ပြုံး', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1871, 1765, 'ဦးမောင်မောင်တာ', NULL, 'ဒေါ်ခိုင်မြတ်သူ', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1872, 1766, 'ဦးလင်းအောင်', NULL, 'ဒေါ်မေရီထွန်း', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1873, 1767, 'ဦးဝင်းနိုင်ဦး', NULL, 'ဒေါ်ကေသွယ်ခိုင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1874, 1768, 'ဦးတင်ထွန်းအောင်', NULL, 'ဒေါ်လဲ့လဲ့ဝင်း', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1875, 1769, 'ဦးညွန့်စန်းဦး', NULL, 'ဒေါ်မွန်မွန်လွင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1876, 1770, 'ဦးမျိုးမင်းထွန်း', NULL, 'ဒေါ်ခင်ခင်ဝေ', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1877, 1771, 'ဦးအောင်ကျော်စိုး', NULL, 'ဒေါ်ဥမ္မာမြင့်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1878, 1772, 'ဦးမင်းသူရ', NULL, 'ဒေါ်တင်တင်နု', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1879, 1773, 'ဦးညီညီရွှေ', NULL, 'ဒေါ်နန္ဒာစိုး', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1880, 1774, 'ဦးအောင်လွင်', NULL, 'ဒေါ်သန်းသန်းနိုင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1881, 1775, 'ဦးကျော်ဝင်း', NULL, 'ဒေါ်မာမာအေး', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1882, 1776, 'ဦးမျိုးဝင်းစိုး', NULL, 'ဒေါ်မျိုးမျိုးချစ်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1883, 1777, 'ဦးသန့်ဇင်ထွန်း', NULL, 'ဒေါ်မာမာစိုး', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1884, 1778, 'ဦးဝင်းအေး', NULL, 'ဒေါ်နီလာဝင်း', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1885, 1779, 'ဦးငြိမ်းချမ်း', NULL, 'ဒေါ်မိုးမိုးမြင့်အောင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1886, 1780, 'ဦးဇော်', NULL, 'ဒေါ်ကြည်ကြည်ခင်', NULL, '-', '2026-01-20 01:56:47', '2026-01-20 01:56:47', NULL, NULL, NULL, NULL, NULL),
(1887, 1781, 'ဦးဆန်းမြင့်', NULL, 'ဒေါ်ဥမ္မာအေး', NULL, '-', '2026-01-20 01:56:48', '2026-01-20 01:56:48', NULL, NULL, NULL, NULL, NULL),
(1888, 1782, 'ဦးဇင်မင်းကျော်သူ', NULL, 'ဒေါ်ရွှေဇင်ထွန်း', NULL, '-', '2026-01-20 01:56:48', '2026-01-20 01:56:48', NULL, NULL, NULL, NULL, NULL),
(1889, 1783, 'ဦးကောင်းဇော်', NULL, 'ဒေါ်ကျင်စန်း', NULL, '-', '2026-01-20 01:56:48', '2026-01-20 01:56:48', NULL, NULL, NULL, NULL, NULL),
(1890, 1784, 'ဦးမင်းမင်း', NULL, 'ဒေါ်မာမာဝင်း', NULL, '-', '2026-01-20 01:56:48', '2026-01-20 01:56:48', NULL, NULL, NULL, NULL, NULL),
(1891, 1785, 'ဦးမြင့်ဇင်', NULL, 'ဒေါ်ခိုင်ခိုင်ဝင်း', NULL, '-', '2026-01-20 01:56:48', '2026-01-20 01:56:48', NULL, NULL, NULL, NULL, NULL),
(1892, 1786, 'ဦးရဲဝင်းနိုင်', NULL, 'ဒေါ်မာလာလှိုင်', NULL, '-', '2026-01-20 01:56:48', '2026-01-20 01:56:48', NULL, NULL, NULL, NULL, NULL),
(1893, 1787, 'ဦးအောင်ဌေးလွင်', NULL, 'ဒေါ်မြနှင်းရီ', NULL, '-', '2026-01-20 01:56:48', '2026-01-20 01:56:48', NULL, NULL, NULL, NULL, NULL),
(1894, 1788, 'ဦးဌေးဝင်း', NULL, 'ဒေါ်ခင်စိုးဝင်း', NULL, '-', '2026-01-20 01:56:48', '2026-01-20 01:56:48', NULL, NULL, NULL, NULL, NULL),
(1895, 1789, 'ဦးသိန်းလင်း', NULL, 'ဒေါ်ကြူကြူခိုင်', NULL, '-', '2026-01-20 01:56:48', '2026-01-20 01:56:48', NULL, NULL, NULL, NULL, NULL),
(1896, 1790, 'ဦးစောသန်း', NULL, 'ဒေါ်တင်တင်ဆွေ', NULL, '-', '2026-01-20 01:56:48', '2026-01-20 01:56:48', NULL, NULL, NULL, NULL, NULL),
(1897, 1791, 'ဦးအောင်ကျော်မျိုး', NULL, 'ဒေါ်အေးအေး', NULL, '-', '2026-01-20 01:56:48', '2026-01-20 01:56:48', NULL, NULL, NULL, NULL, NULL),
(1898, 1792, 'ဦးမိုးအောင်', NULL, 'ဒေါ်ခင်သင်းမြတ်', NULL, '-', '2026-01-20 01:56:48', '2026-01-20 01:56:48', NULL, NULL, NULL, NULL, NULL),
(1899, 1793, 'ဦးမျိုးဝင်းစိုး', NULL, 'ဒေါ်မျိုးမျိုးချစ်', NULL, '-', '2026-01-20 01:56:48', '2026-01-20 01:56:48', NULL, NULL, NULL, NULL, NULL),
(1900, 1794, 'ဦးပေါက်', NULL, 'ဒေါ်ခင်ဝင်းကြည်', NULL, '-', '2026-01-20 01:56:48', '2026-01-20 01:56:48', NULL, NULL, NULL, NULL, NULL),
(1901, 1795, 'ဦးတိုးဝင်းအောင်', NULL, 'ဒေါ်ကြူကြူဝင်း', NULL, '-', '2026-01-20 01:56:48', '2026-01-20 01:56:48', NULL, NULL, NULL, NULL, NULL),
(1902, 1796, 'ဦးရဲမင်းထွန်း', NULL, 'ဒေါ်ခိုင်မာထွေး', NULL, '-', '2026-01-20 01:56:48', '2026-01-20 01:56:48', NULL, NULL, NULL, NULL, NULL),
(1903, 1797, 'ဦးကျော်မင်းထိုက်', NULL, 'ဒေါ်စုစုဌေး', NULL, '-', '2026-01-20 01:56:48', '2026-01-20 01:56:48', NULL, NULL, NULL, NULL, NULL),
(1904, 1798, 'ဦးအောင်စိုးမြင့်', NULL, 'ဒေါ်ခင်မာရီ', NULL, '-', '2026-01-20 01:56:48', '2026-01-20 01:56:48', NULL, NULL, NULL, NULL, NULL),
(1905, 1799, 'ဦးသန်းထွန်းနွဲ့', NULL, 'ဒေါ်စောကျင်သက်', NULL, '-', '2026-01-20 01:56:48', '2026-01-20 01:56:48', NULL, NULL, NULL, NULL, NULL),
(1906, 1800, 'ဦးမျိုးကျော်သူ', NULL, 'ဒေါ်မြင့်မြင့်အိ', NULL, '-', '2026-01-20 01:56:48', '2026-01-20 01:56:48', NULL, NULL, NULL, NULL, NULL),
(1907, 1801, 'ဦးအောင်ခင်', NULL, 'ဒေါ်ဝင်းမာ', NULL, '-', '2026-01-20 01:56:48', '2026-01-20 01:56:48', NULL, NULL, NULL, NULL, NULL),
(1908, 1802, 'ဦးဝင်းဝင်း', NULL, 'ဒေါ်တိုးတိုးဝေ', NULL, '-', '2026-01-20 01:56:48', '2026-01-20 01:56:48', NULL, NULL, NULL, NULL, NULL),
(1909, 1803, 'ဦးနေစိုးမိုး', NULL, 'ဒေါ်နွယ်နီလှိုင်', NULL, '-', '2026-01-20 01:56:48', '2026-01-20 01:56:48', NULL, NULL, NULL, NULL, NULL),
(1910, 1804, 'ဦးသန်းနိုင်', NULL, 'ဒေါ်သင်းသင်းဌေး', NULL, '-', '2026-01-20 01:56:48', '2026-01-20 01:56:48', NULL, NULL, NULL, NULL, NULL),
(1911, 1805, 'ဦးအောင်ချိုဆန်း', NULL, 'ဒေါ်နွယ်', NULL, '-', '2026-01-20 01:56:48', '2026-01-20 01:56:48', NULL, NULL, NULL, NULL, NULL),
(1912, 1806, 'ဦးတင်မောင်ဦး', NULL, 'ဒေါ်သင်းသင်း', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1913, 1807, 'ဦးသန်းအောင်', NULL, 'ဒေါ်ခင်မူ', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1914, 1808, 'ဦးသန်းဇော်ဦး', NULL, 'ဒေါ်ယုယုခိုင်', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1915, 1809, 'ဦးကျော်စွာမင်း', NULL, 'ဒေါ်ရင်လှ', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1916, 1810, 'ဦးသီဟပြုံး', NULL, 'ဒေါ်ကုဋေစံ', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1917, 1811, 'ဦးမင်းမင်းမိုး', NULL, 'ဒေါ်စန်းမျိုးထွန်း', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1918, 1812, 'ဦးဇော်လင်းဦး', NULL, 'ဒေါ်သင်းလဲ့ဆွေ', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1919, 1813, 'ဦးမျိုးမင်းလှိုင်', NULL, 'ဒေါ်ဝင်းရည်မွန်', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1920, 1814, 'ဦးစိုးအောင်နိုင်', NULL, 'ဒေါ်ချမ်းမြငြိမ်း', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1921, 1815, 'ဦးလှိုင်မျိုးဦး', NULL, 'ဒေါ်စန်းစန်းနိုင်', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1922, 1816, 'ဦးသန်းနိုင်ဆွေ', NULL, 'ဒေါ်‌ဌေးရီမြိုင်', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1923, 1817, 'ဦး‌ဇော်ဇော်', NULL, 'ဒေါ်သန်းသန်းရွှေ', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1924, 1818, 'ဦးဌေးမြင့်အောင်', NULL, 'ဒေါ်စန်းဝင်း', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1925, 1819, 'ဦးမောင်ကြိုင်', NULL, 'ဒေါ်ဌေးလှ', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1926, 1820, 'ဦးနိုင်ဇော်ထူး', NULL, 'ဒေါ်ဥမ္မာချို', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1927, 1821, 'ဦးဉာဏ်လင်းသိန်း', NULL, 'ဒေါ်မော်မော်နိုင်', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1928, 1822, 'ဦးဆန်းမြင့်', NULL, 'ဒေါ်မြဌေးရီ', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1929, 1823, 'ဦးအောင်ဆင့်', NULL, 'ဒေါ်လှမ', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1930, 1824, 'ဦးသောင်းမြင့်', NULL, 'ဒေါ်လှစန်းရီ', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1931, 1825, 'ဦးဟန်ဖြိုး', NULL, 'ဒေါ်မိုးမိုးဌေး', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1932, 1826, 'ဦးဖိုးတုတ်', NULL, 'ဒေါ်ဝင်းမြ', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1933, 1827, 'ဦးစိုးဝင်း', NULL, 'ဒေါ်မိုးမိုးဝင်း', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1934, 1828, 'ဦးမောင်နိုင်', NULL, 'ဒေါ်ဝေမာဌေး', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1935, 1829, 'ဦးအောင်ကျော်', NULL, 'ဒေါ်စန်းနွဲ့', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1936, 1830, 'ဦးနိုင်', NULL, 'ဒေါ်အေးသန်း', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1937, 1831, 'ဦးကြည်လှိုင်', NULL, 'ဒေါ်သီတာဝင်း', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1938, 1832, 'ဦးစန်းကို', NULL, 'ဒေါ်အမာ', NULL, '-', '2026-01-20 01:56:49', '2026-01-20 01:56:49', NULL, NULL, NULL, NULL, NULL),
(1939, 1833, 'ဦးကျော်ဌေး', NULL, 'ဒေါ်ရွှေလှ', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1940, 1834, 'ဦးစိုးမင်း', NULL, 'ဒေါ်ဝင်းဝင်းမော်', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1941, 1835, 'ဦးမြင့်တင်', NULL, 'ဒေါ်ပြုံးဌေး', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1942, 1836, 'ဦးဌေးလွင်', NULL, 'ဒေါ်ရီဌေး', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1943, 1837, 'ဦးမော်မင်း', NULL, 'ဒေါ်မာလာမြင့်', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1944, 1838, 'ဦးမြမိုးကျော်', NULL, 'ဒေါ်သင်းသင်းလှိုင်', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1945, 1839, 'ဦးသက်နိုင်', NULL, 'ဒေါ်စိုးသင်းခိုင်', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1946, 1840, 'ဦးကျော်လင်း', NULL, 'ဒေါ်ကေသီဝင်း', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1947, 1841, 'ဦးအောင်သူထွန်း', NULL, 'ဒေါ်ညိုဦး', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1948, 1842, 'ဦးမျိုးဌေး', NULL, 'ဒေါ်သင်းသင်းဆွေ', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1949, 1843, 'ဦးကျော်စိုးထိုက်', NULL, 'ဒေါ်မြမြလှိုင်', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1950, 1844, 'ဦးရာဇာ', NULL, 'ဒေါ်ခိုင်ခိုင်ဝေ', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1951, 1845, 'ဦးဇင်မင်းစိုး', NULL, 'ဒေါ်အေးသက်မွန်', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1952, 1846, 'ဦးမောင်ဌေး', NULL, 'ဒေါ်ခင်ထွေး', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1953, 1847, 'ဦးအောင်ဆွေဖြိုး', NULL, 'ဒေါ်ချိုမာဝင်း', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1954, 1848, 'ဦးမျိုးဇော်လင်း', NULL, 'ဒေါ်ညွန့်ညွန့်ဝေ', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1955, 1849, 'ဦးချစ်ကုဋေဝင်း', NULL, 'ဒေါ်ပြည့်ပြည့်ငြိမ်း', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1956, 1850, 'ဦးလှတိုး', NULL, 'ဒေါ်တင်နွဲ့', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1957, 1851, 'ဦးကျော်မင်းဦး', NULL, 'ဒေါ်မြသန်းဌေး', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1958, 1852, 'ဦးအောင်မြိုင်', NULL, 'ဒေါ်ဝေမာသန်း', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1959, 1853, 'ဦးဝင်းခိုင်', NULL, 'ဒေါ်သန်းစိန်', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1960, 1854, 'ဦးထွန်းထွန်းဝင်း', NULL, 'ဒေါ်စန်းစန်းမော်', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1961, 1855, 'ဦးမင်းရဲစိုး', NULL, 'ဒေါ်အေးမိစံ', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1962, 1856, 'ဦးစောထွန်း', NULL, 'ဒေါ်သီတာလှိုင်', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1963, 1857, 'ဦးမြင့်ကို', NULL, 'ဒေါ်အေးသင်းကြည်', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1964, 1858, 'ဦးသိန်းနိုင်', NULL, 'ဒေါ်ကြည်ကြည်ဆွေ', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1965, 1859, 'ဦးမိုးဆန်း', NULL, 'ဒေါ်သူဇာဝင်း', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1966, 1860, 'ဦးကျော်ဇင်ဝင်း', NULL, 'ဒေါ်အေးမြမွန်', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1967, 1861, 'ဦးကျော်လွင်', NULL, 'ဒေါ်ပွင့်သဲဦး', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1968, 1862, 'ဦးတိုးလွင်', NULL, '‌ဒေါ်ခင်မျိုးရီ', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1969, 1863, 'ဦးကျော်ခင်', NULL, 'ဒေါ်ကြူကြူဝင်း', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1970, 1864, 'ဦးမြင့်စန်းသိန်း', NULL, '‌ဒေါ်ဝင်းဝင်းဌေး', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1971, 1865, 'ဦးဇော်မျိုးလင်း', NULL, 'ဒေါ်စုဝါနိုင်', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1972, 1866, 'ဦးပေါစံ', NULL, 'ဒေါ်ရီရီဝင်း', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1973, 1867, 'ဦးသိန်းလွင်', NULL, 'ဒေါ်ခင်စန်းဝင်း', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1974, 1868, 'ဦးထွန်းမြင့်', NULL, '​ဒေါ်စောနွယ်', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1975, 1869, 'ဦးသိန်းထွန်းအောင်', NULL, 'ဒေါ်သန်းသန်းနွယ်', NULL, '-', '2026-01-20 01:56:50', '2026-01-20 01:56:50', NULL, NULL, NULL, NULL, NULL),
(1976, 1870, 'ဇော်နိုင်ထွန်း', NULL, 'ဒေါ်သီတာအေး', NULL, '-', '2026-01-20 01:57:05', '2026-01-20 01:57:05', NULL, NULL, NULL, NULL, NULL),
(1977, 1871, 'ဦးမျိုးအောင်', NULL, 'ဒေါ်ခင်သွယ်သွယ်ဦး', NULL, '-', '2026-01-20 01:57:05', '2026-01-20 01:57:05', NULL, NULL, NULL, NULL, NULL),
(1978, 1872, 'ဦးကျော်သူရ', NULL, 'ဒေါ်စီစီဝင်း', NULL, '-', '2026-01-20 01:57:05', '2026-01-20 01:57:05', NULL, NULL, NULL, NULL, NULL),
(1979, 1873, 'ဦးမျိုးနေဇာ', NULL, 'ဒေါ်နွဲ့ယဉ်ဝင်း', NULL, '-', '2026-01-20 01:57:05', '2026-01-20 01:57:05', NULL, NULL, NULL, NULL, NULL),
(1980, 1874, 'ဦးအောင်ကျော်ဌေး', NULL, 'ဒေါ်တင်မာထွေး', NULL, '-', '2026-01-20 01:57:05', '2026-01-20 01:57:05', NULL, NULL, NULL, NULL, NULL),
(1981, 1875, 'ဦးယုအောင်ထွန်း', NULL, 'ဒေါ်မြို့မြို့ခင်', NULL, '-', '2026-01-20 01:57:05', '2026-01-20 01:57:05', NULL, NULL, NULL, NULL, NULL),
(1982, 1876, 'ဦးကျော်ဇင်အေး', NULL, 'ဒေါ်ဝေဇင်အောင်', NULL, '-', '2026-01-20 01:57:05', '2026-01-20 01:57:05', NULL, NULL, NULL, NULL, NULL),
(1983, 1877, 'ဦးညွှန်ဝင်းအောင်', NULL, 'ဒေါ်ခင်နှင်းဆွေ', NULL, '-', '2026-01-20 01:57:05', '2026-01-20 01:57:05', NULL, NULL, NULL, NULL, NULL),
(1984, 1878, 'ဦးသန်းဌေးနိုင်', NULL, 'ဒေါ်အေးအေးမြင့်', NULL, '-', '2026-01-20 01:57:05', '2026-01-20 01:57:05', NULL, NULL, NULL, NULL, NULL),
(1985, 1879, 'ဦးကြည်မြင့်', NULL, 'ဒေါ်မြင့်မြင့်သန်း', NULL, '-', '2026-01-20 01:57:05', '2026-01-20 01:57:05', NULL, NULL, NULL, NULL, NULL),
(1986, 1880, 'ဦးထူးအောင်', NULL, 'ဒေါ်မီမီကို', NULL, '-', '2026-01-20 01:57:05', '2026-01-20 01:57:05', NULL, NULL, NULL, NULL, NULL),
(1987, 1881, 'ဦးမောင်ဌေး', NULL, 'ဒေါ်ဝင်းမြိုင်', NULL, '-', '2026-01-20 01:57:05', '2026-01-20 01:57:05', NULL, NULL, NULL, NULL, NULL),
(1988, 1882, 'ဦးမင်းမင်းထိုက်', NULL, 'ဒေါ်လှတိုး', NULL, '-', '2026-01-20 01:57:05', '2026-01-20 01:57:05', NULL, NULL, NULL, NULL, NULL),
(1989, 1883, 'ဦးဌေးလင်း', NULL, 'ဒေါ်ခင်စန်းမော်', NULL, '-', '2026-01-20 01:57:05', '2026-01-20 01:57:05', NULL, NULL, NULL, NULL, NULL),
(1990, 1884, 'ဦးစံခင်', NULL, 'ဒေါ်စန်းကြည်', NULL, '-', '2026-01-20 01:57:05', '2026-01-20 01:57:05', NULL, NULL, NULL, NULL, NULL),
(1991, 1885, 'ဦးစံခင်', NULL, 'ဒေါ်စန်းကြည်', NULL, '-', '2026-01-20 01:57:05', '2026-01-20 01:57:05', NULL, NULL, NULL, NULL, NULL),
(1992, 1886, 'ဦးသောင်းနိုင်', NULL, 'ဒေါ်သက်မေခိုင်', NULL, '-', '2026-01-20 01:57:05', '2026-01-20 01:57:05', NULL, NULL, NULL, NULL, NULL),
(1993, 1887, 'ဦးဝင်းဆန်းအောင်', NULL, '‌ဒေါ်ခင်ဝင်းမော်', NULL, '-', '2026-01-20 01:57:05', '2026-01-20 01:57:05', NULL, NULL, NULL, NULL, NULL),
(1994, 1888, 'ဦးအောင်ဆန်းဝင်း', NULL, 'ဒေါ်စန်းဌေး', NULL, '-', '2026-01-20 01:57:05', '2026-01-20 01:57:05', NULL, NULL, NULL, NULL, NULL),
(1995, 1889, 'ဦးသိန်းဇင်', NULL, 'ဒေါ်တင်နွယ်ဦး', NULL, '-', '2026-01-20 01:57:05', '2026-01-20 01:57:05', NULL, NULL, NULL, NULL, NULL),
(1996, 1890, 'ဦးစန်းနိုင်', NULL, 'ဒေါ်ညိုဦး', NULL, '-', '2026-01-20 01:57:05', '2026-01-20 01:57:05', NULL, NULL, NULL, NULL, NULL),
(1997, 1891, 'ဦးစိုးလှိုင်', NULL, 'ဒေါ်မိုးအေး', NULL, '-', '2026-01-20 01:57:05', '2026-01-20 01:57:05', NULL, NULL, NULL, NULL, NULL),
(1998, 1892, 'ဦးမျိုးမင်းထက်', NULL, 'ဒေါ်ငြိမ်းငြိမ်း', NULL, '-', '2026-01-20 01:57:05', '2026-01-20 01:57:05', NULL, NULL, NULL, NULL, NULL),
(1999, 1893, 'ဦးဇော်မင်းထွန်း', NULL, 'ဒေါ်ချောစုယဉ်', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2000, 1894, 'ဦးဝင်းမြင့်အောင်', NULL, 'ဒေါ်ခင်မာဌေး', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2001, 1895, 'ဦးခင်ဇော်', NULL, 'ဒေါ်တင်တင်မော်', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2002, 1896, 'ဦးထွန်းထွန်းဝင်း', NULL, 'ဒေါ်ကေဇင်ဦး', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2003, 1897, 'ဦးအောင်မြတ်မိုး', NULL, 'ဒေါ်မို့မို့ခင်', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2004, 1898, 'ဦးအောင်လင်း', NULL, 'ဒေါ်သန်းနှင်းဌေး', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2005, 1899, 'ဦးရာဇာ', NULL, 'ဒေါ်အေးအေးနိုင်', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2006, 1900, 'ဦးမိုးဝင်း', NULL, 'ဒေါ်ဝင်းဝင်းခိုင်', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2007, 1901, 'ဦးလင်းထိန်', NULL, 'ဒေါ်ညိုနွဲ့', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2008, 1902, 'ဦးမျိုးအောင်', NULL, 'ဒေါ်ခင်သွယ်သွယ်ဦး', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2009, 1903, 'ဦးဟန်မြင့်', NULL, 'ဒေါ်မြသိန်းထွေး', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2010, 1904, 'ဦးမြင့်နိုင်', NULL, 'ဒေါ်ဝင်းရီ', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2011, 1905, 'ဦးစိန်တိုး', NULL, 'ဒေါ်အေးမြသူဇာ', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2012, 1906, 'ဦးကျော်အေး', NULL, 'ဒေါ်ဥမ္မာ', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2013, 1907, 'ဦးအေးလွင်', NULL, 'ဒေါ်သီတာ', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2014, 1908, 'ဦးအောင်ကျော်ဝင်း', NULL, 'ဒေါ်ညွန့်စိန်', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2015, 1909, 'ဦးမောင်သန်း', NULL, 'ဒေါ်မာမာအေး', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2016, 1910, 'ဦးဇော်သန်း', NULL, 'ဒေါ်စီစီလင်း', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2017, 1911, 'ဦးမင်းနိုင်', NULL, 'ဒေါ်အုန်းရီ', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2018, 1912, 'ဦးလင်းမင်းစန်း', NULL, 'ဒေါ်မြင့်မြင့်ဝေ', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2019, 1913, 'ဦးမြို့ကြည်', NULL, 'ဒေါ်ခင်ထားဦး', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2020, 1914, 'ဦးကျော်စိုးဦး', NULL, 'ဒေါ်သိန်းသိန်းအိ', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2021, 1915, 'ဦးအောင်မျိုးမြင့်', NULL, 'ဒေါ်မာမာအောင်', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2022, 1916, 'ဦးအောင်ဆင့်', NULL, 'ဒေါ်လှမ', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2023, 1917, 'ဦးရဲဝင်း', NULL, 'ဒေါ်စန်းဝင်း', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2024, 1918, 'ဦးစိုးဝင်း', NULL, 'ဒေါ်မိုးမိုးဝင်း', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2025, 1919, 'ဦးခိုင်စိုး', NULL, 'ဒေါ်မာမာခိုင်', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2026, 1920, 'ဦးကျော်မြင့်', NULL, 'ဒေါ်အေးကြူ', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2027, 1921, 'ဦးမြင့်', NULL, 'ဒေါ်မြင့်ရီ', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2028, 1922, 'ဦးဝင်းကြိုင်', NULL, 'ဒေါ်သိန်းကြည်', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2029, 1923, 'ဦးဝင်းဦး', NULL, 'ဒေါ်ခင်ဦး', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2030, 1924, 'ဦးကိုကိုမောင်', NULL, 'ဒေါ်မြင့်မြင့်နိုင်', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2031, 1925, 'ဦးသန်းဇော်', NULL, '​ဒေါ်မာမာအေး', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2032, 1926, 'ဦးသန်းမော်', NULL, 'ဒေါ်ခင်မော်', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2033, 1927, 'ဦးစန်းဆောင်', NULL, 'ဒေါ်ကျင်နု', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2034, 1928, 'ဦးအောင်မြိုင်', NULL, 'ဒေါ်ဝင်းတင်', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2035, 1929, 'ဦးထွန်းသိန်း', NULL, 'ဒေါ်မြင့်ဌေး', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2036, 1930, 'ဦးဇော်လင်း', NULL, 'ဒေါ်စန်းစန်းညွှန့်', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2037, 1931, 'ဦးစိုးသန်း', NULL, 'ဒေါ်နီလာဝင်း', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2038, 1932, 'ဦးစောဌေး', NULL, 'ဒေါ်ခိုင်ဝင်း', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2039, 1933, 'ဦးမြင့်ခိုင်', NULL, 'ဒေါ်နုတင်', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2040, 1934, 'ဦးသန်းထိုက်', NULL, 'ဒေါ်ကြည်တင်', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2041, 1935, 'ဦးနိုင်နိုင်', NULL, 'ဒေါ်နုနုလွင်', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2042, 1936, 'ဦးစန်းယုကျော်', NULL, 'ဒေါ်အေးဝင်းမော်', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2043, 1937, 'ဦးသက်လွင်ဦး', NULL, 'ဒေါ်မိုးမြင့်', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2044, 1938, 'ဦးမြင့်ဆွေ', NULL, 'ဒေါ်ခင်မျိုးသူ', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2045, 1939, 'ဦးတင်ကြိုင်', NULL, 'ဒေါ်တင်ရေး', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2046, 1940, 'ဦးအောင်ကျော်', NULL, 'ဒေါ်စန်းနွဲ့', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2047, 1941, 'ဦးအုန်းငွေ', NULL, 'ဒေါ်နွဲ့ကြည်', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2048, 1942, 'ဦးစန်းယု', NULL, 'ဒေါ်ခင်မုန်းချစ်', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2049, 1943, 'ဦးကျော်သူ', NULL, 'ဒေါ်ပု', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2050, 1944, 'ဦးနိုင်ဌေး', NULL, 'ဒေါ်အိအိထွန်း', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2051, 1945, 'ဦးသန်းအောင်', NULL, '‌ဒေါ်ချိုဦး', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2052, 1946, 'ဦးမင်းဟန်', NULL, 'ဒေါ်သန်းသန်းဌေး', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2053, 1947, 'ဦးထွန်းအောင်', NULL, 'ဒေါ်ခင်မိုးမိုးလှိုင်', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2054, 1948, 'ဦးမျိုးအောင်', NULL, 'ဒေါ်စန္ဒာဝင်း', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2055, 1949, 'ဦးဉာဏ်ဝင်း', NULL, 'ဒေါ်စန္ဒာအေး', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2056, 1950, 'ဦးပေါ်ဦး', NULL, 'ဒေါ်တိုးတိုးရီ', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2057, 1951, 'ဦးကျော်ဌေး', NULL, 'ဒေါ်သန်းသန်းမော်', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2058, 1952, 'ဦးဝင်းမြင့်', NULL, 'ဒေါ်မိုးမိုးကြည်', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2059, 1953, 'ဦးထွန်းပိုင်(ခ) ဦးထွန်းထွန်းဝင်း', NULL, 'ဒေါ်ဆွေဆွေအေး', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2060, 1954, 'ဦးအေးမြင့်', NULL, 'ဒေါ်သီတာမြင့်', NULL, '-', '2026-01-20 01:57:06', '2026-01-20 01:57:06', NULL, NULL, NULL, NULL, NULL),
(2061, 1955, 'ဦးဝင်းလှိုင်', NULL, 'ဒေါ်ကြည်အေး', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2062, 1956, 'ဦးကြည်မြင့်', NULL, 'ဒေါ်မေသန်း', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2063, 1957, 'ဦးထွန်းဝင်း', NULL, 'ဒေါ်ယမင်းလတ်', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2064, 1958, 'ဦးမျိုးမင်း', NULL, 'ဒေါ်ဇင်မာအောင်', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2065, 1959, 'ဦးသိန်းဝင်း', NULL, 'ဒေါ်သီသီမာ', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2066, 1960, 'ဦးမင်းအောင်', NULL, 'ဒေါ်နှင်းနှင်းရီ', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2067, 1961, 'ဦးနိုင်ဝင်းဆန်း', NULL, 'ဒေါ်ခင်နှင်းယု', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2068, 1962, 'ဦးမြတ်သူ', NULL, 'ဒေါ်လဲ့လဲ့မွန်', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2069, 1963, 'ဦးဇော်ဝင်းအောင်', NULL, 'ဒေါ်ဇာဇာခိုင်', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2070, 1964, 'ဦးသန်းမင်းဇော်', NULL, 'ဒေါ်ဆွေ', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2071, 1965, 'ဦးကျော်ထွန်းဦး', NULL, 'ဒေါ်သင်းသင်းခိုင်', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2072, 1966, 'ဦးသန်းထွန်းဦး', NULL, 'ဒေါ်သီတာဦး', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2073, 1967, 'ဦးတင်ထွန်းဝင်း', NULL, 'ဒေါ်အေးဝင်း', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2074, 1968, 'ဦးအောင်သူ', NULL, 'ဒေါ်ခိုင်ခိုင်ငွေ', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2075, 1969, 'ဦးဇော်မင်းထွန်း', NULL, 'ဒေါ်ဝင်းဝင်းမွန်', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2076, 1970, 'ဦးငြိမ်းဌေး', NULL, 'ဒေါ်ခင်မာချို', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2077, 1971, 'ဦးငြိမ်းဌေး', NULL, 'ဒေါ်ခင်မာချို', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2078, 1972, 'ဦးဆန်းညွန့်', NULL, 'ဒေါ်မြင့်သန္တာ', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2079, 1973, 'ဦးဝင်းဇော်', NULL, 'ဒေါ်ယမင်းဝင်း', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2080, 1974, 'ဦးအောင်ထွန်းလင်း', NULL, 'ဒေါ်ရီရီအေး', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2081, 1975, 'ဦးအောင်ထွန်းလင်း', NULL, 'ဒေါ်ရီရီအေး', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2082, 1976, 'ဦးမြင့်ထွန်း', NULL, 'ဒေါ်နှင်းသက်', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2083, 1977, 'ဦးဝင်းကိုဦး', NULL, 'ဒေါ်ထားထားရီ', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2084, 1978, 'ဦးဝင်းဇော်ထက်', NULL, 'ဒေါ်ယုယုမော်', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2085, 1979, 'ဦးကြည်တင့်', NULL, 'ဒေါ်ညွန့်ဌေးကြည်', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2086, 1980, 'ဦးမျိုးဇော်', NULL, 'ဒေါ်တိုးရင်', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2087, 1981, 'ဦးဇော်မင်း', NULL, 'ဒေါ်ဇင်မာဝင်း', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2088, 1982, 'ဦးသန်းထွန်းဝင်း', NULL, 'ဒေါ်ခင်နွယ်', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2089, 1983, 'ဦးကံထွန်း', NULL, '‌ဒေါ်ကြည်ကြည်စိုး', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2090, 1984, 'ဦးသန်းထွေး', NULL, 'ဒေါ်ထိုက်တင်', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2091, 1985, 'ဦးအောင်ကိုဝင်း', NULL, 'ဒေါ်ဆွေဆွေလွင်', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2092, 1986, 'ဦးအောင်ကျော်မိုး', NULL, 'ဒေါ်သူဇာမြင့်', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2093, 1987, 'ဦးဇော်ဇော်အောင်', NULL, 'ဒေါ်ဆွေဆွေသင်း', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2094, 1988, 'ဦးကျော်ဦး', NULL, 'ဒေါ်တိုးတိုးဝင်း', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2095, 1989, 'ဦးဘိုးဟိန်း', NULL, 'ဒေါ်လဲလဲအေး', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2096, 1990, 'ဦးကိုကိုထွေး', NULL, 'ဒေါ်ခင်စန်းမြင့်', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2097, 1991, 'ဦးအောင်အောင်', NULL, 'ဒေါ်လွင်လွင်သန်း', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2098, 1992, 'ဦးကျော်နိုင်ဦး', NULL, 'ဒေါ်ခင်မြင့်မွန်', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2099, 1993, 'ဦးဝင်းခိုင်', NULL, 'ဒေါ်စန်း', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2100, 1994, 'ဦးတင်ဦး', NULL, 'ဒေါ်သဇင်ဦး', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2101, 1995, 'ဦးဇော်ဇော်အောင်', NULL, 'ဒေါ်ဇင်မာဝင်း', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2102, 1996, 'ဦးမောင်မောင်မြင့်', NULL, 'ဒေါ်မိုးသူဇာ', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2103, 1997, 'ဦးဇော်မင်း', NULL, 'ဒေါ်ဌေးစိန်', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2104, 1998, 'ဦးခင်မောင်သန်း', NULL, 'ဒေါ်အေးသိန်း', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2105, 1999, 'ဦးကျော်သူရ', NULL, 'ဒေါ်ဖြိုးမွန်နွယ်', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2106, 2000, 'ဦးအောင်မင်းဦး', NULL, 'ဒေါ်မြဌေး', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2107, 2001, 'ဦးရဲဝင်း', NULL, 'ဒေါ်ခင်သန်းစိုး', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2108, 2002, 'ဦးထွန်းထွန်းဝင်း', NULL, 'ဒေါ်မြမြတိုး', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2109, 2003, 'ဦးမျိုးမင်းဇော်', NULL, 'ဒေါ်သူဇာမြင့်', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2110, 2004, 'ဦးကျော်မင်း', NULL, 'ဒေါ်ဆန်းအေး', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2111, 2005, 'ဦးထွန်းမင်း', NULL, 'ဒေါ်ဆန်းဆန်းအေး', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2112, 2006, 'ဦးဌေးလွင်', NULL, 'ဒေါ်သန်းသန်းဆွေ', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2113, 2007, 'ဦးချစ်လှိုင်', NULL, 'ဒေါ်အေးကြိုင်', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2114, 2008, 'ဦးကျော်သူ', NULL, 'ဒေါ်အေးမာ', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2115, 2009, 'ဦးဌေးညွန့်', NULL, 'ဒေါ်မော်မော်ဝင်း', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2116, 2010, 'ဦးဌေးလင်းအောင်', NULL, 'ဒေါ်နွယ်ဌေး', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2117, 2011, 'ဦးတင်မျိုးအောင်', NULL, 'ဒေါ်သန္တာလင်း', NULL, '-', '2026-01-20 01:57:07', '2026-01-20 01:57:07', NULL, NULL, NULL, NULL, NULL),
(2118, 2012, 'ဦးထင်လင်းအောင်', NULL, 'ဒေါ်ဝေ', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2119, 2013, 'ဦးအောင်ဆန်း', NULL, 'ဒေါ်လတ်လတ်ဇော်', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2120, 2014, 'ဦးထွန်းနိုင်', NULL, 'ဒေါ်အေးမိုးကြိုင်', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2121, 2015, 'ဦးသက်ထွန်း', NULL, 'ဒေါ်ဌေးဌေးမော်', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2122, 2016, 'ဦးအောင်မင်းဦး', NULL, 'ဒေါ်အေးယုစန်း', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2123, 2017, 'ဦးဇော်မင်းနိုင်', NULL, 'ဒေါ်ဖြူဝါလှိုင်', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2124, 2018, 'ဦးဇော်ဝင်းလှိုင်', NULL, 'ဒေါ်ခင်စန်းဦး', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2125, 2019, 'ဦးကျော်ဦး', NULL, 'ဒေါ်ရင်ဌေး', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2126, 2020, 'ဦးချစ်သဲမောင်မောင်', NULL, 'ဒေါ်အေးပို', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2127, 2021, 'ဦးမျိုမင်း', NULL, 'ဒေါ်ခိုင်ခင်ဦး', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2128, 2022, 'ဦးဆန်းထူး', NULL, 'ဒေါ်လှလှမြင့်', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2129, 2023, 'ဦးဘိုဆန်း', NULL, 'ဒေါ်ဇင်ဇင်အောင်', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2130, 2024, 'ဦးမောင်ထွန်း', NULL, 'ဒေါ်လှလှဝေ', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2131, 2025, 'ဦးရန်အောင်', NULL, 'ဒေါ်အေးအေးသင်', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2132, 2026, 'ဦးမင်းထိုက်', NULL, 'ဒေါ်ကေသီ', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2133, 2027, 'ဦးချစ်မြိုင်', NULL, 'ဒေါ်လှတင့်', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2134, 2028, 'ဦးသိန်းနိုင်', NULL, 'ဒေါ်နီလာဝင်း', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2135, 2029, 'ဦးနေဝင်းထွန်း', NULL, 'ဒေါ်မိုးမိုးအေး', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2136, 2030, 'ဦးထွန်းဇော်', NULL, 'ဒေါ်အိအိဖြိုး', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2137, 2031, 'ဦးဇော်ထွန်း', NULL, 'ဒေါ်စိန်သိန်း', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2138, 2032, 'ဦးနွယ်နီအောင်', NULL, 'ဒေါ်နီနီဝင်း', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2139, 2033, 'ဦးဝင်းကျော်', NULL, 'ဒေါ်မာကြည်', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2140, 2034, 'ဦးမင်းအောင်', NULL, 'ဒေါ်မော်မော်', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2141, 2035, 'ဦးဝင်းစိုးထွန်း', NULL, 'ဒေါ်သိမ့်သိမ့်', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2142, 2036, 'ဦးနေလင်းထွန်း', NULL, 'ဒေါ်တင်မာဆွေ', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2143, 2037, 'ဦးဝင်းအောင်', NULL, 'ဒေါ်လေးလေးစိုး', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2144, 2038, 'ဦးညီညီအောင်', NULL, 'ဒေါ်မော်မော်ဆွေ', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2145, 2039, 'ဦးဇော်မင်း', NULL, 'ဒေါ်တင်တင်ထွေး', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2146, 2040, 'ဦးမောင်စိုး', NULL, 'ဒေါ်ငြိမ်းကြည်', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2147, 2041, 'ဦးထီမောင်', NULL, 'ဒေါ်နှင်းရွှေ', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2148, 2042, 'ဦးအေဒီဦး', NULL, 'ဒေါ်မြတ်သဇင်', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2149, 2043, 'ဦးကံကြိုင်', NULL, 'ဒေါ်တင်မိုးသူဝင်း', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2150, 2044, 'ဦးကျော်ဝင်းမင်း', NULL, 'ဒေါ်စန်းဝင်း', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2151, 2045, 'ဦးကျော်စိုးလွင်', NULL, 'ဒေါ်မင်းမင်းသန့်', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2152, 2046, 'ဦးအောင်အောင်', NULL, 'ဒေါ်လွင်လွင်ဆန်း', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2153, 2047, 'ဦးမောင်မောင်', NULL, 'ဒေါ်ဝင်းမာ', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2154, 2048, 'ဦးအောင်သန်းဦး', NULL, 'ဒေါ်စန်းဦး', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2155, 2049, 'ဦးမျိုးမင်း', NULL, 'ဒေါ်ထားထားဝင်း', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2156, 2050, 'ဦးမျိုးလင်း', NULL, 'ဒေါ်ဆွေနွယ်ထွန်း', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2157, 2051, 'ဦးသက်နိုင်ဦး', NULL, 'ဒေါ်ဌေးဌေး', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2158, 2052, 'ဦးမျိုးဝင်း', NULL, 'ဒေါ်သင်းသင်းကြည်', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2159, 2053, 'ဦးကျော်စိုး', NULL, 'ဒေါ်အေးသန္တာဝင်း', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2160, 2054, 'ဦးဝင်းမြင့်ကျော်', NULL, 'ဒေါ်ကလျာဆွေ', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2161, 2055, 'ဦးလှိုင်မြင့်ထွန်း', NULL, 'ဒေါ်တင်တင်လင်း', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2162, 2056, 'ဦးခင်ဇော်', NULL, 'ဒေါ်ခင်ဇာဇာလှိုင်', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2163, 2057, 'ဦးဇော်လွင်မင်း', NULL, 'ဒေါ်စိုးစိုး', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2164, 2058, 'ဦးစောမောင်မောင်', NULL, 'ဒေါ်ဖြူဖြူအေး', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2165, 2059, 'ဦးအောင်စိုးမင်း', NULL, 'ဒေါ်လဲ့လဲ့ဝင်း', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2166, 2060, 'ဦးတင်မျိုးကြည်', NULL, 'ဒေါ်နွဲ့', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2167, 2061, 'ဦးမိုးကျော်', NULL, 'ဒေါ်ဝေဝေထွန်း', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2168, 2062, 'ဦးယဉ်မင်းလတ်', NULL, 'ဒေါ်မြတ်သူ', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2169, 2063, 'ဦးသိန်းကို', NULL, 'ဒေါ်နှင်းနှင်းဌေး', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2170, 2064, 'ဦးသစ်လွင်', NULL, 'ဒေါ်နုနုလှိုင်', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2171, 2065, 'ဦးအောင်ခိုင်ဝင်း', NULL, 'ဒေါ်အိအိစိုး', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2172, 2066, 'ဦးပြေငြိမ်းထွန်း', NULL, 'ဒေါ်စန်းစန်းဌေး', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2173, 2067, 'ဦးအောင်နိုင်', NULL, 'ဒေါ်ခိုင်ဝင်း', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2174, 2068, 'ဦးကြည်စိုး', NULL, 'ဒေါ်ဇင်', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2175, 2069, 'ဦးဖြိုးဝေ', NULL, 'ဒေါ်သင်းဝါ', NULL, '-', '2026-01-20 01:57:08', '2026-01-20 01:57:08', NULL, NULL, NULL, NULL, NULL),
(2176, 2070, 'ဦးအောင်ကျော်သူ', NULL, 'နော်အေးသန္တာအောင်', NULL, '-', '2026-01-20 01:58:56', '2026-01-20 01:58:56', NULL, NULL, NULL, NULL, NULL),
(2177, 2071, 'ဦးအောင်ကိုဦး', NULL, 'ဒေါ်ခိုင်ဝေဇင်', NULL, '-', '2026-01-20 01:58:56', '2026-01-20 01:58:56', NULL, NULL, NULL, NULL, NULL),
(2178, 2072, 'ဦးခိုင်ဇော်ဝင်းသိန်း', NULL, 'ဒေါ်စုရည်ထိုက်', NULL, '-', '2026-01-20 01:58:56', '2026-01-20 01:58:56', NULL, NULL, NULL, NULL, NULL),
(2179, 2073, 'ဦးသိန်းလင်း', NULL, 'ဒေါ်ဥမ္မာမြင့်', NULL, '-', '2026-01-20 01:58:56', '2026-01-20 01:58:56', NULL, NULL, NULL, NULL, NULL),
(2180, 2074, 'ဦးသိန်းဦး', NULL, 'ဒေါ်မော်မော်အောင်', NULL, '-', '2026-01-20 01:58:56', '2026-01-20 01:58:56', NULL, NULL, NULL, NULL, NULL),
(2181, 2075, 'ဦးသန်းထွန်း', NULL, 'ဒေါ်မြင့်မြင့်သန်း', NULL, '-', '2026-01-20 01:58:56', '2026-01-20 01:58:56', NULL, NULL, NULL, NULL, NULL),
(2182, 2076, 'ဦးဝင်းထွန်း', NULL, 'ဒေါ်သင်းသင်းဝေ', NULL, '-', '2026-01-20 01:58:56', '2026-01-20 01:58:56', NULL, NULL, NULL, NULL, NULL),
(2183, 2077, 'ဦးဇော်လင်းနောင်', NULL, 'ဒေါ်ကြူကြူမြင့်', NULL, '-', '2026-01-20 01:58:56', '2026-01-20 01:58:56', NULL, NULL, NULL, NULL, NULL),
(2184, 2078, 'ဦးဇေယျာလင်း', NULL, 'ဒေါ်မိုးမိုးအေး', NULL, '-', '2026-01-20 01:58:56', '2026-01-20 01:58:56', NULL, NULL, NULL, NULL, NULL),
(2185, 2079, 'စရန်နောင်ထွေး', NULL, 'ဒေါ်ဇာခြည်ဝင်း', NULL, '-', '2026-01-20 01:58:56', '2026-01-20 01:58:56', NULL, NULL, NULL, NULL, NULL),
(2186, 2080, 'ဦးကျော်ဇေယျ', NULL, 'ဒေါ်မြင့်မြင့်အောင်', NULL, '-', '2026-01-20 01:58:56', '2026-01-20 01:58:56', NULL, NULL, NULL, NULL, NULL),
(2187, 2081, 'ဦးဝင်းမြင့်', NULL, 'ဒေါ်ကြည်ညွန့်', NULL, '-', '2026-01-20 01:58:56', '2026-01-20 01:58:56', NULL, NULL, NULL, NULL, NULL),
(2188, 2082, 'ဦးဝင်းစိုး', NULL, 'ဒေါ်မေရှင်း', NULL, '-', '2026-01-20 01:58:56', '2026-01-20 01:58:56', NULL, NULL, NULL, NULL, NULL),
(2189, 2083, 'ဦးမင်းသိန်း', NULL, 'ဒေါ်တင်တင်အုန်း', NULL, '-', '2026-01-20 01:58:56', '2026-01-20 01:58:56', NULL, NULL, NULL, NULL, NULL),
(2190, 2084, 'ဦးအောင်မိုးကျော်', NULL, 'ဒေါ်မူမူခိုင်', NULL, '-', '2026-01-20 01:58:56', '2026-01-20 01:58:56', NULL, NULL, NULL, NULL, NULL);

-- --------------------------------------------------------

--
-- Table structure for table `syllabi`
--

CREATE TABLE `syllabi` (
  `id` bigint UNSIGNED NOT NULL,
  `syllabus_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `syllabus_file_path` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `class_id` int UNSIGNED NOT NULL,
  `course_id` int UNSIGNED NOT NULL,
  `session_id` int UNSIGNED NOT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `syllabi`
--

INSERT INTO `syllabi` (`id`, `syllabus_name`, `syllabus_file_path`, `class_id`, `course_id`, `session_id`, `created_at`, `updated_at`) VALUES
(1, 'မြန်မာစာ', 'upload/syllabus/684b0bc2b1dff.png', 1, 1, 1, '2025-06-12 03:47:54', '2025-06-12 03:47:54'),
(2, 'မြန်မာစာ', 'upload/syllabus/6851902c41a9c.png', 1, 1, 1, '2025-06-17 02:26:28', '2025-06-17 02:26:28'),
(3, 'မြန်မာစာ', 'upload/syllabus/685199bd5ae50.png', 1, 1, 1, '2025-06-17 03:07:17', '2025-06-17 03:07:17'),
(4, 'မြန်မာစာ 3', 'upload/syllabus/685199dab0393.pdf', 1, 1, 1, '2025-06-17 03:07:46', '2025-06-17 03:07:46'),
(5, 'မြန်မာစာ 3', 'upload/syllabus/6856660165002.pdf', 1, 1, 1, '2025-06-20 18:27:53', '2025-06-20 18:27:53'),
(6, 'သင်ရိုးညွန်းစာအုပ် for Grade-6', 'upload/syllabus/689aeb9e321e6.pdf', 6, 6, 1, '2025-08-11 18:22:06', '2025-08-11 18:22:06'),
(7, 'သင်ရိုးညွန်းစာအုပ် for Grade-7', 'public/upload/syllabus/689af407ee9e4.pdf', 7, 15, 1, '2025-08-11 18:57:59', '2025-08-11 18:57:59'),
(8, 'သင်ရိုးညွန်းစာအုပ် for Grade-8', 'public/upload/syllabus/689afa1749460.pdf', 6, 5, 1, '2025-08-11 19:23:51', '2025-08-11 19:23:51'),
(9, 'Speaking', 'public/upload/syllabus/689d6a51c60e1.pdf', 6, 6, 1, '2025-08-13 15:47:13', '2025-08-13 15:47:13');

-- --------------------------------------------------------

--
-- Table structure for table `teacher_lecture_fees_payments`
--

CREATE TABLE `teacher_lecture_fees_payments` (
  `id` bigint UNSIGNED NOT NULL,
  `teacher_id` bigint UNSIGNED NOT NULL,
  `class_id` bigint UNSIGNED DEFAULT NULL,
  `amount` decimal(10,2) NOT NULL,
  `payment_for` varchar(7) COLLATE utf8mb4_unicode_ci NOT NULL,
  `payment_date` date NOT NULL,
  `payment_method` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `fees_status` text COLLATE utf8mb4_unicode_ci NOT NULL,
  `remarks` text COLLATE utf8mb4_unicode_ci,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- --------------------------------------------------------

--
-- Table structure for table `townships`
--

CREATE TABLE `townships` (
  `id` bigint UNSIGNED NOT NULL,
  `township_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `created_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  `updated_at` timestamp NULL DEFAULT NULL,
  `distinct_id` bigint UNSIGNED NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `townships`
--

INSERT INTO `townships` (`id`, `township_name`, `created_at`, `updated_at`, `distinct_id`) VALUES
(74, 'မြဝတီ', '2026-01-12 06:03:35', '2026-01-12 06:03:35', 43),
(75, 'ကော့ကရိတ်', '2026-01-12 06:03:51', '2026-01-12 06:03:51', 44),
(76, 'ဟားခါး', '2026-01-12 06:04:10', '2026-01-12 06:04:10', 45),
(77, 'ဖလမ်း', '2026-01-19 17:02:51', '2026-01-19 10:32:51', 70),
(78, 'တီးတိန်', '2026-01-19 16:35:08', '2026-01-19 10:05:08', 71),
(79, 'မုဒုံ', '2026-01-12 06:05:09', '2026-01-12 06:05:09', 47),
(80, 'သထုံ', '2026-01-12 06:05:26', '2026-01-12 06:05:26', 48),
(81, 'ဆီဆိုင်', '2026-01-12 06:05:53', '2026-01-12 06:05:53', 49),
(83, 'ဟိုပုံး', '2026-01-12 06:06:22', '2026-01-12 06:06:22', 49),
(84, 'မူဆယ်', '2026-01-12 06:06:39', '2026-01-12 06:06:39', 50),
(85, 'ကလေး', '2026-01-12 06:06:59', '2026-01-12 06:06:59', 51),
(86, 'ကသာ', '2026-01-12 06:07:25', '2026-01-12 06:07:25', 52),
(87, 'စစ်ကိုင်း', '2026-01-12 06:07:42', '2026-01-12 06:07:42', 53),
(88, 'ရွှေဘို', '2026-01-12 06:08:04', '2026-01-12 06:08:04', 54),
(89, 'မုံရွာ', '2026-01-20 07:44:28', '2026-01-20 01:14:28', 55),
(90, 'တမူး', '2026-01-12 06:08:43', '2026-01-12 06:08:43', 56),
(91, 'မြိတ်', '2026-01-12 06:08:59', '2026-01-12 06:08:59', 57),
(92, 'ထားဝယ်', '2026-01-12 06:09:12', '2026-01-12 06:09:12', 58),
(93, 'ပြည်', '2026-01-12 06:09:27', '2026-01-12 06:09:27', 59),
(94, 'မကွေး', '2026-01-12 06:09:42', '2026-01-12 06:09:42', 60),
(95, 'ပခုက္ကူ', '2026-01-12 06:10:01', '2026-01-12 06:10:01', 60),
(96, 'ပြည်ကြီးတံခွန်', '2026-01-12 06:10:19', '2026-01-12 06:10:19', 61),
(98, 'ပလက်ဝမြို့', '2026-01-12 06:10:57', '2026-01-12 06:10:57', 46),
(99, 'ပြင်ဦးလွင်', '2026-01-20 07:53:22', '2026-01-20 01:23:22', 72),
(100, 'လှိုင်သာယာ', '2026-01-12 06:11:28', '2026-01-12 06:11:28', 64),
(101, 'သန်လျင်', '2026-01-12 06:11:42', '2026-01-12 06:11:42', 65),
(102, 'ကျောက်တန်း', '2026-01-12 06:12:02', '2026-01-12 06:12:02', 65),
(103, 'ဒလ', '2026-01-12 06:12:17', '2026-01-12 06:12:17', 66),
(105, 'သာကေတ', '2026-01-12 06:12:36', '2026-01-12 06:12:36', 67),
(106, 'ဒဂုံတောင်', '2026-01-12 06:13:40', '2026-01-12 06:13:40', 68),
(107, 'ဟင်္သာတ', '2026-01-12 06:13:52', '2026-01-12 06:13:52', 69),
(109, 'အောင်မြေသာဇံ', '2026-01-20 00:54:42', '2026-01-20 00:54:42', 72);

-- --------------------------------------------------------

--
-- Table structure for table `users`
--

CREATE TABLE `users` (
  `id` bigint UNSIGNED NOT NULL,
  `first_name` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `last_name` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `username` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `gender` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `nationality` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `phone` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `address` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `education` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `school_registered_year` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `photo` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `birthday` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `blood_type` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `religion` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `role` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `email_verified_at` timestamp NULL DEFAULT NULL,
  `password` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `remember_token` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `created_at` timestamp NULL DEFAULT NULL,
  `updated_at` timestamp NULL DEFAULT NULL,
  `teacher_fees` decimal(18,2) DEFAULT '0.00',
  `teacher_level` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `city_id` bigint UNSIGNED DEFAULT NULL,
  `township_id` bigint UNSIGNED DEFAULT NULL,
  `trc` text COLLATE utf8mb4_unicode_ci,
  `remarks` text COLLATE utf8mb4_unicode_ci,
  `student_height` text COLLATE utf8mb4_unicode_ci,
  `is_stay_hostel` tinyint(1) DEFAULT '0',
  `is_take_ferry` tinyint(1) DEFAULT '0',
  `distinct_geo` text COLLATE utf8mb4_unicode_ci,
  `division` text COLLATE utf8mb4_unicode_ci,
  `nrc` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `school_info_id` bigint DEFAULT NULL,
  `is_remember_me` tinyint DEFAULT '0',
  `signin_attempts` int DEFAULT '0',
  `is_locked` bit(1) DEFAULT b'0',
  `is_signin_active` bit(1) DEFAULT b'0'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `users`
--

INSERT INTO `users` (`id`, `first_name`, `last_name`, `username`, `gender`, `nationality`, `phone`, `address`, `education`, `school_registered_year`, `photo`, `birthday`, `blood_type`, `religion`, `role`, `email_verified_at`, `password`, `remember_token`, `created_at`, `updated_at`, `teacher_fees`, `teacher_level`, `city_id`, `township_id`, `trc`, `remarks`, `student_height`, `is_stay_hostel`, `is_take_ferry`, `distinct_geo`, `division`, `nrc`, `school_info_id`, `is_remember_me`, `signin_attempts`, `is_locked`, `is_signin_active`) VALUES
(1, 'ADMIN', 'ADMIN', 'admin', 'male', 'MYANMAR', '01771519627', 'ygn', NULL, '', NULL, NULL, NULL, NULL, 'Admin', NULL, '$2y$12$tiHH4cJ9MRJVebR0sj.NZOC2ZjDqdPwwIagemsZgiSS9DKEVxy46u', NULL, '2025-06-12 03:34:03', '2025-07-24 13:29:02', 0.00, NULL, NULL, NULL, NULL, NULL, NULL, 0, 0, NULL, NULL, NULL, NULL, 0, 0, b'0', b'0'),
(95, 'မစည်းဇိမ်ထက်', 'Ma Si Zain Htet', 'G8-032', 'Female', NULL, '09790790172', 'အမှတ်(2)', NULL, NULL, '/public/upload/student/689dbe340c10c.jpg', '2011-07-19', NULL, NULL, 'Student', NULL, '$2y$12$UMGj3BiInhuLQ6grEeJgQ.XXKeaxGzSSOwu7WRu0hD6ZMlNrv/4cG', NULL, '2025-08-13 21:45:08', '2025-08-13 21:45:08', 0.00, NULL, 5, 6, NULL, NULL, '-', 0, 0, 'bamar', 'naypyitaw', NULL, NULL, 0, 0, b'0', b'0'),
(96, 'မဝင့်ယမုံခင်', 'Ma Wutt Yamone Khin', 'G8-033', 'Female', NULL, '09891638890', 'ရေတာရှည်', NULL, NULL, '/public/upload/student/689dbef39401e.jpg', '2011-02-16', NULL, NULL, 'Student', NULL, '$2y$12$dfS2b4ZQ6W7xE6gu104PxOspJjg.teBcP0ynTvTq2j2KFRyTq4yV2', NULL, '2025-08-13 21:48:19', '2025-08-13 21:48:19', 0.00, NULL, 5, 6, NULL, NULL, '-', 0, 0, 'bamar', 'naypyitaw', NULL, NULL, 0, 0, b'0', b'0'),
(97, 'မောင်ပိုင်ဖြိုးသီဟ', 'Mg Paing Phyo Thiha', 'G10-034', 'Male', NULL, '09783342989', 'အမှတ်(၅)', NULL, NULL, '/public/upload/student/689d97b8d1333.jpg', '2010-06-25', NULL, NULL, 'Student', NULL, '$2y$12$UT7XSwzglUDhsp80I1/HPenAf6UCgkwlcUnJGwqwVfC4lqQ4cSvG6', NULL, '2025-08-14 14:06:57', '2025-09-02 21:51:24', 0.00, NULL, 5, 6, NULL, NULL, '-', 0, 0, 'bamar', 'naypyitaw', NULL, NULL, 0, 0, b'0', b'0'),
(98, 'မောင်ဝိုင်းနဒီလင်းမောင်', 'Mg Wine Nadi Lin Mg', 'G10-035', 'Male', NULL, '09777959748', 'အမှတ်(၄)', NULL, NULL, '/public/upload/student/689ea5bc1eb38.jpg', '2010-05-20', NULL, NULL, 'Student', NULL, '$2y$12$xc05Ab2SgFp4SjwN5VUZEewIkbXXbXnsaaWPM2gC3BTzU2pfMd6na', NULL, '2025-08-14 14:13:00', '2025-08-14 14:13:00', 0.00, NULL, 5, 6, NULL, NULL, '-', 0, 0, 'bamar', 'naypyitaw', NULL, NULL, 0, 0, b'0', b'0'),
(99, 'မောင်လွင်ဖုန်းပိုင်', 'Mg Lwin Phone Paing', 'G10-036', 'Male', NULL, '09989484015', 'အမှတ် 6၊ လယ်ဝေးမြို့။', NULL, NULL, NULL, '2010-03-10', NULL, NULL, 'Student', NULL, '$2y$12$avuhx/DXY5sS2tvbTHLivOiiIimFFOshfykT1y1TX8guKUHMaWVxS', NULL, '2025-08-14 14:20:34', '2025-08-14 14:24:42', 0.00, NULL, 5, 6, NULL, NULL, '-', 0, 0, 'bamar', 'naypyitaw', NULL, NULL, 0, 0, b'0', b'0'),
(100, 'မောင်လှမျိုးပိုင်', 'Mg Hla Myo Paing', 'G10-037', 'Male', NULL, '-', 'အမှတ်-၆  လယ်ဝေးမြို့', NULL, NULL, '/public/upload/student/689ea8503d86f.jpg', '2010-03-10', NULL, NULL, 'Student', NULL, '$2y$12$5QskhiK.97gxSMJpbFFROeY8bVs2klVlTgwtNMjSj7QobOQ5.AE8q', NULL, '2025-08-14 14:24:00', '2025-08-14 14:24:00', 0.00, NULL, 5, 6, NULL, NULL, '-', 0, 0, 'bamar', 'naypyitaw', NULL, NULL, 0, 0, b'0', b'0'),
(101, 'မအေးချမ်းမြင့်မိုရ်', 'Ma Aye Cham Myint Mo', 'G10-041', 'Female', NULL, '09420780320', 'အမှတ်(၄)', NULL, NULL, '/public/upload/student/689eaae2dd7c7.jpg', '2010-03-21', NULL, NULL, 'Student', NULL, '$2y$12$/LgtL0g0xgXq6b9JfJN9LeE9yWq5WK7A4PKoto.i978N73J3XUbQC', NULL, '2025-08-14 14:34:59', '2025-08-14 14:34:59', 0.00, NULL, 5, 6, NULL, NULL, '-', 0, 0, 'bamar', 'naypyitaw', NULL, NULL, 0, 0, b'0', b'0'),
(102, 'မပြည့်မို့မို့', 'Ma Pyae Moh Moh', 'G10-043', 'Male', NULL, '09457037626', 'အမှတ်(2)', NULL, NULL, '/public/upload/student/689eaba48b134.jpg', '2010-02-25', NULL, NULL, 'Student', NULL, '$2y$12$aCBh.IPYfPOoGmRFSuN4r.LQVjXKWdT07BE63rIf2JV0xwFKJvgDO', NULL, '2025-08-14 14:38:12', '2025-08-14 14:38:12', 0.00, NULL, 5, 6, NULL, NULL, '-', 0, 0, 'bamar', 'naypyitaw', NULL, NULL, 0, 0, b'0', b'0'),
(103, 'မအင်ကြင်းမြတ်ပုံ', 'Ma Engyin Myat Pone', 'G10-045', 'Female', NULL, '09 403723756', 'အမှတ် ၁  လယ်ဝေးမြို့။', NULL, NULL, '/public/upload/student/689eaca2c9679.jpg', '2010-06-13', NULL, NULL, 'Student', NULL, '$2y$12$jq3OkXitYVHqdZRc2bM6yO7epYSi2cKaLQxJHxiZOL8lfZDkVxnh6', NULL, '2025-08-14 14:42:27', '2025-08-14 14:42:27', 0.00, NULL, 5, 6, NULL, NULL, '-', 0, 0, 'bamar', 'naypyitaw', NULL, NULL, 0, 0, b'0', b'0'),
(104, 'မောင်အောင်ကျော်ခန့်', 'Mg Aung Kyaw Khant', 'G10-049', 'Male', NULL, '09752955940', 'သက္ကယ်ချင်း', NULL, NULL, '/public/upload/student/689eaddebb46e.jpg', '2010-06-20', NULL, NULL, 'Student', NULL, '$2y$12$ayFnq9IA/5bzGR0cJQ1dkOJCOrHzd54Vhzhv0JHYSwgF0fdpH/QiS', NULL, '2025-08-14 14:47:43', '2025-08-14 14:47:43', 0.00, NULL, 5, 6, NULL, NULL, '-', 0, 0, 'bamar', 'naypyitaw', NULL, NULL, 0, 0, b'0', b'0'),
(105, 'မောင်ကျော်သူရိန်ထက်', 'Mg Kyaw Thurain Htet', 'G10-038', 'Male', NULL, '09795845346', 'ရန်ကုန်', NULL, NULL, '/public/upload/student/689ee6741eb58.jpg', '2010-05-10', NULL, NULL, 'Student', NULL, '$2y$12$nMi6GfcW949mCTLnWjqSC.pHmYxMOXYSGEfV3YBZoh5SW.vKQ5sCm', NULL, '2025-08-14 18:49:08', '2025-08-14 18:49:08', 0.00, NULL, 3, 15, NULL, NULL, '-', 0, 0, 'bamar', 'yangon', NULL, NULL, 0, 0, b'0', b'0'),
(106, 'မောင်ဘုန်းမြတ်ပိုင်စိုး', 'Mg Bhone Myat Paing Soe', 'G11-051', 'Male', NULL, '09263333154', 'အောင်းကုန်း', NULL, NULL, NULL, '2008-10-02', NULL, NULL, 'Student', NULL, '$2y$12$c0OJfrELFm1tz.nc2XJDBOAnAAGsZ8EAs0ktOEugrab/Egl5f5kU6', NULL, '2025-08-14 18:58:28', '2025-08-14 18:58:28', 0.00, NULL, 5, 11, NULL, NULL, '-', 0, 0, 'bamar', 'naypyitaw', NULL, NULL, 0, 0, b'0', b'0'),
(107, 'မထူးဝင့်ထည်ဝါ', 'Ma Htoo Wint Htal War', 'G11-055', 'Female', NULL, '09263333154', 'ရန်ကုန်', NULL, NULL, NULL, '2009-02-21', NULL, NULL, 'Student', NULL, '$2y$12$EjcJriALROqUkhgFprC5y.aW1v8UinagjeYPWlNUH6V0oz.VgPDpO', NULL, '2025-08-14 19:04:27', '2025-08-14 19:04:27', 0.00, NULL, 3, 15, NULL, NULL, '-', 0, 0, 'bamar', 'yangon', NULL, NULL, 0, 0, b'0', b'0'),
(108, 'မဆုလာဘ်ပြည့်', 'Ma Hsu Luck Pyae', 'G11-057', 'Female', NULL, '09983824117', 'အမှတ် ၂ ၊ လယ်ဝေးမြို့။', NULL, NULL, '/public/upload/student/689eeae4aad43.jpg', '2009-06-09', NULL, NULL, 'Student', NULL, '$2y$12$meZyLBTDyahrz0MIUewKEuVmgWESwHsAIiH/dY7zVy7HmAXXTyNdi', NULL, '2025-08-14 19:08:04', '2025-08-14 19:08:04', 0.00, NULL, 5, 6, NULL, NULL, '-', 0, 0, 'bamar', 'naypyitaw', NULL, NULL, 0, 0, b'0', b'0'),
(109, 'မပိုးကြာဖြူ', 'Ma Poe Kyar Phyu', 'G11-058', 'Female', NULL, '09692114706', 'အမှတ် (၁)', NULL, NULL, '/public/upload/student/689eeba1b1ca2.jpg', '2008-10-23', NULL, NULL, 'Student', NULL, '$2y$12$ngv6Ld/32yLFiaYuO2jaGu7WcREM.Z/33iQ4wcp8ZT7lk3jX0UdY6', NULL, '2025-08-14 19:11:14', '2025-08-14 19:11:14', 0.00, NULL, 5, 6, NULL, NULL, '-', 0, 0, 'bamar', 'naypyitaw', NULL, NULL, 0, 0, b'0', b'0'),
(110, 'မမေဇင်ကျော်', 'Ma May Zin Kyaw', 'G11-059', 'Female', NULL, '09420730360', 'ဇမ္ဗူသီရီ', NULL, NULL, '/public/upload/student/689eec5890b06.jpg', '2008-01-17', NULL, NULL, 'Student', NULL, '$2y$12$c2RTRFiMt29yjnuVbHNmwO72GsdyYzDJybHazU7VPibKAdqtIXt0m', NULL, '2025-08-14 19:14:16', '2025-08-14 19:14:16', 0.00, NULL, 5, 3, NULL, NULL, '-', 0, 0, 'bamar', 'naypyitaw', NULL, NULL, 0, 0, b'0', b'0'),
(111, 'မောင်ကောင်းဆက်သန့်', 'Mg Kaung sett That', 'G12-060', 'Male', NULL, '09429325829', 'အမှတ် ၅၊ လယ်ဝေးမြို့။', NULL, NULL, '/public/upload/student/689ef3f461a93.jpg', '2008-06-14', NULL, NULL, 'Student', NULL, '$2y$12$c35yjxfJyIByyN/Vn3rjmOspmxl2SlQstCWYTCEcG6x2dbQhnABYu', NULL, '2025-08-14 19:46:44', '2025-08-14 19:46:44', 0.00, NULL, 5, 6, NULL, NULL, '-', 0, 0, 'bamar', 'naypyitaw', NULL, NULL, 0, 0, b'0', b'0'),
(112, 'မောင်သော်ဇင်ထွန်း', 'Mg Thaw Zin Htun', 'G12-065', 'Male', NULL, '09-790392488', 'အမှတ်(၆)  လယ်ဝေးမြို့', NULL, NULL, NULL, '2008-01-10', NULL, NULL, 'Student', NULL, '$2y$12$r2MFSygDJef2jBmJXFXrEeZfLX.b92xga5oTfjmijt6LntuBBj.xa', NULL, '2025-08-14 19:50:00', '2025-08-14 21:38:10', 0.00, NULL, 5, 6, NULL, NULL, '-', 0, 0, 'bamar', 'naypyitaw', NULL, NULL, 0, 0, b'0', b'0'),
(113, 'မောင်ချမ်းငြိမ်းအောင်', 'Mg Cham Nyein Aung', 'G12-066', 'Male', NULL, '09790392488', 'မရမ်းကုန်း', NULL, NULL, NULL, '2006-10-17', NULL, NULL, 'Student', NULL, '$2y$12$1ejRNvB4JImwcBWnqggk4O4oEJpBo1loadI74RLq6KXQdrNKjhai.', NULL, '2025-08-14 20:00:37', '2025-08-14 20:00:37', 0.00, NULL, 3, 15, NULL, NULL, '-', 0, 0, 'bamar', 'yangon', NULL, NULL, 0, 0, b'0', b'0'),
(114, 'မောင်ရဲမာန်ခန့်', 'Mg Yell Mhan Khant', 'G12-073', 'Male', NULL, '09452341050', 'အမှတ်(7)', NULL, NULL, '/public/upload/student/689f03524c62d.jpg', '2007-09-19', NULL, NULL, 'Student', NULL, '$2y$12$Ri2kdmflyZqqKYpp9u.2.O1XrVCbyI8090yBJ4Atwu4RTCJqv0SY2', NULL, '2025-08-14 20:52:18', '2025-08-14 20:52:18', 0.00, NULL, 5, 6, NULL, NULL, '-', 0, 0, 'bamar', 'naypyitaw', NULL, NULL, 0, 0, b'0', b'0'),
(115, 'မောင်မင်းသန့်ကို', 'Mg Min Thant Ko', 'G12-074', 'Male', NULL, '09979577982', 'အမှတ်(၄)', NULL, NULL, '/public/upload/student/689f04bd96220.jpg', '2006-05-13', NULL, NULL, 'Student', NULL, '$2y$12$rSyQTbT2VChJ3ol/0kY5U.qLSRMiI0.6WKGA42B87eLCu2C/crEei', NULL, '2025-08-14 20:58:21', '2025-08-14 20:58:21', 0.00, NULL, 5, 6, NULL, NULL, '-', 0, 0, 'bamar', 'naypyitaw', NULL, NULL, 0, 0, b'0', b'0'),
(142, 'Zin Pwint', 'my last name', 'zinpwint', 'm', NULL, '09787776666777', 'Yangon', 'BE', NULL, NULL, '2002-11-04', NULL, NULL, '3', NULL, '$2y$12$2KOlNRMXgFohWO.oPLxLzuqip6Y9Sij/4KgqWoL/xu24EOpOGFJWm', NULL, '2025-11-04 14:29:47', '2025-11-04 14:29:47', 500000.00, 'အလယ်တန်းပြ', NULL, NULL, NULL, NULL, NULL, 0, 0, NULL, NULL, '10/taphaya(N)1233444', NULL, 0, 0, b'0', b'0'),
(152, 'AMK', 'AMK', 'AMK', 'Male', NULL, '09783342989', 'အမှတ် (၅) လယ်ဝေးမြို့။', NULL, NULL, NULL, NULL, NULL, NULL, 'Staff', NULL, '$2y$12$U4z6PV/oLJ1A.EVpKVzpXu7.RgrbypMDQ36yPbknA7eMHWLOiEBze', NULL, '2025-11-19 08:29:50', '2025-11-19 08:29:50', 600000.00, 'ကျောင်းဝန်ထမ်း', 3, 15, 'AMK-101', 'NK', NULL, 0, 0, NULL, NULL, NULL, NULL, 0, 0, b'0', b'0');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `academic_settings`
--
ALTER TABLE `academic_settings`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `assessment_criteria`
--
ALTER TABLE `assessment_criteria`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `criteria_name` (`criteria_name`);

--
-- Indexes for table `assigned_teachers`
--
ALTER TABLE `assigned_teachers`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `assignments`
--
ALTER TABLE `assignments`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `attendances`
--
ALTER TABLE `attendances`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `attendances_staff`
--
ALTER TABLE `attendances_staff`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `cache`
--
ALTER TABLE `cache`
  ADD PRIMARY KEY (`key`);

--
-- Indexes for table `cache_locks`
--
ALTER TABLE `cache_locks`
  ADD PRIMARY KEY (`key`);

--
-- Indexes for table `chapter_end_types`
--
ALTER TABLE `chapter_end_types`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `chapter_end_name` (`chapter_end_name`),
  ADD KEY `idx_display_order` (`display_order`),
  ADD KEY `idx_created_at` (`created_at`);

--
-- Indexes for table `cities`
--
ALTER TABLE `cities`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `courses`
--
ALTER TABLE `courses`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `daily_cprs`
--
ALTER TABLE `daily_cprs`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `distincts`
--
ALTER TABLE `distincts`
  ADD PRIMARY KEY (`id`),
  ADD KEY `distincts_retions_states_id` (`regions_state_id`);

--
-- Indexes for table `events`
--
ALTER TABLE `events`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `exams`
--
ALTER TABLE `exams`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `exam_rules`
--
ALTER TABLE `exam_rules`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `failed_jobs`
--
ALTER TABLE `failed_jobs`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `failed_jobs_uuid_unique` (`uuid`);

--
-- Indexes for table `final_marks`
--
ALTER TABLE `final_marks`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `grade_rules`
--
ALTER TABLE `grade_rules`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `grading_systems`
--
ALTER TABLE `grading_systems`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `jobs`
--
ALTER TABLE `jobs`
  ADD PRIMARY KEY (`id`),
  ADD KEY `jobs_queue_index` (`queue`);

--
-- Indexes for table `job_batches`
--
ALTER TABLE `job_batches`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `marks`
--
ALTER TABLE `marks`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `menus`
--
ALTER TABLE `menus`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `menu_permissions`
--
ALTER TABLE `menu_permissions`
  ADD PRIMARY KEY (`id`),
  ADD KEY `menu_id` (`menu_id`);

--
-- Indexes for table `migrations`
--
ALTER TABLE `migrations`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `model_has_permissions`
--
ALTER TABLE `model_has_permissions`
  ADD PRIMARY KEY (`permission_id`,`model_id`,`model_type`),
  ADD KEY `model_has_permissions_model_id_model_type_index` (`model_id`,`model_type`);

--
-- Indexes for table `model_has_roles`
--
ALTER TABLE `model_has_roles`
  ADD PRIMARY KEY (`role_id`,`model_id`,`model_type`),
  ADD KEY `model_has_roles_model_id_model_type_index` (`model_id`,`model_type`);

--
-- Indexes for table `monthly_cprs`
--
ALTER TABLE `monthly_cprs`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `unique_student_month_criteria` (`student_id`,`assessment_month`,`criteria_id`),
  ADD KEY `idx_student_month` (`student_id`,`assessment_month`),
  ADD KEY `idx_class_month` (`class_id`,`assessment_month`),
  ADD KEY `idx_criteria` (`criteria_id`);

--
-- Indexes for table `notices`
--
ALTER TABLE `notices`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `password_reset_tokens`
--
ALTER TABLE `password_reset_tokens`
  ADD PRIMARY KEY (`email`);

--
-- Indexes for table `permissions`
--
ALTER TABLE `permissions`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `permissions_name_guard_name_unique` (`name`,`guard_name`);

--
-- Indexes for table `personal_access_tokens`
--
ALTER TABLE `personal_access_tokens`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `personal_access_tokens_token_unique` (`token`),
  ADD KEY `personal_access_tokens_tokenable_type_tokenable_id_index` (`tokenable_type`,`tokenable_id`),
  ADD KEY `personal_access_tokens_expires_at_index` (`expires_at`);

--
-- Indexes for table `personal_types`
--
ALTER TABLE `personal_types`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `promotions`
--
ALTER TABLE `promotions`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `quarly_cprs`
--
ALTER TABLE `quarly_cprs`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `unique_student_month_criteria` (`student_id`,`class_id`,`chapter_end_type_id`,`course_id`),
  ADD KEY `idx_student_session` (`student_id`,`session_id`),
  ADD KEY `idx_class_session` (`class_id`,`session_id`),
  ADD KEY `idx_chapter_end_type` (`chapter_end_type_id`),
  ADD KEY `course_id` (`course_id`);

--
-- Indexes for table `regions_states`
--
ALTER TABLE `regions_states`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `roles`
--
ALTER TABLE `roles`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `roles_name_guard_name_unique` (`name`,`guard_name`);

--
-- Indexes for table `role_has_permissions`
--
ALTER TABLE `role_has_permissions`
  ADD PRIMARY KEY (`permission_id`,`role_id`),
  ADD KEY `role_has_permissions_role_id_foreign` (`role_id`);

--
-- Indexes for table `room_asset_header`
--
ALTER TABLE `room_asset_header`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `class_room_asset_header_classs_id_section_id_key` (`class_id`,`section_id`);

--
-- Indexes for table `room_asset_items`
--
ALTER TABLE `room_asset_items`
  ADD PRIMARY KEY (`id`),
  ADD KEY `room_asset_items_fkey` (`room_asset_header_id`);

--
-- Indexes for table `routines`
--
ALTER TABLE `routines`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `school_assets`
--
ALTER TABLE `school_assets`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `school_classes`
--
ALTER TABLE `school_classes`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `school_fees_payments`
--
ALTER TABLE `school_fees_payments`
  ADD PRIMARY KEY (`id`),
  ADD KEY `student_id` (`student_id`),
  ADD KEY `section_id` (`section_id`),
  ADD KEY `class_id` (`class_id`);

--
-- Indexes for table `school_infos`
--
ALTER TABLE `school_infos`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `school_sessions`
--
ALTER TABLE `school_sessions`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `school_users`
--
ALTER TABLE `school_users`
  ADD PRIMARY KEY (`id`),
  ADD KEY `school_info_id` (`school_info_id`);

--
-- Indexes for table `sections`
--
ALTER TABLE `sections`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `semesters`
--
ALTER TABLE `semesters`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `sessions`
--
ALTER TABLE `sessions`
  ADD PRIMARY KEY (`id`),
  ADD KEY `sessions_user_id_index` (`user_id`),
  ADD KEY `sessions_last_activity_index` (`last_activity`);

--
-- Indexes for table `students`
--
ALTER TABLE `students`
  ADD PRIMARY KEY (`id`),
  ADD KEY `student_retions_states_id` (`regions_state_id`),
  ADD KEY `student_distincts_id` (`distinct_id`),
  ADD KEY `student_townships_id` (`township_id`),
  ADD KEY `student_school_infos_id` (`school_info_id`);

--
-- Indexes for table `student_academic_infos`
--
ALTER TABLE `student_academic_infos`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `student_parent_infos`
--
ALTER TABLE `student_parent_infos`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `syllabi`
--
ALTER TABLE `syllabi`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `teacher_lecture_fees_payments`
--
ALTER TABLE `teacher_lecture_fees_payments`
  ADD PRIMARY KEY (`id`),
  ADD KEY `teacher_id` (`teacher_id`),
  ADD KEY `class_id` (`class_id`);

--
-- Indexes for table `townships`
--
ALTER TABLE `townships`
  ADD PRIMARY KEY (`id`),
  ADD KEY `distinct_id` (`distinct_id`);

--
-- Indexes for table `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `users_email_unique` (`username`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `academic_settings`
--
ALTER TABLE `academic_settings`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- AUTO_INCREMENT for table `assessment_criteria`
--
ALTER TABLE `assessment_criteria`
  MODIFY `id` bigint NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT for table `assigned_teachers`
--
ALTER TABLE `assigned_teachers`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=73;

--
-- AUTO_INCREMENT for table `assignments`
--
ALTER TABLE `assignments`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `attendances`
--
ALTER TABLE `attendances`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=28;

--
-- AUTO_INCREMENT for table `attendances_staff`
--
ALTER TABLE `attendances_staff`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=10;

--
-- AUTO_INCREMENT for table `chapter_end_types`
--
ALTER TABLE `chapter_end_types`
  MODIFY `id` bigint NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT for table `cities`
--
ALTER TABLE `cities`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=17;

--
-- AUTO_INCREMENT for table `courses`
--
ALTER TABLE `courses`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=62;

--
-- AUTO_INCREMENT for table `daily_cprs`
--
ALTER TABLE `daily_cprs`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=67;

--
-- AUTO_INCREMENT for table `distincts`
--
ALTER TABLE `distincts`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=73;

--
-- AUTO_INCREMENT for table `events`
--
ALTER TABLE `events`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=32;

--
-- AUTO_INCREMENT for table `exams`
--
ALTER TABLE `exams`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=9;

--
-- AUTO_INCREMENT for table `exam_rules`
--
ALTER TABLE `exam_rules`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=9;

--
-- AUTO_INCREMENT for table `failed_jobs`
--
ALTER TABLE `failed_jobs`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `final_marks`
--
ALTER TABLE `final_marks`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `grade_rules`
--
ALTER TABLE `grade_rules`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `grading_systems`
--
ALTER TABLE `grading_systems`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `jobs`
--
ALTER TABLE `jobs`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `marks`
--
ALTER TABLE `marks`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=25;

--
-- AUTO_INCREMENT for table `menus`
--
ALTER TABLE `menus`
  MODIFY `id` bigint NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=48;

--
-- AUTO_INCREMENT for table `menu_permissions`
--
ALTER TABLE `menu_permissions`
  MODIFY `id` bigint NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=171;

--
-- AUTO_INCREMENT for table `migrations`
--
ALTER TABLE `migrations`
  MODIFY `id` int UNSIGNED NOT NULL AUTO_INCREMENT;

--
-- AUTO_INCREMENT for table `monthly_cprs`
--
ALTER TABLE `monthly_cprs`
  MODIFY `id` bigint NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=41;

--
-- AUTO_INCREMENT for table `notices`
--
ALTER TABLE `notices`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=14;

--
-- AUTO_INCREMENT for table `permissions`
--
ALTER TABLE `permissions`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=63;

--
-- AUTO_INCREMENT for table `personal_access_tokens`
--
ALTER TABLE `personal_access_tokens`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=233;

--
-- AUTO_INCREMENT for table `personal_types`
--
ALTER TABLE `personal_types`
  MODIFY `id` bigint NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=9;

--
-- AUTO_INCREMENT for table `promotions`
--
ALTER TABLE `promotions`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=111;

--
-- AUTO_INCREMENT for table `quarly_cprs`
--
ALTER TABLE `quarly_cprs`
  MODIFY `id` bigint NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=17;

--
-- AUTO_INCREMENT for table `regions_states`
--
ALTER TABLE `regions_states`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=20;

--
-- AUTO_INCREMENT for table `roles`
--
ALTER TABLE `roles`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT for table `room_asset_header`
--
ALTER TABLE `room_asset_header`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT for table `room_asset_items`
--
ALTER TABLE `room_asset_items`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=20;

--
-- AUTO_INCREMENT for table `routines`
--
ALTER TABLE `routines`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=29;

--
-- AUTO_INCREMENT for table `school_assets`
--
ALTER TABLE `school_assets`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=18;

--
-- AUTO_INCREMENT for table `school_classes`
--
ALTER TABLE `school_classes`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=19;

--
-- AUTO_INCREMENT for table `school_fees_payments`
--
ALTER TABLE `school_fees_payments`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=19;

--
-- AUTO_INCREMENT for table `school_infos`
--
ALTER TABLE `school_infos`
  MODIFY `id` bigint NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=135;

--
-- AUTO_INCREMENT for table `school_sessions`
--
ALTER TABLE `school_sessions`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- AUTO_INCREMENT for table `school_users`
--
ALTER TABLE `school_users`
  MODIFY `id` bigint NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=40;

--
-- AUTO_INCREMENT for table `sections`
--
ALTER TABLE `sections`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=14;

--
-- AUTO_INCREMENT for table `semesters`
--
ALTER TABLE `semesters`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT for table `students`
--
ALTER TABLE `students`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2085;

--
-- AUTO_INCREMENT for table `student_academic_infos`
--
ALTER TABLE `student_academic_infos`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=111;

--
-- AUTO_INCREMENT for table `student_parent_infos`
--
ALTER TABLE `student_parent_infos`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2191;

--
-- AUTO_INCREMENT for table `syllabi`
--
ALTER TABLE `syllabi`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=10;

--
-- AUTO_INCREMENT for table `teacher_lecture_fees_payments`
--
ALTER TABLE `teacher_lecture_fees_payments`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=8;

--
-- AUTO_INCREMENT for table `townships`
--
ALTER TABLE `townships`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=110;

--
-- AUTO_INCREMENT for table `users`
--
ALTER TABLE `users`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=153;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `distincts`
--
ALTER TABLE `distincts`
  ADD CONSTRAINT `distincts_retions_states_id` FOREIGN KEY (`regions_state_id`) REFERENCES `regions_states` (`id`);

--
-- Constraints for table `menu_permissions`
--
ALTER TABLE `menu_permissions`
  ADD CONSTRAINT `menu_permissions_ibfk_1` FOREIGN KEY (`menu_id`) REFERENCES `menus` (`id`);

--
-- Constraints for table `model_has_permissions`
--
ALTER TABLE `model_has_permissions`
  ADD CONSTRAINT `model_has_permissions_permission_id_foreign` FOREIGN KEY (`permission_id`) REFERENCES `permissions` (`id`) ON DELETE CASCADE;

--
-- Constraints for table `model_has_roles`
--
ALTER TABLE `model_has_roles`
  ADD CONSTRAINT `model_has_roles_role_id_foreign` FOREIGN KEY (`role_id`) REFERENCES `roles` (`id`) ON DELETE CASCADE;

--
-- Constraints for table `monthly_cprs`
--
ALTER TABLE `monthly_cprs`
  ADD CONSTRAINT `monthly_cprs_ibfk_1` FOREIGN KEY (`student_id`) REFERENCES `users` (`id`),
  ADD CONSTRAINT `monthly_cprs_ibfk_2` FOREIGN KEY (`class_id`) REFERENCES `school_classes` (`id`),
  ADD CONSTRAINT `monthly_cprs_ibfk_3` FOREIGN KEY (`criteria_id`) REFERENCES `assessment_criteria` (`id`);

--
-- Constraints for table `quarly_cprs`
--
ALTER TABLE `quarly_cprs`
  ADD CONSTRAINT `quarly_cprs_ibfk_1` FOREIGN KEY (`student_id`) REFERENCES `users` (`id`),
  ADD CONSTRAINT `quarly_cprs_ibfk_2` FOREIGN KEY (`class_id`) REFERENCES `school_classes` (`id`),
  ADD CONSTRAINT `quarly_cprs_ibfk_3` FOREIGN KEY (`course_id`) REFERENCES `courses` (`id`),
  ADD CONSTRAINT `quarly_cprs_ibfk_4` FOREIGN KEY (`chapter_end_type_id`) REFERENCES `chapter_end_types` (`id`);

--
-- Constraints for table `role_has_permissions`
--
ALTER TABLE `role_has_permissions`
  ADD CONSTRAINT `role_has_permissions_permission_id_foreign` FOREIGN KEY (`permission_id`) REFERENCES `permissions` (`id`) ON DELETE CASCADE,
  ADD CONSTRAINT `role_has_permissions_role_id_foreign` FOREIGN KEY (`role_id`) REFERENCES `roles` (`id`) ON DELETE CASCADE;

--
-- Constraints for table `room_asset_items`
--
ALTER TABLE `room_asset_items`
  ADD CONSTRAINT `room_asset_header_class_section_fkey` FOREIGN KEY (`room_asset_header_id`) REFERENCES `room_asset_header` (`id`) ON UPDATE CASCADE;

--
-- Constraints for table `school_fees_payments`
--
ALTER TABLE `school_fees_payments`
  ADD CONSTRAINT `school_fees_payments_class_id` FOREIGN KEY (`class_id`) REFERENCES `school_classes` (`id`),
  ADD CONSTRAINT `school_fees_payments_section_id` FOREIGN KEY (`section_id`) REFERENCES `sections` (`id`),
  ADD CONSTRAINT `school_fees_payments_student_id` FOREIGN KEY (`student_id`) REFERENCES `users` (`id`);

--
-- Constraints for table `school_users`
--
ALTER TABLE `school_users`
  ADD CONSTRAINT `school_users_ibfk_1` FOREIGN KEY (`school_info_id`) REFERENCES `school_infos` (`id`);

--
-- Constraints for table `students`
--
ALTER TABLE `students`
  ADD CONSTRAINT `student_distincts_id` FOREIGN KEY (`distinct_id`) REFERENCES `distincts` (`id`),
  ADD CONSTRAINT `student_retions_states_id` FOREIGN KEY (`regions_state_id`) REFERENCES `regions_states` (`id`),
  ADD CONSTRAINT `student_school_infos_id` FOREIGN KEY (`school_info_id`) REFERENCES `school_infos` (`id`),
  ADD CONSTRAINT `student_townships_id` FOREIGN KEY (`township_id`) REFERENCES `townships` (`id`);

--
-- Constraints for table `teacher_lecture_fees_payments`
--
ALTER TABLE `teacher_lecture_fees_payments`
  ADD CONSTRAINT `teacher_lecture_fees_payments_class_id` FOREIGN KEY (`class_id`) REFERENCES `school_classes` (`id`),
  ADD CONSTRAINT `teacher_lecture_fees_payments_teacher_id` FOREIGN KEY (`teacher_id`) REFERENCES `users` (`id`);

--
-- Constraints for table `townships`
--
ALTER TABLE `townships`
  ADD CONSTRAINT `townships_ibfk_1` FOREIGN KEY (`distinct_id`) REFERENCES `distincts` (`id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
