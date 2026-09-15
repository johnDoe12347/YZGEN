<?php

namespace App\Interfaces;

interface AssignedTeacherInterface {
    public function assign(array $data);
    public function getTeacherCourses($session_id, $teacher_id, $semester_id);
    public function getAssignedTeacher($session_id, $semester_id, $class_id, $section_id, $course_id);
    public function checkClassOwnerTeacher($session_id, $user_id);
}