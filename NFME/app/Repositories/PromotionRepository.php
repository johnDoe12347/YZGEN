<?php

namespace App\Repositories;

use App\Models\Promotion;
use App\Models\StudentCertificate;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Auth;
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

    public function createStudentCertificate($student, $promotion, $data)
    {    
        try {
            $user = Auth::user();
            StudentCertificate::create([
                'student_id' => $student->id,
                'promotion_id' => $promotion->id ?? null,
                'completed_level' => $student->level,
                'certificate_no' => $data['certificate_no'],
                'session_id' => $student->session_id,
                'issued_at' => now(),
                'issued_by' => $user->id,
                'file_path' => $data['file_path'],
                'school_organization_name' => $student->schoolInfo->school_name ?? '',
                'school_info_id' => $student->school_info_id,
                'regions_state_id' => $student->regions_state_id,
                'distinct_id' => $student->distinct_id,
                'township_id' => $student->township_id,
                'generated_status' => 'generated',
            ]);
        } catch (\Exception $e) {
            throw new \Exception('Failed to create student certificate. ' . $e->getMessage());
        }
    }
}
