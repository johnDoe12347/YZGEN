-- This script is used to create a backup of the SMS database using mysqldump.
-- mysqldump -u root -p sms-db > backup.sql
--  user credentials and database name should be updated as per your setup.
-- Example command to run this script:
-- DATABASE_URL="mysql://tpadmin_core:C1yBzvtxHzeS@localhost:3306/tpadmin_smscore"
mysqldump -u root -p sms-v1.2 menus > menu_file.sql
mysqldump -u root -p sms-v1.2 menu_permissions > menu_permission_file.sql
-----
-- table clean up scripts

DELETE FROM room_asset_items;
DELETE FROM room_asset_header ;
DELETE from notices;
DELETE FROM holidays;
DELETE FROM school_fees_payments;
DELETE from marks;
DELETE from sections;
DELETE from school_infos;
DELETE from quarly_cprs;
DELETE from daily_cprs;
DELETE from school_classes;
DELETE from routines;
DELETE from promotions;
DELETE from grading_systems;
DELETE from grading_rules;
DELETE from exam_rules;
DELETE from exams;
DELETE from events;
DELETE from courses;
DELETE from attendances_staff;
DELETE from attendances;
DELETE from syllabi;
DELETE from teacher_lecture_fees_payments;
DELETE from student_academic_infos ;
DELETE from student_parent_infos;
DELETE from users WHERE role<>'Admin' and role<>'SysAdmin';
