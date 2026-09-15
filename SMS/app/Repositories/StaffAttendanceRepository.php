<?php

namespace App\Repositories;

use App\Models\StaffAttendance;

class StaffAttendanceRepository 
{
    public function store($data)
    {
        StaffAttendance::create([
            'staff_id' => $data['staff_id'],
            'position' => $data['position'],
            'status' => $data['status'],
            'remarks' => $data['remarks'],
            'attendanced_date' => $data['attendanced_date'],
            'session_id' => $data['session_id']
        ]);
    }

    public function delete($staff_id, $position, $date, $session_id)
    {
        StaffAttendance::where('staff_id', $staff_id)
            ->where('position', $position)
            ->whereDate('attendanced_date', $date)
            ->where('session_id', $session_id)
            ->delete();
    }

    public function getFilteredAttendances($session_id, $position = null, $date = null)
    {
        $query = StaffAttendance::with('teacher')->where('session_id', $session_id);

        if ($position) {
            $query->where('position', $position);
        }

        if ($date) {
            $query->whereDate('attendanced_date', $date);
        }

        return $query->orderBy('attendanced_date', 'desc')->paginate(10);
    }

    public function findById($id)
    {
        return StaffAttendance::with('teacher')->findOrFail($id);
    }

    public function update($id, $data)
    {
        StaffAttendance::findOrFail($id)->update($data);
    }

    public function deleteByAttendanceId($id)
    {
        StaffAttendance::findOrFail($id)->delete();
    }

    // public function findByStaffId($staffId)
    // {
    //     return StaffAttendance::with(['teacher'])
    //         ->where('staff_id', $staffId)
    //         ->orderBy('attendanced_date', 'desc')
    //         ->paginate(10);
    // }
    public function findByStaffId($staffId, array $filters = [])
    {
        $query = StaffAttendance::with(['teacher'])
            ->where('staff_id', $staffId);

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
            ->withQueryString(); // Preserve query parameters in pagination links
    }

    public function todayAttendance($staffId)
    {
        return StaffAttendance::where('staff_id', $staffId)
            ->whereDate('attendanced_date', today())
            ->first();
    }

    public function createAttendance(array $data)
    {
        return StaffAttendance::create($data);
    }

    public function updateAttendance($attendance, array $data)
    {
        return $attendance->update($data);
    }
}
