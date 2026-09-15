<?php

namespace App\Repositories;

use Carbon\Carbon;
use App\Models\Attendance;
use App\Interfaces\AttendanceInterface;

class AttendanceRepository implements AttendanceInterface
{
    public function saveAttendance($request)
    {
        try {
            $input = $this->prepareInput($request);
            Attendance::insert($input);
        } catch (\Exception $e) {
            throw new \Exception('Failed to save attendance. ' . $e->getMessage());
        }
    }

    public function prepareInput($request)
    {
        $input = [];
        $now = Carbon::now()->toDateTimeString();
        for ($i = 0; $i < sizeof($request['student_ids']); $i++) {
            $student_id = $request['student_ids'][$i];
            $input[] = array(
                'status'        => (isset($request['status'][$student_id])) ? $request['status'][$student_id] : 'off',
                'class_id'      => $request['class_id'],
                'student_id'    => $student_id,
                'section_id'    => $request['section_id'],
                'course_id'     => $request['course_id'],
                'session_id'    => $request['session_id'],
                'created_at'    => $now,
                'updated_at'    => $now,
            );
        }
        return $input;
    }

    public function getSectionAttendance($class_id, $section_id, $session_id)
    {
        try {
            return Attendance::with('student')
                ->where('class_id', $class_id)
                ->where('section_id', $section_id)
                ->where('session_id', $session_id)
                ->whereDate('created_at', '=', Carbon::today())
                ->get();
        } catch (\Exception $e) {
            throw new \Exception('Failed to get attendances. ' . $e->getMessage());
        }
    }

    public function getCourseAttendance($class_id, $course_id, $session_id)
    {
        try {
            return Attendance::with('student')
                ->where('class_id', $class_id)
                ->where('course_id', $course_id)
                ->where('session_id', $session_id)
                ->whereDate('created_at', '=', Carbon::today())
                ->get();
        } catch (\Exception $e) {
            throw new \Exception('Failed to get attendances. ' . $e->getMessage());
        }
    }

    public function getStudentAttendance($session_id, $student_id)
    {
        try {
            return Attendance::with(['section', 'course'])
                ->where('student_id', $student_id)
                ->where('session_id', $session_id)
                ->get();
        } catch (\Exception $e) {
            throw new \Exception('Failed to get attendances. ' . $e->getMessage());
        }
    }

    // CRUD methods
    public function all()
    {
        return Attendance::all();
    }

    public function find($id)
    {
        return Attendance::findOrFail($id);
    }

    public function create(array $data)
    {
        return Attendance::create($data);
    }

    public function update($id, array $data)
    {
        $attendance = Attendance::findOrFail($id);
        $attendance->update($data);
        return $attendance;
    }

    public function delete($id)
    {
        $attendance = Attendance::findOrFail($id);
        return $attendance->delete();
    }

    public function attendanceCount($session_id, $attendance_date)
    {
        $attendanceDate = Carbon::parse($attendance_date)->format('Y-m-d');

        $data = Attendance::query()
            ->join('users', 'users.id', '=', 'attendances.student_id')
            ->selectRaw("
                SUM(CASE WHEN attendances.status = 'present' THEN 1 ELSE 0 END) AS present_count,
                SUM(CASE WHEN attendances.status IN ('fulldayabsent','halfdayabsent','other') THEN 1 ELSE 0 END) AS absent_count,

                SUM(CASE WHEN attendances.status = 'present' AND users.gender = 'male' THEN 1 ELSE 0 END) AS present_male,
                SUM(CASE WHEN attendances.status = 'present' AND users.gender = 'female' THEN 1 ELSE 0 END) AS present_female,

                SUM(CASE WHEN attendances.status IN ('fulldayabsent','halfdayabsent','other') AND users.gender = 'male' THEN 1 ELSE 0 END) AS absent_male,
                SUM(CASE WHEN attendances.status IN ('fulldayabsent','halfdayabsent','other') AND users.gender = 'female' THEN 1 ELSE 0 END) AS absent_female,
                COUNT(*) AS total_count
            ")
            ->where('attendances.session_id', $session_id)
            ->whereDate('attendances.attendanced_date', $attendanceDate)
            ->first();

        return [
            'present'        => $data->present_count ?? 0,
            'absent'         => $data->absent_count ?? 0,
            'total'          => $data->total_count ?? 0,
            'present_male'   => $data->present_male ?? 0,
            'present_female' => $data->present_female ?? 0,
            'absent_male'    => $data->absent_male ?? 0,
            'absent_female'  => $data->absent_female ?? 0,
        ];
    }

    public function attendanceCountByTeacherSession($teacher_id, $session_id, $attendance_date, $class_id = null)
    {
        $attendanceDate = Carbon::parse($attendance_date)->format('Y-m-d');

        $query = Attendance::selectRaw("
                SUM(CASE WHEN attendances.status = 'present' THEN 1 ELSE 0 END) AS present_count,
                SUM(CASE WHEN attendances.status IN ('fulldayabsent','halfdayabsent','other') THEN 1 ELSE 0 END) AS absent_count,

                SUM(CASE WHEN attendances.status = 'present' AND users.gender = 'male' THEN 1 ELSE 0 END) AS present_male,
                SUM(CASE WHEN attendances.status = 'present' AND users.gender = 'female' THEN 1 ELSE 0 END) AS present_female,

                SUM(CASE WHEN attendances.status IN ('fulldayabsent','halfdayabsent','other') AND users.gender = 'male' THEN 1 ELSE 0 END) AS absent_male,
                SUM(CASE WHEN attendances.status IN ('fulldayabsent','halfdayabsent','other') AND users.gender = 'female' THEN 1 ELSE 0 END) AS absent_female,

                COUNT(*) AS total_count
            ")
            ->join('assigned_teachers as at', function ($join) use ($teacher_id, $class_id) {
                $join->on('attendances.class_id', '=', 'at.class_id')
                    ->where('at.teacher_id', $teacher_id)
                    ->where('at.is_main_on_class_subject', 1);

                //Optional class filter
                if ($class_id) {
                    $join->where('attendances.class_id', $class_id);
                }
            })
            ->join('users', 'users.id', '=', 'attendances.student_id')
            ->where('attendances.session_id', $session_id)
            ->whereDate('attendances.attendanced_date', $attendanceDate);

        $data = $query->first();

        return [
            'present'        => $data->present_count ?? 0,
            'absent'         => $data->absent_count ?? 0,
            'total'          => $data->total_count ?? 0,
            'present_male'   => $data->present_male ?? 0,
            'present_female' => $data->present_female ?? 0,
            'absent_male'    => $data->absent_male ?? 0,
            'absent_female'  => $data->absent_female ?? 0,
        ];
    }

    public function filter($sessionId, $date = null, $classId = null, $sectionId = null)
    {
        return Attendance::where('session_id', $sessionId)
            ->when(
                $date,
                fn($q) =>
                $q->whereDate('attendance_date', $date)   // ✅ correct column
            )
            ->when(
                $classId,
                fn($q) =>
                $q->where('class_id', $classId)
            )
            ->when(
                $sectionId,
                fn($q) =>
                $q->where('section_id', $sectionId)
            )
            ->get();
    }
}
