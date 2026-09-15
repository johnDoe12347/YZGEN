<?php

namespace App\Repositories;

use App\Models\LeaveRequest;
use App\Interfaces\LeaveRequestInterface;

class LeaveRequestRepository implements LeaveRequestInterface
{
    public function paginate($perPage = 10, $user = null, $request = null)
    {
        $query = LeaveRequest::with([
            'student',
            'teacher',
            'class',
            'section'
        ])->latest();


        if ($user) {

            // STUDENT
            if ($user->role == 'Student') {

                $query->where('student_id', $user->id);

            }

            // TEACHER
            elseif ($user->role == 'Teacher') {

                $query->where('teacher_id', $user->id);

            }

            // ADMIN / SYSADMIN
            elseif (
                $user->role == 'Admin' ||
                $user->role == 'SysAdmin'
            ) {

                // FULL ACCESS

            }

            // OTHER ROLE
            else {

                $query->whereRaw('1 = 0');

            }
        }

        if ($request && $request->filled('class_id')) {

            $query->where('class_id', $request->class_id);

        }

        if ($request && $request->filled('student_name')) {

            $studentName = $request->student_name;

            $query->whereHas('student', function ($q) use ($studentName) {

                $q->where('first_name', 'LIKE', '%' . $studentName . '%')
                  ->orWhere('last_name', 'LIKE', '%' . $studentName . '%');

            });

        }

        if ($request && $request->filled('from_date')) {

            $query->whereDate('from_date', '>=', $request->from_date);

        }

        if ($request && $request->filled('to_date')) {

            $query->whereDate('to_date', '<=', $request->to_date);

        }

        return $query->paginate($perPage);
    }

    public function create(array $data)
    {
        return LeaveRequest::create($data);
    }

    public function findById($id)
    {
        return LeaveRequest::with([
            'student',
            'teacher',
            'class',
            'section'
        ])->findOrFail($id);
    }


  public function update($id, array $data)
    {
        $model = LeaveRequest::findOrFail($id);

        $model->leave_type = $data['leave_type'] ?? $model->leave_type;
        $model->leave_day_behavior = $data['leave_day_behavior'] ?? $model->leave_day_behavior;
        $model->from_date = $data['from_date'] ?? $model->from_date;
        $model->to_date = $data['to_date'] ?? $model->to_date;
        $model->reason = $data['reason'] ?? $model->reason;

        $model->save();

        return $model;
    }

    public function delete($id)
    {
        return LeaveRequest::findOrFail($id)->delete();
    }
}