<?php

namespace App\Repositories;

use App\Interfaces\GradingRuleInterface;
use App\Models\GradingRule;

class GradingRuleRepository implements GradingRuleInterface
{

    public function create(array $data)
    {
        return GradingRule::createOrUpdate($data);
    }

    public function getAll($session_id, $filters = [])
    {
        $getgradingrules = GradingRule::with(['schoolClass', 'courses'])
            ->join('school_classes', 'grading_rules.class_id', '=', 'school_classes.id')
            ->join('courses', 'grading_rules.course_id', '=', 'courses.id')
            ->where('grading_rules.session_id', $session_id)
            ->orderBy('school_classes.class_name')
            ->orderBy('courses.course_name')
            ->select(
                'grading_rules.id as id',
                'grading_rules.class_id',
                'grading_rules.course_id',
                'grading_rules.session_id',
                'grading_rules.min_mark',
                'grading_rules.max_mark',
                'grading_rules.grade',
                'school_classes.class_name',
                'courses.course_name'
            );

        if (!empty($filters['class_id']) && $filters['class_id'] != 0) {
            $getgradingrules->where('grading_rules.class_id', $filters['class_id']);
        }

        if (!empty($filters['course_id']) && $filters['course_id'] != 0) {
            $getgradingrules->where('grading_rules.course_id', $filters['course_id']);
        }

        return $getgradingrules->paginate(10)->withQueryString();
    }

    public function findById($id)
    {
        return GradingRule::findOrFail($id);
    }

    public function update($id, array $data)
    {
        $gradingRule = GradingRule::findOrFail($id);
        $gradingRule->update($data);
        return $gradingRule;
    }

    public function delete($id)
    {
        $gradingRule = GradingRule::find($id);

        if (!$gradingRule) {
            return false;
        }
        return $gradingRule->delete();
    }

    public function find()
    {
        return GradingRule::all();
    }

    // Add this method to check duplicates
    public function existsForClassCourseSession($classId, $courseId, $sessionId, $grade, $excludeId = null)
    {
        $query = GradingRule::where([
            'class_id' => $classId,
            'course_id' => $courseId,
            'session_id' => $sessionId,
            'grade' => strtoupper($grade)
        ]);

        if ($excludeId) {
            $query->where('id', '!=', $excludeId);
        }

        return $query->exists();
    }

    public function existsForClassCourseSessionExcludingId($classId, $courseId, $sessionId, $grade, $ignoreId = null)
    {
        return GradingRule::where('class_id', $classId)
            ->where('course_id', $courseId)
            ->where('session_id', $sessionId)
            ->where('grade', strtoupper($grade))
            ->when($ignoreId, function ($query) use ($ignoreId) {
                return $query->where('id', '!=', $ignoreId);
            })
            ->exists();
    }
}
