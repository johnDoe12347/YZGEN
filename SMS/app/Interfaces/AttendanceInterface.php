<?php

namespace App\Interfaces;

interface AttendanceInterface {
    
   // Save attendance
    public function saveAttendance($request);

    // Prepare input for saving
    public function prepareInput($request);

    // Get attendances for a section
    public function getSectionAttendance($class_id, $section_id, $session_id);

    // Get attendances for a course
    public function getCourseAttendance($class_id, $course_id, $session_id);

    // Get attendances for a specific student
    public function getStudentAttendance($session_id, $student_id);

    // CRUD methods
    public function all();
    public function find($id);
    public function create(array $data);
    public function update($id, array $data);
    public function delete($id);

    // Attendance counts
    public function attendanceCount($session_id, $attendance_date);
    public function attendanceCountByTeacherSession($teacher_id, $session_id, $attendance_date);

}