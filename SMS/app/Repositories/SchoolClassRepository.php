<?php

namespace App\Repositories;

use App\Models\SchoolClass;
use App\Interfaces\SchoolClassInterface;
use App\Models\AssignedTeacher;
use App\Models\Promotion;

class SchoolClassRepository implements SchoolClassInterface
{
    public function create($request)
    {
        try {

            $exists = SchoolClass::where('class_name', $request['class_name'])
                                    ->where('session_id', $request['session_id'])
                                    ->exists();

             if ($exists) {throw new \Exception('Class already exists .');}
            
            SchoolClass::create([
                'class_name' => $request['class_name'],
                'session_id' => $request['session_id'],
                'class_fees' => $request['class_fees'],
                'class_fees_type' => $request['class_fees_type'],
                'class_fees_due_day' => $request['class_fees_due_day'],
                'ferry_take_fees' => $request['ferry_take_fees'] ?? 0,
                'hostel_stay_fees' => $request['hostel_stay_fees'] ?? 0,
            ]);
        } catch (\Exception $e) {
            throw new \Exception('Failed to create School Class. ' . $e->getMessage());
        }
    }

    public function getAllBySession($session_id)
    {
        $school_classes = SchoolClass::where('session_id', $session_id)
            ->orderBy('display_order', 'asc')->get();
        return $school_classes;
    }

    public function getAllBySessionAndTeacher($session_id, $teacher_id)
    {
        return AssignedTeacher::with('schoolClass')->where('teacher_id', $teacher_id)
            ->where('session_id', $session_id)
            ->get();
    }
    public function getAllBySessionAndStudent($session_id, $student_id)
    {
        return Promotion::with('schoolClass')->where('student_id', $student_id)
            ->where('session_id', $session_id)
            ->first();
    }

    public function getAllWithCoursesBySession($session_id)
    {
        return SchoolClass::with(['courses', 'syllabi'])
            ->where('session_id', $session_id)
            ->orderBy('display_order', 'asc')
            ->get();
    }

    public function getClassesAndSections($session_id)
    {
        $school_classes = $this->getAllWithCoursesBySession($session_id);

        $sectionRepository = new SectionRepository();

        $school_sections = $sectionRepository->getAllBySession($session_id);

        $data = [
            'school_classes' => $school_classes,
            'school_sections' => $school_sections,
        ];

        return $data;
    }

    public function findById($class_id)
    {
        return SchoolClass::find($class_id);
    }

    public function update($request)
    {
        try {
            SchoolClass::find($request->class_id)->update([
                'class_name'  => $request->class_name,
                'class_fees' => $request->class_fees,
                'class_fees_type' => $request->class_fees_type,
                'class_fees_due_day' => $request->class_fees_due_day,
                'ferry_take_fees' => $request->ferry_take_fees,
                'hostel_stay_fees' => $request->hostel_stay_fees,
            ]);
        } catch (\Exception $e) {
            throw new \Exception('Failed to update School Class. ' . $e->getMessage());
        }
    }

    public function getClassesByTeacher($teacher_id, $session_id)
    {
        $classbyteacherid = SchoolClass::where('session_id', $session_id)
            ->whereHas('assignedTeachers', function ($q) use ($teacher_id) {
                $q->where('teacher_id', $teacher_id)
                    ->where('is_main_on_class_subject', '=', 1);
            })
            ->orderBy('display_order', 'asc')->get();

        return $classbyteacherid;
    }

    public function getClassesByStudent(int $userId, int $sessionId)
    {
        return SchoolClass::where('school_session_id', $sessionId)
            ->whereHas('students', function ($q) use ($userId) {
                $q->where('user_id', $userId);
            })->get();
    }

    public function getClassesBySubjectTeacher($teacher_id, $session_id)
    {
        $classbyteacherid = SchoolClass::where('session_id', $session_id)
            ->whereHas('assignedTeachers', function ($q) use ($teacher_id) {
                $q->where('teacher_id', $teacher_id)
                    ->where('is_main_on_class_subject', '=', 0);
            })
            ->orderBy('class_name', 'asc')->get();

        return $classbyteacherid;
    }
    public function getClassesWithSections($sessionId)
    {
        return SchoolClass::with(['sections' => function ($q) use ($sessionId) {
            $q->where('session_id', $sessionId);
        }])
            ->where('session_id', $sessionId)->orderBy('display_order', 'asc')
            ->get();
    }
}
