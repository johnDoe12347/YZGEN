<?php

namespace App\Repositories;

use App\Models\DailyCpr;
use App\Models\MonthlyCpr;
use App\Models\User;

class MonthlyCprRepository
{
    public function getByClassAndMonth($class_id, $month)
    {
        // dd($month);
        return MonthlyCpr::where('class_id', $class_id)
            ->whereMonth('assessment_month', $month)
            ->with(['student', 'criteria'])
            ->get()
            ->groupBy('student_id');
    }

    public function getDaily5CByClassAndMonth($class_id, $month)
    {
        return DailyCpr::where('class_id', $class_id)
            ->whereMonth('recorded_at', $month)
            ->get()
            ->groupBy('student_id');
    }
    // public function getByClassAndMonth($class_id, $month)
    // {
    //     $currentYear = date('Y');
    //     $nextYearMonths = ['01', '02', '03', '04', '05'];
    //     $year = in_array($month, $nextYearMonths) ? $currentYear + 1 : $currentYear;
    //     $formattedMonth = $year . '-' . $month . '-' . '01';

    //     return MonthlyCpr::where('class_id', $class_id)
    //         ->where('assessment_month', $formattedMonth)
    //         ->with(['student', 'criteria'])
    //         ->get()
    //         ->groupBy(['student_id', 'criteria_id']);
    // }


    public function create(array $rows)
    {
        foreach ($rows as $row) {
            MonthlyCpr::updateOrCreate(
                [
                    'student_id' => $row['student_id'],
                    'class_id' => $row['class_id'],
                    'assessment_month' => $row['assessment_month'],
                    'criteria_id' => $row['criteria_id'],
                ],
                [
                    'grade' => $row['grade'],
                    'notes' => $row['notes'] ?? null,
                ]
            );
        }
    }

    public function getMonthlyCprsByClassAndMonth($class_id = null, $month = null, $search = null)
    {
        $query = MonthlyCpr::with(['student.promotion', 'criteria', 'class']);
        if ($class_id) {
            $query->where('class_id', $class_id);
        }
        if ($month) {
            $query->whereMonth('assessment_month', $month);
        }
        if ($search) {
            $query->whereHas('student', function ($q) use ($search) {
                $q->where('first_name', 'like', "%$search%")->orWhere('last_name', 'like', "%$search%");
            });
        }
        return $query
            ->orderBy('student_id')
            ->orderBy('criteria_id')
            ->paginate(20);
    }

    public function getMonthlyCprsByStudentId($month = null, $student_id)
    {
        $query = MonthlyCpr::with(['student.promotion', 'criteria', 'class'])
            ->where('student_id', $student_id);

        if ($month) {
            $query->whereMonth('assessment_month', $month);
        }

        return $query->orderBy('assessment_month', 'asc')->get();
    }

    
    public function getMonthlyCprsByForStudentId($student_id)
    {
        $query = MonthlyCpr::with(['student.promotion', 'criteria', 'class'])
            ->where('student_id', $student_id);

        return $query->orderBy('assessment_month', 'asc')->get();
    }



    public function findById($id)
    {
        return MonthlyCpr::with(['student.promotion', 'criteria', 'class'])->findOrFail($id);
    }

    public function update($id, array $data)
    {
        $cpr = MonthlyCpr::findOrFail($id);
        $cpr->update($data);
        return $cpr;
    }

    public function delete($id)
    {
        return MonthlyCpr::destroy($id);
    }
}
