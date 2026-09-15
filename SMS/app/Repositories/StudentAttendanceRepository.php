<?php

namespace App\Repositories;

use App\Models\Attendance;
use Illuminate\Support\Facades\DB;
use App\Http\Requests\AttendanceStoreRequest;
use Carbon\Carbon;

class StudentAttendanceRepository
{
    public function deleteByClassDateSession($class_id, $attendanced_date, $session_id)
    {
        Attendance::where('class_id', $class_id)
            ->whereDate('attendanced_date', $attendanced_date)
            ->where('session_id', $session_id)
            ->delete();
    }

    public function store($request)
    {
        try {
            Attendance::create([
                'student_id' => $request['student_id'],
                'class_id' => $request['class_id'],
                'status' => $request['status'],
                'remarks' => $request['remarks'],
                'attendanced_date' => $request['attendanced_date'],
                'session_id' => $request['session_id'],
                'section_id' => $request['section_id'] ?? null,
            ]);
        } catch (\Exception $e) {
            throw new \Exception('Failed to student attendance process!!. ' . $e->getMessage());
        }
    }

    public function delete($student_id, $class_id, $attendanced_date, $session_id)
    {
        $attendance = Attendance::where('student_id', $student_id)
            ->where('class_id', $class_id)
            ->whereDate('attendanced_date', $attendanced_date)
            ->where('session_id', $session_id)
            ->get();
        try {
            if ($attendance->isNotEmpty()) {
                $attendance->each(function ($record) {
                    $record->delete();
                });
            }
        } catch (\Exception $e) {
            throw new \Exception('Failed to delete attendance: ' . $e->getMessage());
        }
    }

    public function getFilteredAttendances($session_id, $class_id = null, $date = null, $status = null, $section_id = null)
    {
        $date = $date ?? Carbon::today()->toDateString();
        $query = Attendance::with(['student', 'class'])->where('session_id', $session_id);
        if ($class_id) {
            $query->where('class_id', $class_id);
        }
        if ($section_id) {
            $query->where('section_id', $section_id);
        }
        if ($date) {
            $query->whereDate('attendanced_date', $date);
        }
        if ($status) {
            if ($status == 'absent') {
                $query->where(function ($q) {
                    $q->where('status', 'halfdayabsent')->orWhere('status', 'fulldayabsent');
                });
            } else {
                $query->where('status', $status);
            }
        }
        return $query->orderBy('attendanced_date', 'desc')->paginate(10)->withQueryString();
    }

    public function findById($id)
    {
        return Attendance::with(['student', 'class'])->findOrFail($id);
    }

    public function update($id, $data)
    {
        $attendance = Attendance::findOrFail($id);
        $attendance->update($data);
    }

    public function deleteByAttendanceId($attendanceId)
    {
        $attendance = Attendance::findOrFail($attendanceId);
        $attendance->delete();
    }

    public function findByStudentId($studentId, array $filters = [])
    {
        $query = Attendance::with(['student', 'class'])
            ->where('student_id', $studentId);

        if (
            !empty($filters['recorded_date_from']) &&
            !empty($filters['recorded_date_to'])
        ) {
            $query->whereBetween('attendanced_date', [
                $filters['recorded_date_from'],
                $filters['recorded_date_to'],
            ]);
        }

        return $query
            ->orderBy('attendanced_date', 'desc')
            ->paginate(10)
            ->withQueryString();
    }

    public function getAttendanceStats($student_id, $class_id, $session_id, $fromDate = null, $toDate = null)
    {
        $query = Attendance::where('student_id', $student_id)
            ->where('class_id', $class_id)
            ->where('session_id', $session_id);

        if ($fromDate && $toDate) {
            $query->whereBetween('attendanced_date', [$fromDate, $toDate]);
        }

        $total = $query->count();
        $present = (clone $query)->where('status', 'present')->count();

        return [
            'total' => $total,
            'present' => $present,
            'percentage' => $total > 0 ? round(($present / $total) * 100, 2) : 0,
        ];
    }

    public function getFilteredAttendancesByTeacher($teacher_id, $session_id, $class_id = null, $date = null,$status = null)
    {
        $query = Attendance::query()
            ->join('assigned_teachers as at', function ($join) use ($teacher_id) {
                $join->on('attendances.class_id', '=', 'at.class_id')
                    ->where('at.teacher_id', $teacher_id)
                    ->where('at.is_main_on_class_subject', 1);
            })
            ->where('attendances.session_id', $session_id);

        if ($class_id) {
            $query->where('attendances.class_id', $class_id);
        }

        if ($date) {
            $query->whereDate('attendances.attendanced_date', $date);
        }
        if ($status) {
            if ($status == 'absent') {
                $query->where(function ($q) {
                    $q->where('status', 'halfdayabsent')->orWhere('status', 'fulldayabsent');
                });
            } else {
                $query->where('status', $status);
            }
        }

        return $query->select('attendances.*')->with(['student', 'class'])->orderBy('attendances.attendanced_date', 'desc')->paginate(10);
    }
}
