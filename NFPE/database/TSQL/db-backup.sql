-- This script is used to create a backup of the SMS database using mysqldump.
-- mysqldump -u root -p sms-db > backup.sql
--  user credentials and database name should be updated as per your setup.
-- Example command to run this script:
-- DATABASE_URL="mysql://tpadmin_core:C1yBzvtxHzeS@localhost:3306/tpadmin_smscore"
mysqldump -u root -p sms-v1.2 menus > menu_file.sql
mysqldump -u root -p sms-v1.2 menu_permissions > menu_permission_file.sql