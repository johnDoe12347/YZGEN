<?php

namespace App\Repositories;

use App\Models\AssignedTeacher;
use App\Models\DailyCpr;
use Illuminate\Support\Facades\Auth;
use Carbon\Carbon;

class DailyCprRepository
{
    /**
     * Store a new Daily CPR record
     */
    public function create(array $rows)
    {
        if (empty($rows)) return;

        foreach ($rows as $row) {
            // Ensure old record (same student, class, personal_type, recorded_at) is replaced
            DailyCpr::updateOrCreate(
                [
                    'student_id' => $row['student_id'],
                    'class_id' => $row['class_id'],
                    'assessment_criteria_id' => $row['assessment_criteria_id'],
                    'recorded_at' => $row['recorded_at'],
                ],
                [
                    'grade' => $row['grade'],
                    'notes' => $row['notes'] ?? null,
                    'coursed_teacher_id' => $row['coursed_teacher_id'] ?? 1,
                    'reviewed_teacher_id' => $row['reviewed_teacher_id'] ?? 0,
                    'status' => $row['status']
                ]
            );
        }
    }

    /**
     * Update existing Daily CPR record by ID
     */
    public function update($id, array $data)
    {
        $record = DailyCpr::findOrFail($id);
        $record->update($data);
        return $record;
    }

    /**
     * Delete a record by ID
     */
    public function deleteById($id)
    {
        return DailyCpr::destroy($id);
    }
    public function reviewByOne($id, $reviewTeacherId)
    {
        $tz = 'Asia/Yangon';
        return DailyCpr::where('id', $id)->update(['status' => 'REVIEWED', 'reviewed_teacher_id' => $reviewTeacherId, 'updated_at' => Carbon::now($tz)]);
    }

    /**
     * Delete an existing record for a student/class/personal type/date
     * Useful to prevent duplicates
     */
    public function delete($coursedTeacherId, $studentId, $classId, $assessmentCriteriaId, $recordedAt)
    {
        return DailyCpr::where('student_id', $studentId)
            ->where('class_id', $classId)
            ->where('coursed_teacher_id', $coursedTeacherId)
            ->where('assessment_criteria_id', $assessmentCriteriaId)
            ->whereDate('recorded_at', $recordedAt)
            ->delete();
    }
    /**
     * Get filtered Daily CPR records
     */
    public function getFilteredRecords($class_id = null, $recorded_date_from = null, $recorded_date_to = null)
    {
        $query = DailyCpr::with(['teacher', 'student', 'class', 'assessmentCriteria']);
        if ($class_id) {
            $query->where('class_id', $class_id);
        }
        if ($recorded_date_from && $recorded_date_to) {
            $query->whereBetween('recorded_at', [$recorded_date_from, $recorded_date_to]);
        }
        // return $query->paginate(20);
        return $query->get();
    }
    public function getFilteredRecordsByStudent($studentId, $fromDate = null, $toDate = null)
    {
        $query = DailyCpr::with(['teacher', 'student', 'class', 'assessmentCriteria'])
            ->where('student_id', $studentId);
        //currently we don't need to filter for the reviewid status
        // ->where('status', '=', 'REVIEWED'); // filter by student

        if ($fromDate) {
            $query->whereDate('recorded_at', '>=', $fromDate); // from date
        }

        if ($toDate) {
            $query->whereDate('recorded_at', '<=', $toDate); // to date
        }

        return $query->orderBy('recorded_at', 'desc')->get(); // latest first
    }


    /**
     * Find record by ID
     */
    public function findById($id)
    {
        return DailyCpr::findOrFail($id);
    }
}
