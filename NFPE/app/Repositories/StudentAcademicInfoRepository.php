<?php

namespace App\Repositories;

use App\Models\StudentAcademicInfo;

class StudentAcademicInfoRepository
{
    public function store($request, $student_id)
    {
        try {
            StudentAcademicInfo::create([
                'student_id'        => $student_id,
                'board_reg_no'      => $request['board_reg_no'],
            ]);
        } catch (\Exception $e) {
            throw new \Exception('Failed to create Student academic information. ' . $e->getMessage());
        }
    }
    public function getAcademicInfo($student_id)
    {
        return StudentAcademicInfo::where('student_id', $student_id)
            ->first();
    }
    public function update($request, $student_id)
    {
        try {
            StudentAcademicInfo::where('student_id', $student_id)->update([
                'board_reg_no' => $request['board_reg_no'],
            ]);
        } catch (\Exception $e) {
            throw new \Exception('Failed to update regist. ' . $e->getMessage());
        }
    }
    /**
     * Delete academic info for a student
     * @param int $student_id
     * @return void
     */
    public function delete($student_id)
    {
        try {
            StudentAcademicInfo::where('student_id', $student_id)->delete();
        } catch (\Exception $e) {
            throw new \Exception('Failed to delete Student academic information. ' . $e->getMessage());
        }
    }
    public function deleteByStudentId($studentId)
    {
        StudentAcademicInfo::where('student_id', $studentId)->delete();
    }
    // public function deleteStudentAcademic()
    // {
    //     StudentAcademicInfo::query()->delete();
    // }
    public function deleteStudentAcademic(array $studentIds = null)
    {
        if ($studentIds && count($studentIds) > 0) {
            StudentAcademicInfo::whereIn('student_id', $studentIds)->delete();
        } else {
            StudentAcademicInfo::query()->delete();
        }
    }
}
