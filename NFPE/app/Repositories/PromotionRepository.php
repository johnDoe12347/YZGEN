<?php

namespace App\Repositories;

use App\Models\Promotion;
use App\Models\Student;
use App\Models\Students;
use Illuminate\Support\Facades\DB;

class PromotionRepository
{
    /**
     * Promote single student
     */
    public function promoteStudent($studentId, $newLevel, $sessionId)
    {
        DB::transaction(function () use ($studentId, $newLevel, $sessionId) {
            //  Save promotion history
            Promotion::updateOrCreate([
                'student_id' => $studentId,
                'level'      => $newLevel,
                'session_id' => $sessionId,
            ]);
        });
    }

    public function assignClassSection($request, $student_id, $session_id)
    {
        try {
            Promotion::create([
                'student_id'     => $student_id,
                'session_id'     => $session_id,
                'level'          => $request['level'],
            ]);
        } catch (\Exception $e) {
            throw new \Exception('Failed to add Student. ' . $e->getMessage());
        }
    }
    public function deleteStudentPromotions(array $studentIds = null)
    {
        if ($studentIds && count($studentIds) > 0) {
            Promotion::whereIn('student_id', $studentIds)->delete();
        } else {
            Promotion::query()->delete();
        }
    }
    public function update($request, $student_id)
    {
        try {
            $promotion = Promotion::where('student_id', $student_id)->first();

            $data = [
                'level' => $request->input('level'),
            ];

            if ($promotion) {
                $promotion->update($data);
            } else {
                $data['student_id'] = $student_id;
                Promotion::create($data);
            }
        } catch (\Exception $e) {
            throw new \Exception('Failed to update Student promotion information. ' . $e->getMessage());
        }
    }
}
