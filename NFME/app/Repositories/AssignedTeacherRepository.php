<?php

namespace App\Repositories;

use App\Models\Semester;
use App\Models\AssignedTeacher;
use App\Interfaces\AssignedTeacherInterface;

class AssignedTeacherRepository implements AssignedTeacherInterface
{

    public function assign($request)
    {
        try {
            AssignedTeacher::create($request);
        } catch (\Exception $e) {
            throw new \Exception('Failed to assign teacher. ' . $e->getMessage());
        }
    }

    public function getTeacherAssignments($session_id, $teacher_id)
    {
        return AssignedTeacher::with(['schoolClass', 'courses'])
            ->where('session_id', $session_id)
            ->where('teacher_id', $teacher_id)
            ->get();
    }
    public function getAllAssignments($session_id)
    {
        return AssignedTeacher::with([
            'teacher',
            'schoolClass',
            'section',
            'courses',
            'semester'
        ])

            ->where('session_id', $session_id)
            ->orderBy('teacher_id')
            ->get()
            ->groupBy('teacher_id');
    }

    public function getTeacherCourses($session_id, $teacher_id, $semester_id)
    {
        if ($semester_id == 0) {
            $semester_id = Semester::where('session_id', $session_id)->first()->id;
        }
        return AssignedTeacher::with(['courses', 'schoolClass', 'section'])->where('session_id', $session_id)
            ->where('teacher_id', $teacher_id)
            ->where('semester_id', $semester_id)
            ->get();
    }

    public function getAssignedTeacher($session_id, $semester_id, $class_id, $section_id, $course_id)
    {
        if ($semester_id == 0) {
            $semester_id = Semester::where('session_id', $session_id)->first()->id;
        }
        return AssignedTeacher::where('session_id', $session_id)
            ->where('semester_id', $semester_id)
            ->where('class_id', $class_id)
            ->where('section_id', $section_id)
            ->where('course_id', $course_id)->first();
    }

    public function getAssignedTeachersList($session_id, $position = null)
    {
        return AssignedTeacher::with(['teacher', 'courses', 'semester', 'schoolClass'])
            ->where('session_id', $session_id)
            ->whereHas('teacher', function ($q) {
                $q->where('teacher_level', '<>', 'ကျောင်းဝန်ထမ်း');
            })
            ->when($position, function ($query, $position) {
                $query->whereHas('teacher', function ($q) use ($position) {
                    $q->where('teacher_level', $position);
                });
            })
            ->when($search = request('search'), function ($query) use ($search) {
                $query->whereHas('teacher', function ($q) use ($search) {
                    $q->where('first_name', 'like', "%$search%")
                        ->orWhere('last_name', 'like', "%$search%");
                });
            })
            ->paginate(5);
    }
    public function update($id, array $data)
    {
        $assignment = AssignedTeacher::findOrFail($id);
        $assignment->update($data);
    }
}
