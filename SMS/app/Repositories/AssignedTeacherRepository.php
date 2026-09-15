<?php

namespace App\Repositories;

use App\Models\Semester;
use App\Models\AssignedTeacher;
use App\Interfaces\AssignedTeacherInterface;

class AssignedTeacherRepository implements AssignedTeacherInterface
{

    public function assign(array $data)
    {
        try {
            // Prevent duplicate teacher assignment
            $this->isSameTeacherAssigned(
                $data['class_id'],
                $data['teacher_id'],
                $data['course_id']
            );
            // dublicate main teachers
            $this->isMainTeacherExists(
                $data['class_id'],
                $data['is_main_on_class_subject']
            );

            AssignedTeacher::create($data);
        } catch (\Exception $e) {
            throw new \Exception($e->getMessage());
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
        ])->where('session_id', $session_id)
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
        try {
            $this->isMainTeacherExists(
                $data['class_id'],
                $data['is_main_on_class_subject'],
                $id
            );

            $assignment = AssignedTeacher::findOrFail($id);
            $assignment->update($data);
        } catch (\Exception $e) {
            throw new \Exception($e->getMessage());
        }
    }


    // Helper Function for Teacher Assign Check
    public function isSameTeacherAssigned($class_id, $teacher_id, $course_id)
    {
        $IssameTeacherAssigned = AssignedTeacher::where('class_id', $class_id)
            ->where('teacher_id', $teacher_id)
            ->where('course_id', $course_id)
            ->exists();

        if ($IssameTeacherAssigned) {
            throw new \Exception('This teacher is already assigned to this class.');
        }
        return $IssameTeacherAssigned;
    }

    public function isMainTeacherExists($class_id, $is_main_on_class_subject, $ignoreId = null)
    {
        //  when is_main_on_class_subject is 0 status
        if ((int)$is_main_on_class_subject !== 1) {
            return;
        }

        $query = AssignedTeacher::where('class_id', $class_id)
            ->where('is_main_on_class_subject', 1);

        // Ignore current record when updating
        if ($ignoreId) {
            $query->where('id', '!=', $ignoreId);
        }

        if ($query->exists()) {
            throw new \Exception('This class already has a main class teacher.');
        }
    }

    public function checkClassOwnerTeacher($session_id, $user_id)
    {
        $isClassOwnerTeacher = AssignedTeacher::where('session_id', $session_id)
            ->where('is_main_on_class_subject', 1)
            ->where('teacher_id', $user_id)
            ->exists();
        return $isClassOwnerTeacher;
    }
    public function isClassOwnerTeacher($sessionId, $teacherId)
    {
        return AssignedTeacher::where('teacher_id', $teacherId)
            ->where('session_id', $sessionId)
            ->where('is_main_on_class_subject', 1)
            ->exists();
    }

    public function isSubjectTeacher($sessionId, $teacherId)
    {
        return AssignedTeacher::where('teacher_id', $teacherId)
            ->where('session_id', $sessionId)
            ->where('is_main_on_class_subject', 0)
            ->exists();
    }


    public function getTeacherSubjectsBySession($teacherId, $sessionId)
    {
        return AssignedTeacher::query()
            ->join('courses', 'courses.id', '=', 'assigned_teachers.course_id')
            ->where('assigned_teachers.teacher_id', $teacherId)
            ->where('assigned_teachers.session_id', $sessionId)
            ->select('courses.id', 'courses.course_name')
            ->distinct()
            ->get();
    }
}
