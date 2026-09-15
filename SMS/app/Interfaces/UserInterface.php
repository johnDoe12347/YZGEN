<?php

namespace App\Interfaces;

interface UserInterface
{
    public function createTeacher($request);
    public function updateTeacher($request);
    public function createStudent($request);
    public function updateStudent($request);
    public function getAllStudents($current_session, $class_id, $section_id, $stayHostel, $takeFerry, $search);
    public function getAllStudentsForMarks($current_session, $class_id, $section_id);
    public function getAllStudentsBySession($session_id);
    public function getAllStudentsBySessionCount($session_id);
    public function getFerryStudentCount($session_id);
    public function getHostelStudentCount($session_id);
    public function getMaleHostelStudentCount($session_id);
    public function getFemaleHostelStudentCount($session_id);
    public function findStudent($id);
    public function findTeacher($id);
    public function getAllTeachers();
    public function getMaleFemaleTeacherCount();
    public function getAllStaff();
    public function getTeacherQuery();
    public function getTeacherByClassId($class_id);
    public function createUser(array $data);
    public function updateUser(int $id, array $data);
    // public function getStudentByClassId($class_id);
    public function changePassword($new_password);
    public function deleteTeacher($id);
    public function getAllStudentsByTeacher($teacher_id, $session_id, $search, $class_id);
    public function getAllStudentsBySessionId($session_id);
    public function inactiveStudent(int $student_id, array $data);
    public function IsOverStudentRecordLimit();
}
