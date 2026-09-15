<?php

namespace App\Interfaces;

interface StudentsInterface
{
    public function all();
    public function paginate($perPage);
    public function find($id);
    public function create(array $data);
    public function update($id, array $data);
    public function delete($id);
    public function allForSims($request, $current_school_session_id);
    public function deleteAllStudents();
    public function getMaxStudentNumber();
    public function inactiveStudent(int $student_id, array $data);
     public function getInactiveStudent( $request, $current_school_session_id, $isPrint = false);
     public function exportExcelStudents($request,$current_session_id);
      public function storeDocuments($files, $studentId, $sessionId);
}
