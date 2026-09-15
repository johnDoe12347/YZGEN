<?php

namespace App\Repositories;

use App\Models\User;
use App\Models\Promotion;
use App\Models\StudentCertificate;
use Illuminate\Support\Facades\Auth;
use Illuminate\Support\Facades\DB;

class PromotionRepository
{
    public function assignClassSection($request, $student_id)
    {
        try {
            [$class_id, $section_id] = explode('|', $request['class_section']);

            Promotion::create([
                'student_id'     => $student_id,
                'session_id'     => $request['session_id'],
                'class_id'       => $class_id,
                'section_id'     => $section_id ?: null, // null if no section
                'id_card_number' => $request['id_card_number'],
            ]);
        } catch (\Exception $e) {
            throw new \Exception('Failed to add Student. ' . $e->getMessage());
        }
    }

    public function update($request, $student_id)
    {
        try {
            [$class_id, $section_id] = explode('|', $request['class_section']);
            Promotion::where('student_id', $student_id)
                ->update([
                    'class_id'       => $class_id,
                    'section_id'     => $section_id ?: null, // null if no section
                    'id_card_number' => $request['id_card_number'],
                ]);
        } catch (\Exception $e) {
            throw new \Exception('Failed to update Student. ' . $e->getMessage());
        }
    }

    public function massPromotion($rows)
    {
        try {
            foreach ($rows as $row) {
                Promotion::updateOrCreate([
                    'student_id' => $row['student_id'],
                    'session_id' => $row['session_id'],
                    'class_id' => $row['class_id'],
                    'section_id' => $row['section_id'],
                ], [
                    'id_card_number' => $row['id_card_number'],
                ]);
            }
        } catch (\Exception $e) {
            throw new \Exception('Failed to promote students. ' . $e->getMessage());
        }
    }

    public function getAll($session_id, $class_id)
    {
        return Promotion::with(['student.academic_info'])
            ->where('session_id', $session_id)
            ->where('class_id', $class_id)
            ->paginate(10);
    }

    public function getAllBySession($session_id)
    {
        return Promotion::with('student.academic_info')
            ->where('session_id', $session_id)
            ->paginate(10);
    }


    public function getAllStudentsBySessionCount($session_id)
    {
        $getallstudents = Promotion::selectRaw("
                COUNT(promotions.id) AS total,
                SUM(CASE WHEN users.gender = 'male' THEN 1 ELSE 0 END) AS male,
                SUM(CASE WHEN users.gender = 'female' THEN 1 ELSE 0 END) AS female
            ")
            ->join('users', 'users.id', '=', 'promotions.student_id')
            ->where('users.is_inactive', 0)
            ->where('promotions.session_id', $session_id)
            ->first();
        return [
            'total'  => $getallstudents->total ?? 0,
            'male'   => $getallstudents->male ?? 0,
            'female' => $getallstudents->female ?? 0,
        ];
    }

    public function getAllStudentsByOwnTeacherSessionCount($session_id, $teacher_id, $class_id = null)
    {
        $getstudents = Promotion::selectRaw("
                COUNT(promotions.id) AS total,
                SUM(CASE WHEN users.gender = 'male' THEN 1 ELSE 0 END) AS male,
                SUM(CASE WHEN users.gender = 'female' THEN 1 ELSE 0 END) AS female
            ")
            ->join('assigned_teachers as at', function ($join) use ($teacher_id) {
                $join->on('promotions.class_id', '=', 'at.class_id')
                    ->where('at.teacher_id', $teacher_id)
                    ->where('at.is_main_on_class_subject', 1);
            })
            ->join('users', 'users.id', '=', 'promotions.student_id')
            ->where('users.is_inactive', 0)
            ->where('promotions.session_id', $session_id);

        // Apply class filter if provided
        if ($class_id) {
            $getstudents->where('promotions.class_id', $class_id);
        }

        $data = $getstudents->first();

        return [
            'total'  => $data->total ?? 0,
            'male'   => $data->male ?? 0,
            'female' => $data->female ?? 0,
        ];
    }

    public function getFerryStudentCount($session_id)
    {
        $count = Promotion::where('session_id', $session_id)
            ->whereHas('student', function ($query) {
                $query->where('is_inactive', 0)->where('is_take_ferry', 1);
            })
            ->count();

        return $count;
    }
    public function getHostelStudentCount($session_id)
    {
        $count = Promotion::where('session_id', $session_id)
            ->whereHas('student', function ($query) {
                $query->where('is_inactive', 0)->where('is_stay_hostel', 1);
            })
            ->count();

        return $count;
    }
    public function getMaleHostelStudentCount($session_id)
    {
        $count = Promotion::where('session_id', $session_id)
            ->whereHas('student', function ($query) {
                $query->where('is_inactive', 0)->where('is_stay_hostel', 1)->where('gender', 'male');
            })
            ->count();
        return $count;
    }
    public function getFemaleHostelStudentCount($session_id)
    {
        $count = Promotion::where('session_id', $session_id)
            ->whereHas('student', function ($query) {
                $query->where('is_inactive', 0)->where('is_stay_hostel', 1)->where('gender', 'female');
            })
            ->count();
        return $count;
    }

    public function getMaleStudentsBySessionCount($session_id)
    {
        $allStudents = Promotion::where('session_id', $session_id)->pluck('student_id')->toArray();

        return User::where('gender', 'Male')->where('is_inactive', 0)->where('role', 'student')
            ->whereIn('id', $allStudents)
            ->count();
    }

    public function getAllStudentsBySession($session_id)
    {
        return Promotion::with(['student', 'section'])
            ->where('session_id', $session_id)
            ->get();
    }

    public function getPromotionInfoById($session_id, $student_id)
    {
        return Promotion::with(['student', 'section'])
            ->where('session_id', $session_id)
            ->where('student_id', $student_id)
            ->first();
    }

    public function getClasses($session_id)
    {
        return Promotion::with('schoolClass')->select('class_id')
            ->where('session_id', $session_id)
            ->distinct('class_id')
            ->get();
    }

    public function getSections($session_id, $class_id)
    {
        return Promotion::with('section')->select('section_id')
            ->where('session_id', $session_id)
            ->where('class_id', $class_id)
            ->distinct('section_id')
            ->get();
    }

    public function getSectionsBySession($session_id)
    {
        return Promotion::with('section')->select('section_id')
            ->where('session_id', $session_id)
            ->distinct('section_id')
            ->get();
    }

    /**
     * Delete promotion/class-section assignment for a student
     * @param int $student_id
     * @return void
     */
    public function delete($student_id)
    {
        try {
            Promotion::where('student_id', $student_id)->delete();
        } catch (\Exception $e) {
            throw new \Exception('Failed to delete Promotion/Class assignment. ' . $e->getMessage());
        }
    }


    public function getMaleFemaleStudentCount($session_id)
    {
        try {
            return Promotion::where('session_id', $session_id)
                ->join('users', 'users.id', '=', 'promotions.student_id')
                ->where('users.is_inactive', 0)
                ->selectRaw("
                    SUM(CASE WHEN LOWER(users.gender) = 'male' THEN 1 ELSE 0 END) as male_count,
                    SUM(CASE WHEN LOWER(users.gender) = 'female' THEN 1 ELSE 0 END) as female_count
                ")
                ->first();
        } catch (\Exception $e) {
            throw new \Exception('Failed to get male female student count. ' . $e->getMessage());
        }
    }

    public function createStudentCertificate($student, $promotion, $data)
    {    
        try {
            $user = Auth::user();
            StudentCertificate::create([
                'student_id' => $student->id,
                'promotion_id' => $promotion->id ?? null,
                'completed_level' => $promotion->schoolClass->class_name ?? null,
                'certificate_no' => $data['certificate_no'],
                'session_id' => $promotion->session_id,
                'issued_at' => now(),
                'issued_by' => $user->id,
                'file_path' => $data['file_path'],
                'regions_state_id' => $student->division,
                'distinct_id' => $student->distinct_geo,
                'township_id' => $student->township_id,
                'generated_status' => 'generated',
            ]);
        } catch (\Exception $e) {
            throw new \Exception('Failed to create student certificate. ' . $e->getMessage());
        }
    }
}
