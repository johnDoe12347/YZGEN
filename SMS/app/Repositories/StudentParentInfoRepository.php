<?php

namespace App\Repositories;

use App\Models\StudentParentInfo;

class StudentParentInfoRepository
{
    public function store($request, $student_id)
    {
        try {
            StudentParentInfo::create([
                'student_id'    => $student_id,
                'father_name'   => $request['father_name'],
                'father_phone'  => $request['father_phone'],
                'nrc_father'    => $request['nrc_father'] ?? null,
                'mother_name'   => $request['mother_name'],
                'mother_phone'  => $request['mother_phone'],
                'nrc_mother'    => $request['nrc_mother'] ?? null,
                'parent_address' => $request['parent_address'] ?? null,
                'father_occupation' => $request['father_occupation'],
                'mother_occupation' => $request['mother_occupation'],
            ]);
        } catch (\Exception $e) {
            throw new \Exception('Failed to create Student Parent information. ' . $e->getMessage());
        }
    }

    public function getParentInfo($student_id)
    {
        return StudentParentInfo::where('student_id', $student_id)
            ->first();
    }

    public function update($request, $student_id)
    {
        try {
            StudentParentInfo::where('student_id', $student_id)->update([
                'father_name'   => $request['father_name'],
                'father_phone'  => $request['father_phone'],
                'nrc_father'    => $request['nrc_father'] ?? null,
                'mother_name'   => $request['mother_name'],
                'mother_phone'  => $request['mother_phone'],
                'nrc_mother'    => $request['nrc_mother'] ?? null,
                'parent_address' => $request['parent_address'] ?? null,
                'father_occupation' => $request['father_occupation'],
                'mother_occupation' => $request['mother_occupation'],
            ]);
        } catch (\Exception $e) {
            throw new \Exception('Failed to update Student Parent information. ' . $e->getMessage());
        }
    }

    /**
     * Delete parent info for a student
     * @param int $student_id
     * @return void
     */
    public function delete($student_id)
    {
        try {
            StudentParentInfo::where('student_id', $student_id)->delete();
        } catch (\Exception $e) {
            throw new \Exception('Failed to delete Student Parent information. ' . $e->getMessage());
        }
    }
}
