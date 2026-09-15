<?php

namespace App\Interfaces;

interface AttendanceInterface {
    
    public function saveAttendance($request);

    public function getSectionAttendance($class_id, $section_id, $session_id);

    public function getCourseAttendance($class_id, $course_id, $session_id);

    public function getStudentAttendance($session_id, $student_id);

    public function all();
    public function find($id);
    public function create(array $data);
    public function update($id, array $data);
    public function delete($id);
}