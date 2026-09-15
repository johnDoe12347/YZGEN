<?php

namespace App\Interfaces;

interface UserInterface
{
    public function createTeacher($request);

    public function updateTeacher($request);

    public function createStudent($request);

    public function updateStudent($request);

    public function getAllStudents($current_session, $class_id, $section_id);

    public function getAllStudentsBySession($session_id);

    public function getAllStudentsBySessionCount($session_id);

    public function findStudent($id);

    public function findTeacher($id);

    public function getAllTeachers();
    public function getAllStaff();
    public function getTeacherQuery();
    public function getTeacherByClassId($class_id);
    // public function getStudentByClassId($class_id);

    public function changePassword($new_password);

    public function deleteTeacher($id);
    public function deleteStudent($id);
    // public function deleteAllStudents();
    public function deleteAllStudents(?array $studentIds = null);
    public function createUser(array $data);
    public function updateUser(int $id, array $data);
}
