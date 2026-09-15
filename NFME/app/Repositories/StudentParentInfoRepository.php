<?php

namespace App\Repositories;

use App\Models\StudentParentInfo;
use Illuminate\Http\Request;

class StudentParentInfoRepository
{
    public function store($request, $student_id)
    {
        try {
            StudentParentInfo::create([
                'student_id'    => $student_id,
                'father_name'     => $request->father_name,
                // 'father_phone'  => $request['father_phone'],
                // 'nrc_father'    => $request['nrc_father'] ?? null,
                'mother_name'     => $request->mother_name,
                // 'mother_phone'  => $request['mother_phone'],
                // 'nrc_mother'    => $request['nrc_mother'] ?? null,
                'parent_address' => $request['parent_address'] ?? null,
                // 'parent_address2' => $request['parent_address2'] ?? null,
                // 'father_occupation' => $request['father_occupation'] ?? null,
                // 'mother_occupation' => $request['mother_occupation'] ?? null,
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

    public function update(Request $request, $student_id)
    {
        try {
            $parentInfo = StudentParentInfo::where('student_id', $student_id)->first();

            $data = [
                'father_name'       => $request->input('father_name'),
                'father_phone'      => $request->input('father_phone'),
                'nrc_father'        => $request->input('nrc_father', null),
                'mother_name'       => $request->input('mother_name'),
                'mother_phone'      => $request->input('mother_phone'),
                'nrc_mother'        => $request->input('nrc_mother', null),
                'parent_address'    => $request->input('parent_address', null),
                'parent_address2'   => $request->input('parent_address2', null),
                'father_occupation' => $request->input('father_occupation', null),
                'mother_occupation' => $request->input('mother_occupation', null),
            ];

            if ($parentInfo) {
                $parentInfo->update($data);
            } else {
                $data['student_id'] = $student_id;
                StudentParentInfo::create($data);
            }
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
    public function deleteByStudentId($studentId)
    {
        StudentParentInfo::where('student_id', $studentId)->delete();
    }
    // public function deleteAllParents()
    // {
    //     StudentParentInfo::query()->delete();
    // }
    public function deleteParents(array $studentIds = null)
    {
        if ($studentIds && count($studentIds) > 0) {
            StudentParentInfo::whereIn('student_id', $studentIds)->delete();
        } else {
            StudentParentInfo::query()->delete();
        }
    }
}
