<?php

namespace App\Repositories;

use App\Interfaces\SchoolFeesPaymentInterface;
use App\Models\SchoolFeesPayment;
use App\Models\User;

class SchoolFeesPaymentRepository implements SchoolFeesPaymentInterface
{
    public function all()
    {
        return SchoolFeesPayment::with('student')->orderByDesc('payment_date');
    }

    public function find($id)
    {
        return SchoolFeesPayment::with('student')->findOrFail($id);
    }

    public function create(array $data)
    {
        return SchoolFeesPayment::create($data);
    }

    public function update($id, array $data)
    {
        $payment = SchoolFeesPayment::findOrFail($id);
        $payment->update($data);
        return $payment;
    }

    public function delete($id)
    {
        $payment = SchoolFeesPayment::findOrFail($id);
        return $payment->delete();
    }

    public function getByStudent($studentId)
    {
        return SchoolFeesPayment::where('student_id', $studentId)->orderByDesc('payment_date')->get();
    }

    public function paidSchoolFeesStudentsCount($month = null)
    {
        $query = SchoolFeesPayment::query();
        if ($month == null) {
            # getcurrent month
            $month = date('m');
        }

        if (!empty($month)) {
            $query->whereMonth('payment_date', $month);
        }
        $paidSchoolFeesStudentCount = $query->distinct('student_id')->count('student_id');
        return $paidSchoolFeesStudentCount;
    }

    public function unpaidSchoolFeesStudentsCount($month = null)
    {
        if ($month == null) {
            # getcurrent month
            $month = date('m');
        }
        $unpaidSchoolFeesStudents = User::where('role', 'student')->where('is_inactive', 0);
        if (!empty($month)) {
            $unpaidSchoolFeesStudents->whereDoesntHave('schoolFeesPayments', function ($q) use ($month) {
                $q->whereMonth('payment_date', $month);
            });
        } else {
            $unpaidSchoolFeesStudents->whereDoesntHave('schoolFeesPayments');
        }
        return $unpaidSchoolFeesStudents->count();
    }

    public function getTotalPaidAmount($month = null)
    {
        $query = SchoolFeesPayment::query();
        if ($month == null) {
            # getcurrent month
            $month = date('m');
        }

        if ($month !== null) {
            $query->whereMonth('payment_date', $month);
        }

        return $query->sum('amount');
    }

    public function getAllPayments($current_school_session_id, $class_id, $month, $all)
    {
        $query = SchoolFeesPayment::with('student')
            ->where('school_session_id', $current_school_session_id);

        if (!empty($class_id)) {
            $query->where('class_id', $class_id);
        }

        // If $all is not set, then filter by month
        if (empty($all) && !empty($month)) {
            $query->whereMonth('payment_date', $month);
        }

        return $query->orderByDesc('payment_date')->get();
    }

    public function getTotalImcome($month)
    {
        $query = SchoolFeesPayment::with('student');
        if (!empty($month)) {
            $query->whereMonth('payment_date', $month);
        }
        return $query->sum('amount');
    }
}
