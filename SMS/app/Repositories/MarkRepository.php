<?php

namespace App\Repositories;

use App\Models\Exam;
use App\Models\Mark;
use App\Models\FinalMark;
use App\Interfaces\MarkInterface;
use App\Models\GradingRule;

class MarkRepository implements MarkInterface
{
    public function create($rows)
    {
        try {
            foreach ($rows as $row) {
                Mark::updateOrCreate([
                    'exam_id' => $row['exam_id'],
                    'student_id' => $row['student_id'],
                    'session_id' => $row['session_id'],
                    'class_id' => $row['class_id'],
                    'section_id' => $row['section_id'],
                    'course_id' => $row['course_id']
                ], ['marks' => $row['marks']]);
            }
        } catch (\Exception $e) {
            throw new \Exception('Failed to update students marks. ' . $e->getMessage());
        }
    }

    public function getAll($session_id, $semester_id, $class_id, $section_id = null, $course_id, $exam_ids = null)
    {
        if ($course_id == null) {
            $course_ids = Exam::where('semester_id', $semester_id)->pluck('course_id')->toArray();
            $query = Mark::with('student', 'exam')
                ->whereIn('exam_id', $exam_ids)
                ->where('session_id', $session_id)
                ->whereIn('course_id', $course_ids)
                ->where('class_id', $class_id)
                ->get();
        } else {
            $query = Mark::with('student', 'exam')->where('session_id', $session_id)
                ->whereIn('exam_id', $exam_ids)
                ->where('class_id', $class_id)
                // ->where('section_id', $section_id)// removed for currently 
                ->where('course_id', $course_id)
                ->get();
        }
        return $query;
    }

    public function getAllByStudentId($session_id, $semester_id, $class_id, $section_id, $course_id, $student_id)
    {
        $exam_ids = Exam::where('semester_id', $semester_id)->pluck('id')->toArray();
        return Mark::with('student', 'exam')->where('session_id', $session_id)
            ->whereIn('exam_id', $exam_ids)
            ->where('student_id', $student_id)
            ->where('class_id', $class_id)
            ->where('section_id', $section_id)
            ->where('course_id', $course_id)
            ->get();
    }

    public function getFinalMarksCount($session_id, $semester_id, $class_id, $section_id, $course_id)
    {
        return FinalMark::where('session_id', $session_id)
            ->where('semester_id', $semester_id)
            ->where('class_id', $class_id)
            ->where('section_id', $section_id)
            ->where('course_id', $course_id)
            ->count();
    }

    public function getAllFinalMarks($session_id, $semester_id, $class_id, $section_id, $course_id)
    {
        return FinalMark::with('student')->where('session_id', $session_id)
            ->where('semester_id', $semester_id)
            ->where('class_id', $class_id)
            ->where('section_id', $section_id)
            ->where('course_id', $course_id)
            ->get();
    }

    public function getAllFinalMarksByStudentId($session_id, $student_id, $semester_id, $class_id, $section_id, $course_id)
    {
        return FinalMark::with('student')->where('session_id', $session_id)
            ->where('student_id', $student_id)
            ->where('semester_id', $semester_id)
            ->where('class_id', $class_id)
            ->where('section_id', $section_id)
            ->where('course_id', $course_id)
            ->get();
    }

    public function storeFinalMarks($rows)
    {
        try {
            foreach ($rows as $row) {
                FinalMark::updateOrCreate([
                    'semester_id' => $row['semester_id'],
                    'student_id' => $row['student_id'],
                    'session_id' => $row['session_id'],
                    'class_id' => $row['class_id'],
                    'section_id' => $row['section_id'],
                    'course_id' => $row['course_id']
                ], [
                    'calculated_marks' => $row['calculated_marks'],
                    'final_marks' => $row['final_marks'],
                    'note'  => $row['note'],
                ]);
            }
        } catch (\Exception $e) {
            throw new \Exception('Failed to update students final marks. ' . $e->getMessage());
        }
    }

    public function getMarksByClassAndMonth($class_id, $chapter_end_type_id)
    {
        return Mark::with(['student', 'promotion', 'exam.course', 'exam.examRule'])
            ->where('class_id', $class_id)
            ->whereHas('exam', function ($query) use ($chapter_end_type_id) {
                $query->where('chapter_end_type_id', $chapter_end_type_id);
            })
            ->when($search = request('search'), function ($query) use ($search) {
                $query->whereHas('student', function ($q) use ($search) {
                    $q->where('first_name', 'like', "%$search%")
                        ->orWhere('last_name', 'like', "%$search%");
                });
            })
            ->orderBy('student_id')
            ->orderBy('exam_id')
            ->get();
    }

    public function getMarksByStudent($studentId, $classId, $chapterEndTypeId)
    {
        return Mark::with(['student', 'promotion', 'exam.course', 'exam.examRule'])
            ->where('student_id', $studentId)
            ->when($classId, function ($q) use ($classId) {
                $q->where('class_id', $classId);
            })
            ->when($chapterEndTypeId, function ($q) use ($chapterEndTypeId) {
                $q->whereHas('exam', function ($examQ) use ($chapterEndTypeId) {
                    $examQ->where('chapter_end_type_id', $chapterEndTypeId);
                });
            })
            ->orderBy('exam_id')
            ->get();
    }

    public function calculateGradeByGradeRules($session_id, $class_id, $course_id, $mark)
    {
        $mark = (float) $mark;

        $gradeRule = GradingRule::where('session_id', $session_id)
            ->where('class_id', $class_id)
            ->where('course_id', $course_id)
            ->where('min_mark', '<=', $mark)
            ->where('max_mark', '>=', $mark)
            ->first();

        if (!$gradeRule) {
            logger()->debug("No grade rule found", [
                'session_id' => $session_id,
                'class_id' => $class_id,
                'course_id' => $course_id,
                'mark' => $mark,
            ]);
        }

        return $gradeRule ? $gradeRule->grade : null;
    }

}
