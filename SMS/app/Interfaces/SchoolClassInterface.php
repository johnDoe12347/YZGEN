<?php

namespace App\Interfaces;

interface SchoolClassInterface
{
    public function create($request);
    public function getAllBySession($session_id);
    public function getAllBySessionAndTeacher($session_id, $teacher_id);
    public function getAllBySessionAndStudent($session_id, $student_id);
    public function getAllWithCoursesBySession($session_id);
    public function getClassesAndSections($session_id);
    public function findById($class_id);
    public function update($request);
    public function getClassesByTeacher($teacher_id, $session_id);
    public function getClassesBySubjectTeacher($teacher_id, $session_id);
    public function getClassesWithSections($session_id);
}
