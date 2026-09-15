-- phpMyAdmin SQL Dump
-- version 5.2.2
-- https://www.phpmyadmin.net/
--
-- Host: localhost:3306
-- Generation Time: Dec 29, 2025 at 09:23 AM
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

--
-- Dumping data for table `assigned_teachers`
--

INSERT INTO `assigned_teachers` (`id`, `teacher_id`, `semester_id`, `class_id`, `section_id`, `course_id`, `session_id`, `created_at`, `updated_at`, `is_main_on_class_subject`) VALUES
(10, 58, 1, 10, 12, 35, 1, '2025-07-15 01:47:34', '2025-08-13 15:33:05', 1),
(11, 56, 1, 7, 1, 16, 1, '2025-07-24 20:51:59', '2025-08-13 15:39:13', 0),
(12, 56, 1, 8, 1, 21, 1, '2025-07-24 20:52:52', '2025-07-24 20:52:52', 0),
(13, 31, 1, 10, 1, 39, 1, '2025-08-13 15:28:05', '2025-08-13 15:28:05', 0),
(14, 31, 1, 11, 1, 47, 1, '2025-08-13 15:28:20', '2025-08-13 15:28:20', 0),
(15, 31, 1, 12, 1, 53, 1, '2025-08-13 15:28:30', '2025-08-13 15:38:55', 1),
(16, 56, 1, 6, 1, 5, 1, '2025-08-13 15:28:52', '2025-08-13 15:28:52', 1),
(17, 67, 1, 6, 1, 10, 1, '2025-08-13 15:30:39', '2025-08-13 15:30:39', 1),
(18, 67, 1, 10, 1, 37, 1, '2025-08-13 15:31:00', '2025-08-13 15:31:00', 0),
(20, 57, 1, 10, 1, 34, 1, '2025-08-17 19:45:15', '2025-08-17 19:45:15', 0),
(21, 57, 1, 11, 1, 41, 1, '2025-08-17 19:45:39', '2025-08-17 19:45:39', 0),
(22, 57, 1, 12, 1, 48, 1, '2025-08-17 19:45:49', '2025-08-17 19:45:49', 0),
(23, 60, 1, 10, 1, 34, 1, '2025-08-17 19:48:07', '2025-08-17 19:48:07', 0),
(24, 60, 1, 11, 1, 41, 1, '2025-08-17 19:48:22', '2025-08-17 19:48:22', 0),
(25, 60, 1, 12, 1, 48, 1, '2025-08-17 19:48:34', '2025-08-17 19:48:34', 0),
(26, 61, 1, 11, 1, 45, 1, '2025-08-17 19:50:44', '2025-08-17 19:50:44', 0),
(27, 61, 1, 12, 1, 52, 1, '2025-08-17 19:50:56', '2025-08-17 19:50:56', 0),
(28, 62, 1, 10, 1, 40, 1, '2025-08-17 19:51:11', '2025-08-17 19:51:11', 0),
(29, 62, 1, 11, 1, 46, 1, '2025-08-17 19:51:21', '2025-08-17 19:51:21', 0),
(30, 62, 1, 12, 1, 54, 1, '2025-08-17 19:51:37', '2025-08-17 19:51:37', 0),
(31, 63, 1, 6, 1, 5, 1, '2025-08-17 19:51:57', '2025-08-17 19:51:57', 0),
(32, 63, 1, 7, 1, 15, 1, '2025-08-17 19:52:06', '2025-08-17 19:52:06', 0),
(33, 63, 1, 8, 1, 21, 1, '2025-08-17 19:52:18', '2025-08-17 19:52:18', 0),
(34, 64, 1, 6, 1, 6, 1, '2025-08-17 19:53:04', '2025-08-17 19:53:04', 0),
(35, 64, 1, 7, 1, 16, 1, '2025-08-17 19:53:13', '2025-08-17 19:53:13', 0),
(36, 64, 1, 8, 1, 23, 1, '2025-08-17 19:53:23', '2025-08-17 19:53:23', 0),
(37, 125, 1, 6, 1, 7, 1, '2025-08-17 19:53:41', '2025-08-17 19:53:41', 0),
(38, 125, 1, 7, 1, 17, 1, '2025-08-17 19:53:52', '2025-08-17 19:53:52', 0),
(39, 125, 1, 8, 1, 24, 1, '2025-08-17 19:54:05', '2025-08-17 19:54:05', 0),
(40, 126, 1, 6, 1, 10, 1, '2025-08-17 19:54:59', '2025-08-17 19:54:59', 0),
(41, 126, 1, 7, 1, 19, 1, '2025-08-17 19:55:07', '2025-08-17 19:55:07', 0),
(42, 126, 1, 8, 1, 26, 1, '2025-08-17 19:55:18', '2025-08-17 19:55:18', 0),
(43, 127, 1, 6, 1, 9, 1, '2025-08-17 19:55:34', '2025-08-17 19:55:34', 0),
(44, 127, 1, 7, 1, 18, 1, '2025-08-17 19:55:44', '2025-08-17 19:55:44', 0),
(45, 128, 1, 6, 1, 11, 1, '2025-08-17 20:01:36', '2025-08-17 20:01:36', 0),
(46, 128, 1, 7, 1, 20, 1, '2025-08-17 20:02:12', '2025-08-17 20:02:12', 0),
(47, 128, 1, 8, 1, 27, 1, '2025-08-17 20:02:24', '2025-08-17 20:02:24', 0),
(48, 129, 1, 10, 1, 35, 1, '2025-08-17 20:02:41', '2025-08-17 20:02:41', 0),
(49, 129, 1, 11, 1, 42, 1, '2025-08-17 20:02:49', '2025-08-17 20:02:49', 0),
(50, 129, 1, 12, 1, 49, 1, '2025-08-17 20:03:09', '2025-08-17 20:03:09', 0),
(51, 130, 1, 10, 1, 36, 1, '2025-08-17 20:03:26', '2025-08-17 20:03:26', 0),
(52, 130, 1, 11, 1, 43, 1, '2025-08-17 20:03:35', '2025-08-17 20:03:35', 0),
(53, 130, 1, 12, 1, 50, 1, '2025-08-17 20:03:43', '2025-08-17 20:03:43', 0),
(54, 131, 1, 10, 1, 36, 1, '2025-08-17 20:04:17', '2025-08-17 20:04:17', 0),
(55, 131, 1, 11, 1, 43, 1, '2025-08-17 20:04:26', '2025-08-17 20:04:26', 0),
(56, 131, 1, 11, 1, 43, 1, '2025-08-17 20:04:57', '2025-08-17 20:04:57', 0),
(57, 131, 1, 12, 1, 50, 1, '2025-08-17 20:05:06', '2025-08-17 20:05:06', 0),
(58, 132, 1, 10, 1, 37, 1, '2025-08-17 20:05:23', '2025-08-17 20:05:23', 0),
(59, 132, 1, 11, 1, 44, 1, '2025-08-17 20:05:31', '2025-08-17 20:05:31', 0),
(60, 132, 1, 12, 1, 51, 1, '2025-08-17 20:05:40', '2025-08-17 20:05:40', 0),
(61, 133, 1, 10, 1, 40, 1, '2025-08-17 20:06:24', '2025-08-17 20:06:24', 0),
(62, 133, 1, 11, 1, 46, 1, '2025-08-17 20:06:37', '2025-08-17 20:06:37', 0),
(63, 133, 1, 12, 1, 54, 1, '2025-08-17 20:06:55', '2025-08-17 20:06:55', 0),
(64, 134, 1, 10, 1, 39, 1, '2025-08-17 20:07:10', '2025-08-17 20:07:10', 0),
(65, 134, 1, 11, 1, 47, 1, '2025-08-17 20:07:21', '2025-08-17 20:07:21', 0),
(66, 134, 1, 12, 1, 53, 1, '2025-08-17 20:07:31', '2025-08-17 20:07:31', 0),
(67, 137, 1, 6, 1, 56, 1, '2025-08-17 20:09:11', '2025-08-17 20:09:11', 0),
(68, 137, 1, 7, 1, 57, 1, '2025-08-17 20:09:20', '2025-08-17 20:09:20', 0),
(69, 137, 1, 8, 1, 58, 1, '2025-08-17 20:09:34', '2025-08-17 20:09:34', 0),
(70, 140, 1, 10, 1, 59, 1, '2025-08-17 20:34:58', '2025-08-17 20:34:58', 0),
(71, 140, 1, 11, 1, 60, 1, '2025-08-17 20:35:12', '2025-08-17 20:35:12', 0),
(72, 140, 1, 12, 1, 61, 1, '2025-08-17 20:35:26', '2025-08-17 20:35:26', 0);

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

--
-- Dumping data for table `attendances`
--

INSERT INTO `attendances` (`id`, `class_id`, `student_id`, `status`, `session_id`, `created_at`, `updated_at`, `remarks`, `attendanced_date`) VALUES
(1, 6, 28, 'leave', 1, '2025-07-07 16:26:30', '2025-07-24 20:56:23', 'attendance take by ADMIN', '2025-07-07 11:00:00'),
(2, 6, 29, 'present', 1, '2025-07-07 16:26:30', '2025-07-07 16:26:30', NULL, '2025-07-07 11:00:00'),
(3, 6, 33, 'present', 1, '2025-07-07 16:26:30', '2025-07-07 16:26:30', NULL, '2025-07-07 11:00:00'),
(4, 6, 28, 'present', 1, '2025-07-07 16:34:09', '2025-07-07 16:34:09', NULL, '2025-07-06 11:00:00'),
(5, 6, 29, 'present', 1, '2025-07-07 16:34:09', '2025-07-07 16:34:09', NULL, '2025-07-06 11:00:00'),
(6, 6, 33, 'leave', 1, '2025-07-07 16:34:09', '2025-07-24 20:56:48', 'နေမကောင်းလို့ ခွင့်တိုင်ပါရစေ ဆရာ ?', '2025-07-06 11:00:00'),
(7, 11, 41, 'present', 1, '2025-07-14 14:36:53', '2025-07-14 14:36:53', NULL, '2025-07-14 11:00:00'),
(8, 11, 42, 'present', 1, '2025-07-14 14:36:53', '2025-07-14 14:36:53', NULL, '2025-07-14 11:00:00'),
(9, 11, 43, 'present', 1, '2025-07-14 14:36:53', '2025-07-14 14:36:53', NULL, '2025-07-14 11:00:00'),
(11, 8, 35, 'present', 1, '2025-07-14 14:42:48', '2025-07-14 14:42:48', NULL, '2025-07-14 11:00:00'),
(12, 12, 45, 'present', 1, '2025-07-14 14:43:06', '2025-07-14 14:43:06', NULL, '2025-07-14 11:00:00'),
(13, 12, 46, 'present', 1, '2025-07-14 14:43:06', '2025-07-14 14:43:06', NULL, '2025-07-14 11:00:00'),
(15, 12, 48, 'present', 1, '2025-07-14 14:43:06', '2025-07-14 14:43:06', NULL, '2025-07-14 11:00:00'),
(16, 12, 49, 'present', 1, '2025-07-14 14:43:06', '2025-07-14 14:43:06', NULL, '2025-07-14 11:00:00'),
(17, 12, 50, 'present', 1, '2025-07-14 14:43:06', '2025-07-14 14:43:06', NULL, '2025-07-14 11:00:00'),
(20, 12, 53, 'present', 1, '2025-07-14 14:43:06', '2025-07-14 14:43:06', NULL, '2025-07-14 11:00:00'),
(21, 12, 54, 'present', 1, '2025-07-14 14:43:06', '2025-07-14 14:43:06', NULL, '2025-07-14 11:00:00'),
(23, 6, 29, 'present', 1, '2025-08-04 15:40:29', '2025-08-04 15:40:29', NULL, '2025-08-04 11:00:00'),
(24, 6, 33, 'present', 1, '2025-08-04 15:40:29', '2025-08-04 15:40:29', NULL, '2025-08-04 11:00:00'),
(25, 6, 28, 'leave', 1, '2025-08-13 15:00:04', '2025-08-13 15:00:04', 'sick', '2025-08-13 11:00:00'),
(26, 6, 29, 'present', 1, '2025-08-13 15:00:04', '2025-08-13 15:00:04', NULL, '2025-08-13 11:00:00'),
(27, 6, 33, 'present', 1, '2025-08-13 15:00:04', '2025-08-13 15:00:04', NULL, '2025-08-13 11:00:00');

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

--
-- Dumping data for table `attendances_staff`
--

INSERT INTO `attendances_staff` (`id`, `staff_id`, `position`, `status`, `session_id`, `remarks`, `attendanced_date`, `created_at`, `updated_at`) VALUES
(6, 63, 'အလယ်တန်း​ပြ', 'present', 1, NULL, '2025-08-13 11:00:00', '2025-08-13 15:23:47', '2025-08-13 15:23:47'),
(9, 135, 'ကျောင်းဝန်ထမ်း', 'present', 1, NULL, '2025-11-12 11:00:00', '2025-11-12 20:27:38', '2025-11-12 20:27:38');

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
('sims_cache_spatie.permission.cache', 'a:3:{s:5:\"alias\";a:3:{s:1:\"a\";s:2:\"id\";s:1:\"b\";s:4:\"name\";s:1:\"c\";s:10:\"guard_name\";}s:11:\"permissions\";a:62:{i:0;a:3:{s:1:\"a\";i:1;s:1:\"b\";s:12:\"create users\";s:1:\"c\";s:3:\"web\";}i:1;a:3:{s:1:\"a\";i:2;s:1:\"b\";s:10:\"view users\";s:1:\"c\";s:3:\"web\";}i:2;a:3:{s:1:\"a\";i:3;s:1:\"b\";s:10:\"edit users\";s:1:\"c\";s:3:\"web\";}i:3;a:3:{s:1:\"a\";i:4;s:1:\"b\";s:12:\"delete users\";s:1:\"c\";s:3:\"web\";}i:4;a:3:{s:1:\"a\";i:5;s:1:\"b\";s:16:\"promote students\";s:1:\"c\";s:3:\"web\";}i:5;a:3:{s:1:\"a\";i:6;s:1:\"b\";s:14:\"create notices\";s:1:\"c\";s:3:\"web\";}i:6;a:3:{s:1:\"a\";i:7;s:1:\"b\";s:12:\"view notices\";s:1:\"c\";s:3:\"web\";}i:7;a:3:{s:1:\"a\";i:8;s:1:\"b\";s:12:\"edit notices\";s:1:\"c\";s:3:\"web\";}i:8;a:3:{s:1:\"a\";i:9;s:1:\"b\";s:14:\"delete notices\";s:1:\"c\";s:3:\"web\";}i:9;a:3:{s:1:\"a\";i:10;s:1:\"b\";s:13:\"create events\";s:1:\"c\";s:3:\"web\";}i:10;a:3:{s:1:\"a\";i:11;s:1:\"b\";s:11:\"view events\";s:1:\"c\";s:3:\"web\";}i:11;a:3:{s:1:\"a\";i:12;s:1:\"b\";s:11:\"edit events\";s:1:\"c\";s:3:\"web\";}i:12;a:3:{s:1:\"a\";i:13;s:1:\"b\";s:13:\"delete events\";s:1:\"c\";s:3:\"web\";}i:13;a:3:{s:1:\"a\";i:14;s:1:\"b\";s:14:\"create syllabi\";s:1:\"c\";s:3:\"web\";}i:14;a:3:{s:1:\"a\";i:15;s:1:\"b\";s:12:\"view syllabi\";s:1:\"c\";s:3:\"web\";}i:15;a:3:{s:1:\"a\";i:16;s:1:\"b\";s:12:\"edit syllabi\";s:1:\"c\";s:3:\"web\";}i:16;a:3:{s:1:\"a\";i:17;s:1:\"b\";s:14:\"delete syllabi\";s:1:\"c\";s:3:\"web\";}i:17;a:3:{s:1:\"a\";i:18;s:1:\"b\";s:15:\"create routines\";s:1:\"c\";s:3:\"web\";}i:18;a:3:{s:1:\"a\";i:19;s:1:\"b\";s:13:\"view routines\";s:1:\"c\";s:3:\"web\";}i:19;a:3:{s:1:\"a\";i:20;s:1:\"b\";s:13:\"edit routines\";s:1:\"c\";s:3:\"web\";}i:20;a:3:{s:1:\"a\";i:21;s:1:\"b\";s:15:\"delete routines\";s:1:\"c\";s:3:\"web\";}i:21;a:3:{s:1:\"a\";i:22;s:1:\"b\";s:12:\"create exams\";s:1:\"c\";s:3:\"web\";}i:22;a:3:{s:1:\"a\";i:23;s:1:\"b\";s:10:\"view exams\";s:1:\"c\";s:3:\"web\";}i:23;a:3:{s:1:\"a\";i:24;s:1:\"b\";s:12:\"delete exams\";s:1:\"c\";s:3:\"web\";}i:24;a:3:{s:1:\"a\";i:25;s:1:\"b\";s:17:\"create exams rule\";s:1:\"c\";s:3:\"web\";}i:25;a:3:{s:1:\"a\";i:26;s:1:\"b\";s:15:\"view exams rule\";s:1:\"c\";s:3:\"web\";}i:26;a:3:{s:1:\"a\";i:27;s:1:\"b\";s:15:\"edit exams rule\";s:1:\"c\";s:3:\"web\";}i:27;a:3:{s:1:\"a\";i:28;s:1:\"b\";s:17:\"delete exams rule\";s:1:\"c\";s:3:\"web\";}i:28;a:3:{s:1:\"a\";i:29;s:1:\"b\";s:18:\"view exams history\";s:1:\"c\";s:3:\"web\";}i:29;a:3:{s:1:\"a\";i:30;s:1:\"b\";s:22:\"create grading systems\";s:1:\"c\";s:3:\"web\";}i:30;a:3:{s:1:\"a\";i:31;s:1:\"b\";s:20:\"view grading systems\";s:1:\"c\";s:3:\"web\";}i:31;a:3:{s:1:\"a\";i:32;s:1:\"b\";s:20:\"edit grading systems\";s:1:\"c\";s:3:\"web\";}i:32;a:3:{s:1:\"a\";i:33;s:1:\"b\";s:22:\"delete grading systems\";s:1:\"c\";s:3:\"web\";}i:33;a:3:{s:1:\"a\";i:34;s:1:\"b\";s:27:\"create grading systems rule\";s:1:\"c\";s:3:\"web\";}i:34;a:3:{s:1:\"a\";i:35;s:1:\"b\";s:25:\"view grading systems rule\";s:1:\"c\";s:3:\"web\";}i:35;a:3:{s:1:\"a\";i:36;s:1:\"b\";s:25:\"edit grading systems rule\";s:1:\"c\";s:3:\"web\";}i:36;a:3:{s:1:\"a\";i:37;s:1:\"b\";s:27:\"delete grading systems rule\";s:1:\"c\";s:3:\"web\";}i:37;a:3:{s:1:\"a\";i:38;s:1:\"b\";s:16:\"take attendances\";s:1:\"c\";s:3:\"web\";}i:38;a:3:{s:1:\"a\";i:39;s:1:\"b\";s:16:\"view attendances\";s:1:\"c\";s:3:\"web\";}i:39;a:3:{s:1:\"a\";i:40;s:1:\"b\";s:23:\"update attendances type\";s:1:\"c\";s:3:\"web\";}i:40;a:3:{s:1:\"a\";i:41;s:1:\"b\";s:18:\"submit assignments\";s:1:\"c\";s:3:\"web\";}i:41;a:3:{s:1:\"a\";i:42;s:1:\"b\";s:18:\"create assignments\";s:1:\"c\";s:3:\"web\";}i:42;a:3:{s:1:\"a\";i:43;s:1:\"b\";s:16:\"view assignments\";s:1:\"c\";s:3:\"web\";}i:43;a:3:{s:1:\"a\";i:44;s:1:\"b\";s:10:\"save marks\";s:1:\"c\";s:3:\"web\";}i:44;a:3:{s:1:\"a\";i:45;s:1:\"b\";s:10:\"view marks\";s:1:\"c\";s:3:\"web\";}i:45;a:3:{s:1:\"a\";i:46;s:1:\"b\";s:22:\"create school sessions\";s:1:\"c\";s:3:\"web\";}i:46;a:3:{s:1:\"a\";i:47;s:1:\"b\";s:16:\"create semesters\";s:1:\"c\";s:3:\"web\";}i:47;a:3:{s:1:\"a\";i:48;s:1:\"b\";s:14:\"view semesters\";s:1:\"c\";s:3:\"web\";}i:48;a:3:{s:1:\"a\";i:49;s:1:\"b\";s:14:\"edit semesters\";s:1:\"c\";s:3:\"web\";}i:49;a:3:{s:1:\"a\";i:50;s:1:\"b\";s:15:\"assign teachers\";s:1:\"c\";s:3:\"web\";}i:50;a:3:{s:1:\"a\";i:51;s:1:\"b\";s:14:\"create courses\";s:1:\"c\";s:3:\"web\";}i:51;a:3:{s:1:\"a\";i:52;s:1:\"b\";s:12:\"view courses\";s:1:\"c\";s:3:\"web\";}i:52;a:3:{s:1:\"a\";i:53;s:1:\"b\";s:12:\"edit courses\";s:1:\"c\";s:3:\"web\";}i:53;a:3:{s:1:\"a\";i:54;s:1:\"b\";s:22:\"view academic settings\";s:1:\"c\";s:3:\"web\";}i:54;a:3:{s:1:\"a\";i:55;s:1:\"b\";s:30:\"update marks submission window\";s:1:\"c\";s:3:\"web\";}i:55;a:3:{s:1:\"a\";i:56;s:1:\"b\";s:24:\"update browse by session\";s:1:\"c\";s:3:\"web\";}i:56;a:3:{s:1:\"a\";i:57;s:1:\"b\";s:14:\"create classes\";s:1:\"c\";s:3:\"web\";}i:57;a:3:{s:1:\"a\";i:58;s:1:\"b\";s:12:\"view classes\";s:1:\"c\";s:3:\"web\";}i:58;a:3:{s:1:\"a\";i:59;s:1:\"b\";s:12:\"edit classes\";s:1:\"c\";s:3:\"web\";}i:59;a:3:{s:1:\"a\";i:60;s:1:\"b\";s:15:\"create sections\";s:1:\"c\";s:3:\"web\";}i:60;a:3:{s:1:\"a\";i:61;s:1:\"b\";s:13:\"view sections\";s:1:\"c\";s:3:\"web\";}i:61;a:3:{s:1:\"a\";i:62;s:1:\"b\";s:13:\"edit sections\";s:1:\"c\";s:3:\"web\";}}s:5:\"roles\";a:0:{}}', 1766030957),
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

--
-- Dumping data for table `cities`
--

INSERT INTO `cities` (`id`, `city_name`, `created_at`, `updated_at`, `township_id`) VALUES
(4, 'မန္တလေး', '2025-06-16 01:42:25', '2025-07-07 16:02:34', NULL),
(5, 'နေပြည်တော်', '2025-06-16 02:12:21', '2025-07-06 00:54:57', NULL),
(9, 'သံဖြူဇရပ်', '2025-06-16 02:12:21', '2025-06-16 02:12:21', NULL),
(10, 'တိုက်ကြီးမြို့', '2025-06-16 02:12:21', '2025-06-16 02:12:21', NULL),
(11, 'ဥက္ကံမြို့', '2025-06-16 02:12:21', '2025-06-16 02:12:21', NULL),
(12, 'အဖျောက်မြို့', '2025-06-16 02:12:21', '2025-06-16 02:12:21', NULL),
(13, 'နွားထိုးကြီးမြို့', '2025-06-16 01:42:08', NULL, 26);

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

--
-- Dumping data for table `daily_cprs`
--

INSERT INTO `daily_cprs` (`id`, `assessment_criteria_id`, `class_id`, `student_id`, `coursed_teacher_id`, `reviewed_teacher_id`, `status`, `grade`, `notes`, `recorded_at`, `created_at`, `updated_at`) VALUES
(1, 1, 6, 28, 1, 0, 'SUBMITTED', 'A', NULL, '2025-09-01', '2025-09-09 13:32:05', '2025-09-09 13:32:05'),
(2, 1, 6, 29, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-01', '2025-09-09 13:32:05', '2025-09-09 13:32:05'),
(3, 1, 6, 33, 1, 0, 'SUBMITTED', 'A', NULL, '2025-09-01', '2025-09-09 13:32:05', '2025-09-09 13:32:05'),
(4, 1, 6, 68, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-01', '2025-09-09 13:32:05', '2025-09-09 13:32:05'),
(5, 1, 6, 69, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-01', '2025-09-09 13:32:05', '2025-09-09 13:32:05'),
(6, 1, 6, 70, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-01', '2025-09-09 13:32:05', '2025-09-09 13:32:05'),
(7, 1, 6, 71, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-01', '2025-09-09 13:32:05', '2025-09-09 13:32:05'),
(8, 1, 6, 72, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-01', '2025-09-09 13:32:05', '2025-09-09 13:32:05'),
(9, 1, 6, 28, 1, 0, 'SUBMITTED', 'A', NULL, '2025-09-02', '2025-09-09 13:33:56', '2025-09-09 13:33:56'),
(10, 2, 6, 28, 1, 0, 'SUBMITTED', 'A', NULL, '2025-09-02', '2025-09-09 13:33:56', '2025-09-09 13:33:56'),
(11, 3, 6, 28, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(12, 4, 6, 28, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(13, 5, 6, 28, 1, 0, 'SUBMITTED', 'A', 'test by MG', '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(14, 1, 6, 29, 1, 0, 'SUBMITTED', 'A', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(15, 2, 6, 29, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(16, 3, 6, 29, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(17, 4, 6, 29, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(18, 5, 6, 29, 1, 0, 'SUBMITTED', 'B', 'test by MG', '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(19, 1, 6, 33, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(20, 2, 6, 33, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(21, 3, 6, 33, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(22, 4, 6, 33, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(23, 5, 6, 33, 1, 0, 'SUBMITTED', 'B', 'test by MG', '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(24, 1, 6, 68, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(25, 2, 6, 68, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(26, 3, 6, 68, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(27, 4, 6, 68, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(28, 5, 6, 68, 1, 0, 'SUBMITTED', 'B', 'test by MG', '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(29, 1, 6, 69, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(30, 2, 6, 69, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(31, 3, 6, 69, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(32, 4, 6, 69, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(33, 5, 6, 69, 1, 0, 'SUBMITTED', 'A', 'test by MG', '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(34, 1, 6, 70, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(35, 2, 6, 70, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(36, 3, 6, 70, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(37, 4, 6, 70, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(38, 5, 6, 70, 1, 0, 'SUBMITTED', 'B', 'test by MG', '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(39, 1, 6, 71, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(40, 2, 6, 71, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(41, 3, 6, 71, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(42, 4, 6, 71, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(43, 5, 6, 71, 1, 0, 'SUBMITTED', 'B', 'test by MG', '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(44, 1, 6, 72, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(45, 2, 6, 72, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(46, 3, 6, 72, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(47, 4, 6, 72, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(48, 5, 6, 72, 1, 0, 'SUBMITTED', 'B', 'test by MG', '2025-09-02', '2025-09-09 13:33:57', '2025-09-09 13:33:57'),
(49, 1, 6, 72, 1, 0, 'SUBMITTED', 'A', NULL, '2025-09-11', '2025-09-11 00:58:06', '2025-09-11 00:58:06'),
(50, 2, 6, 72, 1, 0, 'SUBMITTED', 'A', NULL, '2025-09-11', '2025-09-11 00:58:06', '2025-09-11 00:58:06'),
(51, 3, 6, 72, 1, 0, 'SUBMITTED', 'A', NULL, '2025-09-11', '2025-09-11 00:58:06', '2025-09-11 00:58:06'),
(52, 4, 6, 72, 1, 0, 'SUBMITTED', 'A', NULL, '2025-09-11', '2025-09-11 00:58:06', '2025-09-11 00:58:06'),
(53, 5, 6, 72, 1, 0, 'SUBMITTED', 'A', NULL, '2025-09-11', '2025-09-11 00:58:06', '2025-09-11 00:58:06'),
(54, 1, 6, 28, 140, 0, 'SUBMITTED', 'B', NULL, '2025-09-03', '2025-09-13 00:46:29', '2025-09-13 00:46:29'),
(55, 2, 6, 28, 140, 0, 'SUBMITTED', 'B', NULL, '2025-09-03', '2025-09-13 00:46:29', '2025-09-13 00:46:29'),
(56, 3, 6, 28, 140, 0, 'SUBMITTED', 'B', NULL, '2025-09-03', '2025-09-13 00:46:29', '2025-09-13 00:46:29'),
(57, 4, 6, 28, 140, 0, 'SUBMITTED', 'B', NULL, '2025-09-03', '2025-09-13 00:46:29', '2025-09-13 00:46:29'),
(58, 5, 6, 28, 140, 0, 'SUBMITTED', 'B', NULL, '2025-09-03', '2025-09-13 00:46:29', '2025-09-13 00:46:29'),
(59, 1, 6, 28, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-29', '2025-09-29 04:11:02', '2025-09-29 04:11:02'),
(60, 1, 6, 29, 1, 0, 'SUBMITTED', 'C', NULL, '2025-09-29', '2025-09-29 04:11:02', '2025-09-29 04:11:02'),
(61, 1, 6, 33, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-29', '2025-09-29 04:11:02', '2025-09-29 04:11:02'),
(62, 1, 6, 68, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-29', '2025-09-29 04:11:02', '2025-09-29 04:11:02'),
(63, 1, 6, 69, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-29', '2025-09-29 04:11:02', '2025-09-29 04:11:02'),
(64, 1, 6, 70, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-29', '2025-09-29 04:11:02', '2025-09-29 04:11:02'),
(65, 1, 6, 71, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-29', '2025-09-29 04:11:02', '2025-09-29 04:11:02'),
(66, 1, 6, 72, 1, 0, 'SUBMITTED', 'B', NULL, '2025-09-29', '2025-09-29 04:11:02', '2025-09-29 04:11:02');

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
(3, 'တိုက်ကြီးခရိုင်', 1, 3, '2025-06-16 01:42:08', NULL),
(4, 'အင်းစိန်ခရိုင်', 5, 3, '2025-06-16 01:42:08', NULL),
(5, 'ကမာရွတ်ခရိုင်', 14, 3, '2025-06-16 01:42:08', NULL),
(6, 'မြင်းခြံခရိုင်', 3, 5, '2025-06-16 01:42:08', NULL),
(8, 'ဥတ္တရခရိုင်', 3, 15, NULL, NULL),
(9, 'ဇေယျာသီရိခရိုင်', 3, 15, NULL, NULL),
(10, 'ဒက္ခိဏခရိုင်', 3, 15, NULL, NULL),
(11, 'ပျဉ်းမနားခရိုင်', 3, 15, NULL, NULL),
(12, 'လှည်းကူးခရိုင်', 10, 3, '2025-11-26 13:01:49', NULL),
(13, 'မှော်ဘီ ခရိုင်', 10, 3, '2025-11-26 13:01:49', NULL),
(14, 'မင်္ဂလာဒုံ ခရိုင်', 10, 3, '2025-11-26 13:01:49', NULL),
(15, 'အင်းစိန် ခရိုင်', 10, 3, '2025-11-26 13:01:49', NULL),
(16, 'သန်လျင်ခရိုင်', 10, 3, '2025-11-26 13:01:49', NULL),
(17, 'ကျောက်တံတား ခရိုင်', 10, 3, '2025-11-26 13:01:49', NULL),
(18, 'အလုံ ခရိုင်', 10, 3, '2025-11-26 13:01:49', NULL),
(19, 'မရမ်းကုန်း ခရိုင်', 10, 3, '2025-11-26 13:01:49', NULL),
(20, 'သင်္ဃန်းကျွန်း ခရိုင်', 10, 3, '2025-11-26 13:01:49', NULL),
(21, 'ဗိုလ်တစ်ထောင်ခရိုင်', 3, 3, '2025-11-26 13:07:14', NULL),
(22, 'ဒဂုံမြို့သစ်ခရိုင်', 3, 3, '2025-11-26 13:07:14', NULL),
(23, 'တွံတေးခရိုင်', 3, 3, '2025-11-26 14:01:57', NULL),
(24, 'ပုသိမ်ခရိုင်', 3, 7, NULL, NULL),
(25, 'မအူပင်ခရိုင်', 3, 7, NULL, NULL),
(26, 'မြန်အောင် ခရိုင်', 3, 7, NULL, NULL),
(27, 'ဖျာပုံခရိုင်', 3, 7, NULL, NULL),
(28, 'မြောင်းမြခရိုင်', 3, 7, NULL, NULL),
(29, 'လပွတ္တာခရိုင်', 3, 7, NULL, NULL),
(30, 'ကျုံပျော်ခရိုင်', 5, 7, NULL, NULL),
(31, 'ဟင်္သာတခရိုင်', 5, 7, NULL, NULL);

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

--
-- Dumping data for table `events`
--

INSERT INTO `events` (`id`, `title`, `start`, `end`, `session_id`, `created_at`, `updated_at`) VALUES
(1, 'ကျောင်းတွင်း သစ်ပင်စိုက်ရန်', '2025-06-13 00:00:00', '2025-06-14 00:00:00', 1, '2025-06-12 04:05:28', '2025-06-12 04:05:28'),
(2, 'Mother Day', '2025-06-13 00:00:00', '2025-06-14 00:00:00', 1, '2025-06-12 04:05:43', '2025-06-12 04:05:43'),
(9, 'December Holiday', '2025-12-01 00:00:00', '2025-12-02 00:00:00', 1, '2025-06-24 02:08:51', '2025-06-24 02:08:51'),
(10, 'December Holiday', '2025-12-02 00:00:00', '2025-12-03 00:00:00', 1, '2025-06-24 02:08:55', '2025-06-24 02:08:55'),
(11, 'December Holiday', '2025-12-03 00:00:00', '2025-12-04 00:00:00', 1, '2025-06-24 02:08:57', '2025-06-24 02:08:57'),
(12, 'December Holiday', '2025-12-04 00:00:00', '2025-12-05 00:00:00', 1, '2025-06-24 02:08:59', '2025-06-24 02:08:59'),
(13, 'December Holiday', '2025-12-05 00:00:00', '2025-12-06 00:00:00', 1, '2025-06-24 02:09:03', '2025-06-24 02:09:03'),
(14, 'December Holiday', '2025-12-08 00:00:00', '2025-12-09 00:00:00', 1, '2025-06-24 02:09:47', '2025-06-24 02:09:47'),
(15, 'December Holiday', '2025-12-09 00:00:00', '2025-12-10 00:00:00', 1, '2025-06-24 02:09:50', '2025-06-24 02:09:50'),
(16, 'December Holiday', '2025-12-10 00:00:00', '2025-12-11 00:00:00', 1, '2025-06-24 02:09:52', '2025-06-24 02:09:52'),
(17, 'December Holiday', '2025-12-11 00:00:00', '2025-12-12 00:00:00', 1, '2025-06-24 02:09:54', '2025-06-24 02:09:54'),
(18, 'December Holiday', '2025-12-12 00:00:00', '2025-12-13 00:00:00', 1, '2025-06-24 02:09:57', '2025-06-24 02:09:57'),
(20, 'အာဇာနည်နေ့ Event', '2025-07-19 00:00:00', '2025-07-20 00:00:00', 1, '2025-07-02 15:47:11', '2025-07-02 15:47:11'),
(21, 'ဝါဆိုလပြည့်- ဓမ္မစကြာနေ့', '2025-07-09 00:00:00', '2025-07-10 00:00:00', 1, '2025-07-07 16:47:36', '2025-07-07 16:47:36'),
(22, 'မိဘဆရာအစည်းအဝေး', '2025-07-31 00:00:00', '2025-08-01 00:00:00', 1, '2025-07-10 01:20:17', '2025-07-10 01:20:17'),
(23, 'test', '2025-07-31 00:00:00', '2025-08-01 00:00:00', 1, '2025-07-10 01:20:25', '2025-07-10 01:20:25'),
(24, 'သတင်းကျွတ်လပြည့်', '2025-10-06 00:00:00', '2025-10-07 00:00:00', 1, '2025-08-11 19:33:19', '2025-08-11 19:33:19'),
(25, 'သတင်းကျွတ်လပြည့်', '2025-10-07 00:00:00', '2025-10-08 00:00:00', 1, '2025-08-11 19:33:30', '2025-08-11 19:33:30'),
(26, 'သင်္ကြန်ရုံးပိတ်ရက်', '2025-04-14 00:00:00', '2025-04-15 00:00:00', 1, '2025-08-11 19:37:34', '2025-08-11 19:37:34'),
(27, 'သင်္ကြန်ရုံးပိတ်ရက်', '2025-04-15 00:00:00', '2025-04-16 00:00:00', 1, '2025-08-11 19:37:37', '2025-08-11 19:37:37'),
(28, 'သင်္ကြန်ရုံးပိတ်ရက်', '2025-04-16 00:00:00', '2025-04-17 00:00:00', 1, '2025-08-11 19:37:39', '2025-08-11 19:37:39'),
(29, 'သင်္ကြန်ရုံးပိတ်ရက်', '2025-04-17 00:00:00', '2025-04-18 00:00:00', 1, '2025-08-11 19:37:41', '2025-08-11 19:37:41'),
(30, 'သင်္ကြန်ရုံးပိတ်ရက်', '2025-04-18 00:00:00', '2025-04-19 00:00:00', 1, '2025-08-11 19:37:43', '2025-08-11 19:37:43'),
(31, 'TEST', '2025-08-15 00:00:00', '2025-08-16 00:00:00', 1, '2025-08-13 15:45:17', '2025-08-13 15:45:17');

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
(2, 'Chapter End Test Exam', '2025-07-10 21:30:00', '2025-07-10 10:15:00', 6, 5, 1, 1, '2025-07-10 01:11:31', '2025-08-29 17:16:10', 1),
(3, 'Chapter End Test Exam', '2025-10-08 09:00:00', '2025-10-08 12:00:00', 6, 6, 1, 1, '2025-07-16 14:15:22', '2025-08-29 17:16:25', 1),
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
(45, 'StudentDataMigration', NULL, 3, 1, '2025-12-24 06:21:20', '2025-12-24 06:39:40', 'student.studentDataMigration', 'bi-building', NULL, NULL);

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
(146, 27, 'D', 'Staff', '2025-09-28 20:17:14', '2025-11-19 08:31:44'),
(147, 28, 'D', 'Staff', '2025-09-28 20:17:14', '2025-11-19 08:31:44'),
(148, 29, 'D', 'Staff', '2025-09-28 20:17:14', '2025-11-19 08:31:44'),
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
(166, 45, 'RW', 'Staff', '2025-12-23 23:53:28', '2025-12-23 23:53:28');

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

--
-- Dumping data for table `notices`
--

INSERT INTO `notices` (`id`, `notice`, `session_id`, `created_at`, `updated_at`, `from_date`, `to_date`, `notice_type`, `class_id`, `notice_title`) VALUES
(10, '<p>ကျောင်းသားမိဘ စုံညီတွေ့ဆုံပွဲ</p>', 1, '2025-10-27 19:48:36', '2025-11-11 16:57:36', '2025-11-13 02:44:00', '2025-11-16 02:44:00', 'oncampus', 12, 'တွေ့ဆုံပွဲ'),
(11, '<p><strong>Grade 6 exam testing</strong></p>', 1, '2025-11-03 21:17:49', '2025-11-04 16:46:14', '2025-11-06 04:17:00', '2025-11-07 04:17:00', 'online', 6, 'EXAM GRADE 6'),
(12, '<ul><li>GRADE 10 EXAM</li><li>GRADE 11 EXAM</li><li>exam 3</li></ul>', 1, '2025-11-03 21:22:04', '2025-11-04 18:10:44', '2025-11-09 04:21:00', '2025-11-10 04:21:00', 'oncampus', 11, 'EXAMS (GRADE 10 & GRADE 11 ) '),
(13, '<p><strong>EXAM&nbsp;</strong></p><p><strong>စာမေးပွဲကို အချိန်မှီလာရောက်ကြဖို့ အရေးကြီးပါတယ်&nbsp;</strong></p><ol><li>ခဲတံ</li><li>ပေတံ</li><li>ဘောပင်</li><li>ခဲဖျက်&nbsp;</li></ol><p>&nbsp;</p>', 1, '2025-11-10 00:49:58', '2025-11-10 00:49:58', '2025-11-10 07:48:00', '2025-11-15 07:48:00', 'online', 6, NULL);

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
(25, 28, 6, 1, 1, 'G6-0304', '2025-06-30 19:35:24', '2025-11-09 21:37:41'),
(26, 29, 6, 1, 1, 'G6-0307', '2025-06-30 19:38:52', '2025-11-09 21:42:30'),
(28, 33, 6, 1, 1, 'G6-0308', '2025-07-05 19:49:45', '2025-11-10 19:50:16'),
(30, 35, 8, 1, 1, 'G8-0302', '2025-07-06 00:19:59', '2025-11-09 21:43:07'),
(31, 36, 10, 1, 1, '0017', '2025-07-06 00:43:57', '2025-08-03 20:05:34'),
(32, 37, 10, 1, 1, '0220', '2025-07-06 00:47:19', '2025-08-03 19:53:50'),
(33, 38, 10, 1, 1, '0102', '2025-07-06 00:50:04', '2025-08-03 19:58:07'),
(34, 39, 10, 1, 1, '0049', '2025-07-06 03:25:38', '2025-08-03 20:05:18'),
(35, 40, 10, 1, 1, '0301', '2025-07-06 03:30:39', '2025-08-03 20:23:48'),
(36, 41, 11, 1, 1, '0129', '2025-07-06 11:36:43', '2025-08-14 19:18:29'),
(37, 42, 11, 1, 1, '0127', '2025-07-06 11:44:47', '2025-08-14 19:20:03'),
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
(6, 'ရှမ်းပြည်နယ်', 12, '2025-06-16 01:42:08', NULL),
(7, 'ဧရာဝတီတိုင်း‌ဒေသကြီး', 14, '2025-06-16 01:42:08', NULL),
(8, 'ကချင်ပြည်နယ်', 1, '2025-06-16 01:42:08', NULL),
(9, 'ချင်းပြည်နယ်', 4, '2025-11-26 12:56:07', NULL),
(10, 'ကယားပြည်နယ်', 2, '2025-11-26 12:56:48', NULL),
(11, 'ကရင်ပြည်နယ်', 3, '2025-11-26 12:56:46', NULL),
(12, 'မွန်ပြည်နယ်', 10, '2025-11-26 12:56:43', NULL),
(13, 'ရခိုင်ပြည်နယ်', 11, '2025-11-26 12:56:40', NULL),
(14, 'မကွေးတိုင်းဒေသကြီး', 8, '2025-11-26 12:56:37', NULL),
(15, 'နေပြည်တော် ပြည်ထောင်စုနယ်မြေ', 6, '2025-11-26 12:56:32', NULL),
(16, 'စစ်ကိုင်းတိုင်းဒေသကြီး', 5, '2025-11-26 12:56:26', NULL);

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
(50, 'ရေနံသာကျောင်းတိုက်', '1', '09789987666', 'topone@gmail.com', '1', 12, 28, 'အမှတ်(၇) တိုက်ကြီးမြို့နယ်ရန်ကုန်', '2025-11-17 01:39:07', '2025-11-26 06:55:15', 3, 'တိုင်းဒေသကြီးအစိုးရ', 3),
(51, 'ရေနံသာကျောင်းတိုက်(၂)', '1', '0912345678', 'tst@gmail.com', '1', 10, 32, 'tst', '2025-11-17 21:03:11', '2025-11-26 06:58:15', 3, 'ဦးစီးဌာန', 14),
(52, 'ရေနံသာကျောင်းတိုက်(၃)', '1', NULL, NULL, '1', 11, 28, 'Yangon, Insein', '2025-11-18 14:27:52', '2025-11-26 06:58:26', 3, 'တိုင်းဒေသကြီးအစိုးရ', 3),
(53, 'ရေနံသာကျောင်းတိုက်(၄)', '1', NULL, NULL, '1', 10, 34, 'tst', '2025-11-18 19:44:49', '2025-11-26 06:57:40', 3, 'ဦးစီးဌာန', 4),
(54, 'ပြည်သာယာကျောင်းတိုက်', '1', NULL, NULL, '1', 13, 26, 'အမှတ်(၆) နွားထိုးကြီး', '2025-11-20 02:55:53', '2025-11-26 06:56:06', 5, 'ဦးစီးဌာန', 6),
(55, 'အထက(၃)လေသာ', 'အထက', NULL, NULL, '1', 10, 33, 'လေသာရပ်ကွက်', '2025-11-23 03:20:04', '2025-11-26 06:55:42', 3, 'ဦးစီးဌာန', 4),
(56, 'အမက(၁)ရွှေကျောင်း', '၁', '၀၉၇၈၅၉၅၄၆၃၆', NULL, '1', 10, 38, 'tst', '2025-11-23 05:44:14', '2025-11-26 06:57:21', 3, 'ဦးစီးဌာန', 16),
(57, 'ချမ်းအေးသာစည်ကျောင်း', '1', NULL, NULL, '1', 13, 26, 'အမှတ်(၅) အထက', '2025-11-24 05:30:21', '2025-11-26 06:57:03', 5, 'ကိုယ်ထူကိုယ်ထ', 6),
(58, 'မူလွန်', '1', '0912345678', 'tst@gmail.com', '1', 10, 27, 'ရန်ကုန်တိုက်ကြီး', '2025-11-24 07:15:29', '2025-11-26 06:56:51', 3, 'ဦးစီးဌာန', 12),
(59, 'ပြည်သာအေး(ကိုယ်ပိုင်အထက်တန်းကျောင်း)', NULL, '0912345678', 'tst@gmail.com', '1', NULL, 26, 'testing', '2025-11-25 04:05:20', '2025-11-26 06:56:42', 5, 'ဦးစီးဌာန', 6),
(60, 'Top Star Private School', NULL, '0912345678', 'tsps@gmail.com', '1', 10, 28, 'YGN', '2025-11-25 04:06:45', '2025-11-26 06:56:33', 3, 'ကိုယ်ထူကိုယ်ထ', 3),
(61, 'အထက(၂)တိုက်ကြီး', NULL, '၀၉၇၈၅၉၅၄၆၃၆', 'teikkyi@gmail.com', '1', NULL, 28, 'တိုက်ကြီး', '2025-11-25 22:01:33', '2025-11-26 06:56:23', 3, 'ကိုယ်ထူကိုယ်ထ', 3),
(62, 'Top One Private School', NULL, '0912345678', 'tst@gmail.com', '1', 13, 26, 'tst', '2025-11-26 06:41:21', '2025-11-26 06:41:21', 5, 'ဦးစီးဌာန', 6),
(63, 'New Days Private School', NULL, '0912345678', 'tst@gmail.com', '1', NULL, 30, 'tst', '2025-11-26 06:50:55', '2025-11-26 06:50:55', 3, 'တိုင်းဒေသကြီးအစိုးရ', 13),
(64, 'မူလွန်', NULL, '0912345678', 'tst@gmail.com', '1', NULL, 39, 'tst', '2025-11-26 06:53:35', '2025-11-26 06:53:35', 3, 'ကိုယ်ထူကိုယ်ထ', 16),
(65, 'EXCELLENT PRIVATE SCHOOL', NULL, '0912345678', 'tst@gmail.com', '1', NULL, 44, 'TST', '2025-11-26 07:05:20', '2025-11-26 07:05:20', 3, 'ဦးစီးဌာန', 18),
(66, 'TO TO Private School', NULL, '0912345678', 'tst@gmail.com', '1', NULL, 45, 'TST', '2025-11-26 07:28:24', '2025-11-26 07:28:24', 3, 'ဦးစီးဌာန', 5),
(67, 'မူလွန်', NULL, '0912345678', 'tst@gmail.com', '1', NULL, 53, 'အအ', '2025-11-26 07:37:50', '2025-11-26 07:37:50', 3, 'ကိုယ်ထူကိုယ်ထ', 22),
(68, 'LEARNER PRIVATE SCHOOL', NULL, '-', NULL, '1', NULL, 58, '-', '2025-11-26 07:40:10', '2025-11-26 07:40:10', 3, 'ဦးစီးဌာန', 20);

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
  `updated_at` timestamp NULL DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Dumping data for table `students`
--

INSERT INTO `students` (`id`, `student_name`, `photo`, `nrc`, `level`, `dob`, `gender`, `regions_state_id`, `distinct_id`, `township_id`, `school_info_id`, `created_at`, `updated_at`) VALUES
(14, 'မောင်ကောင်းခန့်', 'students/9Cwc8d4KfzWodulvNOLUELd1t6zT1YioB5jLYqTd.png', '၉/လဝန(နိုင်) ၀၃၂၈၀၉', 'Level-1', '2013-11-26 00:00:00', 'ကျား', 3, 13, 30, 63, '2025-11-26 06:51:32', '2025-12-24 02:24:35'),
(15, 'ပညာဝတီ', NULL, '၉/လဝန(နိုင်) ၀၃၂၈၀၉', 'Level-1', '2015-11-26 00:00:00', 'သီလရှင်', 3, 16, 39, 64, '2025-11-26 06:54:05', '2025-11-26 07:40:43'),
(16, 'မခင်ခန့်', NULL, '၉/လဝန(နိုင်) ၀၃၂၈၀၉', 'Level-1', '2012-11-26 00:00:00', 'မ', 3, 18, 44, 65, '2025-11-26 07:06:02', '2025-11-26 07:40:55'),
(18, 'မောင်မောင်', NULL, '၉/နထက(နိုင်) ၀၃၂၈၀၉', 'Level-1', '2013-05-14 00:00:00', 'ကျား', 3, 3, 32, 51, '2025-12-14 10:13:26', '2025-12-14 10:13:26'),
(19, 'မောင်တေဇအောင်', NULL, '12/ဒဂန(နိင်)31042', 'Level-1', '2015-12-17 00:00:00', 'ကျား', 3, 22, 53, 67, '2025-12-16 22:56:30', '2025-12-16 22:56:30'),
(20, 'ကျော်ကျော်', 'students/fZo100O20bV2BKBjOLwYedNlL164qfpmrSiNcxOv.jpg', '12/ဥကလ(နိုင်)10998', 'Level-2', '2015-12-08 00:00:00', 'ကျား', 3, 20, 58, 68, '2025-12-24 01:07:37', '2025-12-24 01:07:37'),
(21, 'အရှင် ဇောတိက', 'students/lYz0MdgCTqpSPYLBz9w4J69TPuhUS3j5HpPj97GN.png', '-', 'Level-1', '2022-01-01 00:00:00', 'ကိုရင်', 3, 13, 27, 58, '2025-12-25 20:36:42', '2025-12-25 20:36:42');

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
(25, '0304', 28, '2025-06-30 19:35:24', '2025-11-09 21:37:41'),
(26, '0307', 29, '2025-06-30 19:38:52', '2025-11-09 21:42:30'),
(28, '0308', 33, '2025-07-05 19:49:45', '2025-11-10 19:50:16'),
(30, '0302', 35, '2025-07-06 00:19:59', '2025-11-09 21:43:07'),
(31, '0017', 36, '2025-07-06 00:43:57', '2025-08-03 20:05:34'),
(32, '0220', 37, '2025-07-06 00:47:19', '2025-08-03 19:53:50'),
(33, '0102', 38, '2025-07-06 00:50:04', '2025-08-03 19:58:07'),
(34, '0049', 39, '2025-07-06 03:25:38', '2025-08-03 20:05:18'),
(35, '0301', 40, '2025-07-06 03:30:39', '2025-08-03 20:23:48'),
(36, '0129', 41, '2025-07-06 11:36:43', '2025-08-14 19:18:29'),
(37, '0127', 42, '2025-07-06 11:44:47', '2025-08-14 19:20:03'),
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
(111, 3, 'ဦးဟန်မြင့်ထွန်း', NULL, 'ဒေါ်မွှေးမွှေး', NULL, 'အမှတ်-၅ လယ်ဝေးမြို့', '2025-11-18 19:23:07', '2025-11-25 05:02:32', NULL, NULL, NULL, NULL, NULL),
(112, 4, 'ဉီးကောင်း', '09-420777050', 'ဒေါ်နီလာစိုး', '09-420777050', 'ရန်ကုန်, တိုက်ကြီးမြို့နယ်', '2025-11-20 01:51:03', '2025-11-20 02:10:33', '၉/လဝန(နိုင်) ၀၃၂၈၀၆', '၉/လဝန(နိုင်)  ၁၃၄၇၀၄', 'ကုန်သည်', 'ကုန်သည်', 'ရန်ကုန်, တိုက်ကြီးမြို့နယ်'),
(113, 5, 'ဉီးအောင်', '09-772855367', 'ဒေါ်စန်းစန်းမင်း', '09-772855367', 'အမှတ်(၁၂) မကြီးကြီးလမ်း , စမ်းချောင်းမြို့နယ်', '2025-11-20 02:13:53', '2025-11-20 02:13:53', '၉/သစန(နိုင်) ၀၈၈၇၁၃', '၉/နထက(နိုင်)  ၁၃၄၇၀၄', '-', '-', NULL),
(114, 6, 'ဦးအောင်သက်ကို', '09-772855367', 'ဒေါ်စန်းစန်းမင်း', '09-420777050', 'အမှတ်(၆) နွားထိုးကြီး', '2025-11-20 03:43:43', '2025-11-20 03:43:43', '၉/လဝန(နိုင်)  ၁၂၄၁၁၇', '၉/လဝန(နိုင်)  ၁၃၄၇၀၄', 'Farmer', 'Farmer', NULL),
(115, 7, 'ဉီးကောင်း', '09-772855367', 'ဒေါ်စန်းစန်းမင်း', '09-420777050', 'အမှတ်(၆) နွားထိုးကြီး', '2025-11-20 03:45:45', '2025-11-20 03:45:45', '၉/လဝန(နိုင်) ၁၅၂၃၈၁', '၉/လဝန(နိုင်)  ၁၃၄၇၀၄', '-', '-', NULL),
(116, 8, 'ဦးနေလင်းအောင်', '09-420777050', 'ဒေါ်နီလာစိုး', '09-420777050', 'အမှတ်(၅) တိုက်ကြီးမြို့နယ်ရန်ကုန်', '2025-11-20 03:53:36', '2025-11-20 03:53:36', '၉/လဝန(နိုင်) ၀၃၂၈၀၆', '၉/လဝန(နိုင်)  ၁၃၄၇၀၄', 'Farmer', 'Farmer', 'အမှတ်(၅) တိုက်ကြီးမြို့နယ်ရန်ကုန်'),
(117, 9, 'ဉီးကောင်း', '09-772855367', 'ဒေါ်နီလာစိုး', '09-772855367', 'အမှတ်(၅) အထက', '2025-11-24 05:31:44', '2025-11-24 05:31:44', '၉/လဝန(နိုင်) ၀၃၂၈၀၆', '၉/လဝန(နိုင်)  ၁၃၄၇၀၄', 'Farmer', 'Farmer', 'အမှတ်(၅) အထက'),
(118, 10, 'ဦးနေလင်းအောင်', '09-420777050', 'ဒေါ်နီလာစိုး', '09-772855367', 'YGN', '2025-11-25 02:24:29', '2025-11-25 02:24:29', '၉/လဝန(နိုင်)  ၁၂၄၁၁၇', '၉/လဝန(နိုင်)  ၁၃၄၇၀၄', 'Farmer', 'Farmer', 'YGN'),
(119, 11, 'ဦးနေလင်းအောင်', NULL, 'ဒေါ်စန်းစန်းမင်း', NULL, 'YGN', '2025-11-25 05:03:19', '2025-11-25 05:04:05', NULL, NULL, NULL, NULL, NULL),
(120, 12, 'ဦးအောင်', NULL, 'ဒေါ်ဝေဝေ', NULL, 'နွားထိုးကြီးမြို့ အမှတ်(၅)ရပ်ကွက်', '2025-11-25 21:53:49', '2025-11-25 21:53:49', NULL, NULL, NULL, NULL, NULL),
(122, 14, 'ဦးအောင်သက်ကို', NULL, 'ဒေါ်စန်းစန်းမင်း', NULL, 'ရန်ကုန်တိုင်းဒေသကြီး မှော်ဘီခရိုင် ထန်းတပင်မြို့နယ်', '2025-11-26 06:51:32', '2025-12-24 02:24:37', NULL, NULL, NULL, NULL, NULL),
(124, 16, 'ဉီးကောင်း', NULL, 'ဒေါ်နီလာစိုး', NULL, 'TST', '2025-11-26 07:06:02', '2025-11-26 07:40:55', NULL, NULL, NULL, NULL, NULL),
(126, 18, 'ဦးအောင်နိုင်ဦး', NULL, 'ဒေါ်ပွင့်ဝါ', NULL, 'အမှတ်၁', '2025-12-14 10:13:26', '2025-12-14 10:13:26', NULL, NULL, NULL, NULL, NULL),
(127, 19, 'ဦးတေဇ', NULL, 'ဒေါ်သူဇာအောင်', NULL, 'အမှတ်၁၂ / ဒဂုံမြို့နယ်', '2025-12-16 22:56:31', '2025-12-16 22:56:31', NULL, NULL, NULL, NULL, NULL),
(128, 20, 'ဦးအေးကျော်', NULL, 'ဒေါ်အေးအေး', NULL, '၇ ရပ်ကွက် /အမှတ် 811(ခ) ,မြေညီထပ် / သူရလမ်း / တာမွေ။', '2025-12-24 01:07:38', '2025-12-24 01:10:42', NULL, NULL, NULL, NULL, NULL),
(129, 21, 'ဦးနေလင်းအောင်', NULL, 'ဒေါ်စန်းစန်းမင်း', NULL, 'test', '2025-12-25 20:36:42', '2025-12-25 20:36:42', NULL, NULL, NULL, NULL, NULL);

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
(26, 'နွားထိုးကြီးမြို့နယ်', '2025-11-26 13:09:51', NULL, 6),
(27, 'လှည်းကူး မြို့နယ်', '2025-11-26 13:13:54', NULL, 12),
(28, 'တိုက်ကြီး မြို့နယ်', '2025-11-26 13:14:48', NULL, 3),
(29, 'မှော်ဘီ မြို့နယ်', '2025-11-26 13:15:26', NULL, 13),
(30, 'ထန်းတပင် မြို့နယ်', '2025-11-26 13:16:00', NULL, 13),
(31, 'မင်္ဂလာဒုံ မြို့နယ်', '2025-11-26 13:16:46', NULL, 14),
(32, 'ရွှေပြည်သာ မြို့နယ်', '2025-11-26 13:17:06', NULL, 14),
(33, 'အင်းစိန်မြို့နယ်', '2025-11-26 13:17:50', NULL, 4),
(34, 'လှိုင်သာယာ မြို့နယ်', '2025-11-26 13:18:04', NULL, 4),
(35, 'သန်လျင်မြို့နယ်', '2025-11-26 13:18:42', NULL, 16),
(36, 'သုံးခွ မြို့နယ်', '2025-11-26 13:19:02', NULL, 16),
(37, 'ကော့မှူး မြို့နယ်', '2025-11-26 13:19:31', NULL, 16),
(38, 'ကဆိပ်ကြီးခနောင်တို မြို့နယ်', '2025-11-26 13:19:47', NULL, 16),
(39, 'ဒလမြို့နယ်', '2025-11-26 13:20:12', NULL, 16),
(40, 'တွံတေး မြို့နယ်', '2025-11-26 13:32:46', NULL, 23),
(41, 'ကွမ်းခြံကုန်း မြို့နယ်', '2025-11-26 13:33:12', NULL, 23),
(42, 'အလုံ မြို့နယ်', '2025-11-26 13:33:53', NULL, 18),
(43, 'ကြည့်မြင်တိုင် မြို့နယ်', '2025-11-26 13:34:05', NULL, 18),
(44, 'စမ်းချောင်းမြို့နယ်', '2025-11-26 13:34:23', NULL, 18),
(45, 'ကမာရွတ် မြို့နယ်', '2025-11-26 13:56:59', NULL, 5),
(46, 'ဗဟန်း မြို့နယ်', '2025-11-26 13:57:30', NULL, 5),
(47, 'သာကေတ မြို့နယ်', '2025-11-26 14:03:11', NULL, 21),
(48, 'ပုဇွန်တောင် မြို့နယ်', '2025-11-26 14:03:29', NULL, 21),
(49, 'မင်္ဂလာ‌တောင်ညွန့် မြို့နယ်', '2025-11-26 14:03:49', NULL, 21),
(50, 'ဒေါပုံမြို့နယ်', '2025-11-26 14:04:05', NULL, 21),
(51, 'ဗိုလ်တစ်ထောင် မြို့နယ်', '2025-11-26 14:05:02', NULL, 21),
(52, 'ဒဂုံဆိပ်ကမ်း မြို့နယ်', '2025-11-26 14:05:44', NULL, 22),
(53, 'ဒဂုံမြို့သစ်တောင်ပိုင်း မြို့နယ်', '2025-11-26 14:06:03', NULL, 22),
(54, 'ဒဂုံမြို့သစ်မြောက်ပိုင်း မြို့နယ်', '2025-11-26 14:06:23', NULL, 22),
(55, 'ဒဂုံမြို့သစ်အရှေ့ပိုင်း မြို့နယ်', '2025-11-26 14:06:48', NULL, 22),
(56, 'သင်္ဃန်းကျွန်း မြို့နယ်', '2025-11-26 14:08:18', NULL, 20),
(57, 'တောင်ဥက္ကလာပ မြို့နယ်', '2025-11-26 14:08:33', NULL, 20),
(58, 'တာမွေ မြို့နယ်', '2025-11-26 14:09:00', NULL, 20),
(59, 'ရန်ကင်း မြို့နယ်', '2025-11-26 14:09:18', NULL, 20),
(60, 'ရန်ကင်း မြို့နယ်', '2025-11-26 14:11:30', NULL, 19),
(61, 'မရမ်းကုန်း မြို့နယ်', '2025-11-26 14:11:44', NULL, 19),
(62, 'လှိုင် မြို့နယ်', '2025-11-26 14:12:00', NULL, 19),
(63, 'မြောက်‌ဥက္ကလာပမြို့နယ်', '2025-11-26 14:12:55', NULL, 19);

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
(31, 'ဒေါ်ကြူကြူ', 'Daw Kyu Kyu', 'A-1156', 'Female', 'Barma', '09799041957', 'အမှတ်(၂) လယ်ဝေးမြို့', 'BA,B.ED', '၉/လဝန(နိုင်) ၀၃၂၈၀၉', NULL, NULL, NULL, NULL, 'Teacher', NULL, '$2y$12$/sV1Tjkzle60vV2amUiXUeApiGWQmiABfnLXrf6ToyPe2vKLUEmlS', NULL, '2025-07-05 19:44:33', '2025-09-30 02:29:25', 400000.00, 'ကျောင်းအုပ်ကြီး', 5, 6, 'A-1156', '-', NULL, 0, 0, NULL, NULL, '၉/လဝန(နိုင်) ၀၃၂၈၀၉', NULL, 0, 0, b'0', b'0'),
(58, 'ဦးကျော်သီဟ', 'U Kyaw Thiha', 'A-979', 'Male', 'Barma', '09-400400856', 'အမှတ်(၄)', 'BE (Mechanical)', '၉/လဝန(နိုင်) ၁၆၄၃၈၈', NULL, NULL, NULL, NULL, 'Teacher', NULL, '$2y$12$JZ1S8rEDiHBR4eCQU.FL8.wxzWydlV7QNri/KFfuur8gPsCESWR0.', NULL, '2025-07-15 01:46:35', '2025-08-29 18:13:05', 0.00, 'အထက်တန်းပြ', 5, 6, 'A-979', '-', NULL, 0, 0, NULL, NULL, '၉/လဝန(နိုင်) ၁၆၄၃၈၈', NULL, 0, 0, b'0', b'0'),
(60, 'ဦးသင်းမောင်မြင့်', 'U Thin Maung Myint', 'thinmaungmyint', 'Male', 'Barma', '09-250803340', 'အမှတ်(၅) လယ်ဝေးမြို့', 'B.A(His)', NULL, NULL, NULL, NULL, NULL, 'Teacher', NULL, '$2y$12$JDWcRl36rVTsFv0/VMrlFOLrncOdPo6vYYKT7pmm4WJg1Dnzc4T8C', NULL, '2025-08-13 06:01:46', '2025-08-17 19:09:55', 330000.00, 'အထက်တန်းပြ', 5, 6, 'လျှောက်ထားဆဲ', '-', NULL, 0, 0, NULL, NULL, '၉/လဝန(နိုင်) ၀၆၅၀၃၉', NULL, 0, 0, b'0', b'0'),
(61, 'ဦးဟန်မင်းထွန်း', 'U Han Min Htun', 'A-682', 'Male', 'Barma', '09-420776908', 'အမှတ်(၄) လယ်ဝေးမြို့', 'B.SC(Chem)', NULL, NULL, NULL, NULL, NULL, 'Teacher', NULL, '$2y$12$DfBWpzvwmlWLVzVFK8CM0umuogjnqNC9WtcxIhhZixFFjL4N6botu', NULL, '2025-08-13 06:04:47', '2025-08-17 19:10:31', 400000.00, 'အထက်တန်းပြ', 5, 6, 'A-682', '-', NULL, 0, 0, NULL, NULL, '၉/လဝန(နိုင်) ၀၀၀၀၆၄', NULL, 0, 0, b'0', b'0'),
(62, 'ဒေါ်ယှဉ်ယှဉ်မျိုးထက်', 'Daw YinYin Myo Htet', 'A-2239', 'Female', 'Barma', '09-881217753', 'အမှတ်(၅) လယ်ဝေးမြို့', 'B.A(GEOG)Q', NULL, NULL, NULL, NULL, NULL, 'Teacher', NULL, '$2y$12$rL8shLdVbdRVJ7bAzj8ziuf5rm16tfnIW4ZqDoKSJM5urmbVy1c7e', NULL, '2025-08-13 06:07:04', '2025-08-17 19:10:41', NULL, 'အထက်တန်းပြ', 5, 6, 'A-2239', '-', NULL, 0, 0, NULL, NULL, '၉/လဝန(နိုင်) ၀၀၂၀၅၇', NULL, 0, 0, b'0', b'0'),
(63, 'ဒေါ်တိုးတိုးနိုင်', 'Daw Toe Toe Naing', 'ToeToeNaing', 'Female', 'Barma', '09-428116228', 'အမှတ် ၅၊ လယ်ဝေးမြို့။', 'B.A(myan)', NULL, NULL, NULL, NULL, NULL, 'Teacher', NULL, '$2y$12$aXT5AsV/khcTyL9RujnXUuqxZBMdzXLkPX4PwIgQnlT0mujxkG9z6', NULL, '2025-08-13 12:27:50', '2025-08-17 14:53:43', 500000.00, 'အလယ်တန်း​ပြ', 5, 6, 'လျှောက်ထားဆဲ', '-', NULL, 0, 0, NULL, NULL, '၉/လဝန(နိုင်) ၀၃၆၉၅၈', NULL, 0, 0, b'0', b'0'),
(64, 'ဒေါ်သဲစုလွင်', 'Daw Thel Su Lwin', 'A-958', 'Female', 'Barma', '09-784271590', 'အမှတ် ၆၊ လယ်ဝေးမြို့။', 'B.A(Eng)', NULL, NULL, NULL, NULL, NULL, 'Teacher', NULL, '$2y$12$TVk1TqC7.naOKm/6wz7RN.tK72IfTTdGnJypg7KJ0wJykhnRvIQ7O', NULL, '2025-08-13 12:29:10', '2025-08-17 18:46:52', 410000.00, 'အလယ်တန်း​ပြ', 5, 6, 'A-958', '-', NULL, 0, 0, NULL, NULL, '၉/လဝန(နိုင်) ၂၃၃၆၃၀', NULL, 0, 0, b'0', b'0'),
(67, 'ဒေါ်သူသူလှိုင်လွင်', 'Daw Thu Thu Hlaing Lwin', 'ThuThuHlaingLwin', 'Female', 'Barma', '09892776117', 'အမှတ် ၅၊ လယ်ဝေးမြို့။', 'B.A(Geog)', NULL, NULL, NULL, NULL, NULL, 'Teacher', NULL, '$2y$12$C2F8bmc3Hqt5cY7fWnk4BedRRytbrWi4rTeYjDQ6jVn7HeTVXr8Mi', NULL, '2025-08-13 15:21:14', '2025-08-17 18:47:19', 400000.00, 'အလယ်တန်း​ပြ', 5, 6, 'လျှောက်ထားဆဲ', '-', NULL, 0, 0, NULL, NULL, '၉/ပမန(နိုင်) ၂၈၇၀၈၈', NULL, 0, 0, b'0', b'0'),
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
(116, 'မောင်ဖြိုးခန့်ကျော်', 'မောင်ဖြိုးခန့်ကျော်', 'G12-075', 'Male', NULL, '09679837008', 'ရုန်းတော', NULL, NULL, '/public/upload/student/689f05f0b02a8.jpg', '2007-05-03', NULL, NULL, 'Student', NULL, '$2y$12$twKNTUhwfLk8eNZ0CGjMd.S.WCPK1WexQlliEWWuFStJ3/xek4LD.', NULL, '2025-08-14 21:03:28', '2025-08-14 21:03:28', 0.00, NULL, 5, 6, NULL, NULL, '-', 0, 0, 'bamar', 'naypyitaw', NULL, NULL, 0, 0, b'0', b'0'),
(125, 'ဒေါ်ကြည်ကြည်လှ', 'Daw Kyi Kyi Hla', 'A-1245', 'Male', 'Barma', '09-449417712', 'အမှတ် ၁ ၊ လယ်ဝေးမြို့။', 'B.SC(Chem)', NULL, NULL, NULL, NULL, NULL, 'Teacher', NULL, '$2y$12$q1bPvXJnDaSJ.JyBi1UEHuaIuYSfDvWWQkRyuo/JsQsCVfOX2444O', NULL, '2025-08-17 14:44:29', '2025-08-17 18:56:33', 300000.00, 'အလယ်တန်း​ပြ', 5, 6, 'A-1245', '-', NULL, 0, 0, NULL, NULL, '၉/လဝန(နိုင်) ၀၃၈၅၄၇', NULL, 0, 0, b'0', b'0'),
(126, 'ဒေါ်ညိမ်းအေးသူ', 'Daw Nyein Aye Thu', 'A-1159', 'Female', 'Barma', '09-263333154', 'အမှတ် ၅၊ လယ်ဝေးမြို့။', 'BA(LLB)', NULL, NULL, NULL, NULL, NULL, 'Teacher', NULL, '$2y$12$LbXv7Cq6pYbuuqHSBbqiMuvFviLwXVRxBIlOEP/imaXKlREnIon4S', NULL, '2025-08-17 14:45:54', '2025-08-17 18:58:13', 300000.00, 'အလယ်တန်း​ပြ', 5, 6, 'A-1159', '-', NULL, 0, 0, NULL, NULL, '၉/လဝန(နိုင်) ၀၃၆၉၅၇', NULL, 0, 0, b'0', b'0'),
(127, 'ဦးမောင်မောင်လတ်', 'U Mg Mg Latt', 'A-960', 'Male', 'Barma', '09-786437289', 'အမှတ်(၂) လယ်ဝေးမြို့', 'B.A(His)', NULL, NULL, NULL, NULL, NULL, 'Teacher', NULL, '$2y$12$XnQMchS5HHJyc.Cun/h0VeCa0eCl/4f2wnb8gF3XreIWiZNCxpLCa', NULL, '2025-08-17 14:51:32', '2025-08-17 18:58:56', 400000.00, 'အလယ်တန်း​ပြ', 5, 6, 'A-960', '-', NULL, 0, 0, NULL, NULL, '၉/ဗဟန(နိုင်) ၀၁၉၂၇၈', NULL, 0, 0, b'0', b'0'),
(128, 'ဒေါ်ရီရီလင်း', 'ဒေါ်ရီရီလင်း', 'A-678', 'Female', 'Barma', '09-250090569', 'ရွှေကြာပင်', 'BA(LLB)', NULL, NULL, NULL, NULL, NULL, 'Teacher', NULL, '$2y$12$Z7BRUTTai.2HHsI3WJn.yuTAtMeJ15ahEuct5xmV58ZRHXjGdyTSO', NULL, '2025-08-17 14:53:04', '2025-08-17 18:59:28', 300000.00, 'အလယ်တန်း​ပြ', 5, 6, 'A-678', '-', NULL, 0, 0, NULL, NULL, '၉/လဝန(နိုင်) ၁၄၈၃၅၅', NULL, 0, 0, b'0', b'0'),
(129, 'ဒေါ်မေဦးလွင်', 'Daw May Oo Lwin', 'mayoolwin', 'Male', 'Barma', '09-444111893', 'အမှတ်(၆) လယ်ဝေးမြို့', 'B.A,BED', NULL, NULL, NULL, NULL, NULL, 'Teacher', NULL, '$2y$12$R2geqntDDxhROaLo3PB6iOdXhSwiCYZXrEIBWNysEernIfnMPYK4e', NULL, '2025-08-17 15:05:09', '2025-08-17 19:04:46', 150000.00, 'အထက်တန်းပြ', 5, 6, 'လျှောက်ထားဆဲ', NULL, NULL, 0, 0, NULL, NULL, '၉/လဝန(နိုင်) ၁၅၉၇၃၃', NULL, 0, 0, b'0', b'0'),
(130, 'ဦးအေးမင်းအောင်', 'U Aye Min Aung', 'ayeminaung', 'Male', 'Barma', '09-448549140', 'အမှတ်(၁) လယ်ဝေးမြို့', 'BE(Mechanical) B.SC(Maths)', NULL, NULL, NULL, NULL, NULL, 'Teacher', NULL, '$2y$12$R8rbvzKJnowSZDadDcfIJO0Q0.0RosPiRrVDhvCKIaqUrCUMtuRRG', NULL, '2025-08-17 15:06:58', '2025-08-17 19:05:34', 400000.00, 'အထက်တန်းပြ', 5, 6, '-', '-', NULL, 0, 0, NULL, NULL, '၉/လဝန(နိုင်) ၁၅၁၈၁၃', NULL, 0, 0, b'0', b'0'),
(131, 'ဦးဇော်မျိုးထက်', 'U Zaw Myo Htet', 'zawmyohtet', 'Male', 'Barma', '09-770895647', 'ကန်လှ', 'B.A,(Mya)', NULL, NULL, NULL, NULL, NULL, 'Teacher', NULL, '$2y$12$kcyjN9RGiFK3.XTKBbPAXOhRycV6sYguc167/njLraE0NppjEoeLy', NULL, '2025-08-17 15:08:24', '2025-08-17 19:06:35', 210000.00, 'အထက်တန်းပြ', 5, 6, '-', '-', NULL, 0, 0, NULL, NULL, '၉/လဝန(နိုင်) ၁၆၅၃၄၉', NULL, 0, 0, b'0', b'0'),
(132, 'ဦးဇော်မင်းနိုင်', 'U Zaw Min Naing', '039', 'Male', 'Barma', '09-450805090', 'အမှတ် ၁ ၊ လယ်ဝေးမြို့။', 'B.A,(Eng)', NULL, NULL, NULL, NULL, NULL, 'Teacher', NULL, '$2y$12$gZAVXqgj/DW8vDHXxXTFLeHz3p6CMCtoQyzuo.OJLYZz8dDKU0upW', NULL, '2025-08-17 15:09:50', '2025-08-17 19:07:18', 230000.00, 'အထက်တန်းပြ', 5, 6, '039', '-', NULL, 0, 0, NULL, NULL, '၉/လဝန(နိုင်) ၀၀၀၇၆၄', NULL, 0, 0, b'0', b'0'),
(133, 'ဦးအောင်မြင့်စိုး', 'U Aung Myint Soe', 'aungmyintsoe', 'Male', 'Barma', '09-254286227', 'အမှတ်(၂) လယ်ဝေးမြို့', 'B.Ed', NULL, NULL, NULL, NULL, NULL, 'Teacher', NULL, '$2y$12$7VT4wuZF47IDpe4oDFKgs.d7mjhbedfvGikDcw0vPctq8I4RZerUe', NULL, '2025-08-17 15:11:27', '2025-08-17 19:08:14', 330000.00, 'အထက်တန်းပြ', 5, 6, '-', '-', NULL, 0, 0, NULL, NULL, '၉/လဝန(နိုင်) ၀၀၁၀၁၄', NULL, 0, 0, b'0', b'0'),
(134, 'ဒေါ်နန်းအိခိုင်', 'Daw Nan Ei Khaing', 'naneikhaing', 'Female', 'Barma', '09-406302145', 'အမှတ် ၅၊ လယ်ဝေးမြို့။', 'B.A,Bed', NULL, NULL, NULL, NULL, NULL, 'Teacher', NULL, '$2y$12$mATajJ8s95YwsCSqGew4vOBuA5829oGkKNsHft.d36RqRVbuuZs7u', NULL, '2025-08-17 15:12:45', '2025-08-17 19:08:49', 300000.00, 'အထက်တန်းပြ', 5, 6, '-', '-', NULL, 0, 0, NULL, NULL, '၉/လဝန(နိုင်) ၁၆၁၀၈၃', NULL, 0, 0, b'0', b'0'),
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
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=15;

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
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=32;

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
  MODIFY `id` bigint NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=46;

--
-- AUTO_INCREMENT for table `menu_permissions`
--
ALTER TABLE `menu_permissions`
  MODIFY `id` bigint NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=167;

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
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=18;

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
  MODIFY `id` bigint NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=69;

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
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=22;

--
-- AUTO_INCREMENT for table `student_academic_infos`
--
ALTER TABLE `student_academic_infos`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=111;

--
-- AUTO_INCREMENT for table `student_parent_infos`
--
ALTER TABLE `student_parent_infos`
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=130;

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
  MODIFY `id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=64;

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
