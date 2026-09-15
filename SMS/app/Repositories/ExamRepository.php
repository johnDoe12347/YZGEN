<?php

namespace App\Repositories;

use App\Models\Exam;
use App\Models\AssignedTeacher;
use App\Models\Semester;
use App\Models\SchoolClass;
use App\Interfaces\ExamInterface;
use Illuminate\Support\Facades\DB;

class ExamRepository implements ExamInterface
{
    public function create(array $data)
    {
        try {
            Exam::create($data);
        } catch (\Exception $e) {
            throw new \Exception('Failed to create exam. ' . $e->getMessage());
        }
    }

    public function delete($id)
    {
        try {
            Exam::destroy($id);
        } catch (\Exception $e) {
            throw new \Exception('Failed to delete exam. ' . $e->getMessage());
        }
    }
    public function deleteExam($id)
    {
        try {
            DB::transaction(function () use ($id) {
                Exam::where('id', $id)->delete();
            });
        } catch (\Exception $e) {
            throw new \Exception('Failed to delete Exam. ' . $e->getMessage());
        }
    }
   public function getAll($session_id, $semester_id, $class_id)
    {
        $user = auth()->user();
        if ($semester_id == 0) {
            $semester_id = Semester::where('session_id', $session_id)->value('id');
        }
        $query = Exam::with(['course', 'examRule'])
            ->where('session_id', $session_id)
            ->where('semester_id', $semester_id);

        if ($class_id != 0) {
            $query->where('class_id', $class_id);
        } else {
            if ($user->role === 'Teacher') {
                $teacherClassIds = AssignedTeacher::where('teacher_id', $user->id)
                    ->pluck('class_id')
                    ->unique();

                $query->whereIn('class_id', $teacherClassIds);
            }
        }
        if ($user->role === 'Teacher') {
            $teacherCourseIds = AssignedTeacher::where('teacher_id', $user->id)
                ->pluck('course_id')
                ->unique();

            $query->whereIn('course_id', $teacherCourseIds);
        }
        return $query->paginate(10);
    }


    public function getExamByMonth($session_id, $semester_id, $class_id, $chapter_end_type_id = null)
    {
        if (!$semester_id) {
            $semester_id = Semester::where('session_id', $session_id)->first()?->id;
        }
        if (!$class_id) {
            $class_id = SchoolClass::where('session_id', $session_id)->first()?->id;
        }
        $query = Exam::with('course')
            ->where('session_id', $session_id)
            ->where('class_id', $class_id);

        if ($chapter_end_type_id) {
            $query->where('chapter_end_type_id', $chapter_end_type_id);
        }
        return $query->get();
    }
}
