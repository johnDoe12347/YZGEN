<?php

namespace App\Repositories;

use App\Interfaces\TeacherFeesPaymentInterface;
use App\Models\TeacherFeePayment;

class TeacherFeesPaymentRepository implements TeacherFeesPaymentInterface
{
    public function store(array $data)
    {
        return TeacherFeePayment::create($data);
    }
    public function getAll()
    {
        return \App\Models\TeacherFeePayment::with('teacher')->latest()->paginate(10);
    }
    public function getAllPaidTeacher($month = null)
    {
        $query = TeacherFeePayment::query();


        if ($month !== null) {
            $query->whereMonth('payment_date', (int) $month); ///03
        }

        return $query->with('teacher')->paginate(10); // eager load teacher if needed
    }

    public function findById($id)
    {
        return \App\Models\TeacherFeePayment::findOrFail($id);
    }

    public function update(array $data, $id)
    {
        $payment = $this->findById($id);
        $payment->update($data);
        return $payment;
    }

    public function delete($id)
    {
        return \App\Models\TeacherFeePayment::findOrFail($id)->delete();
    }

    public function paidTeacherSalaryCount($month = null)
    {
        $query = TeacherFeePayment::query();
        if ($month == null) {
            # getcurrent month
            $month = date('m');
        }
        if (!empty($month)) {
            $query->whereMonth('payment_date', $month);
        }
        $paidTeacherSalaryCount = $query->distinct('teacher_id')->count('teacher_id');
        return $paidTeacherSalaryCount;
    }

    public function unpaidTeacherSalaryCount($month = null)
    {
        if ($month == null) {
            # getcurrent month
            $month = date('m');
        }
        $unpaidTeacherSalaryCount = \App\Models\User::where('role', 'teacher');
        if (!empty($month)) {
            $unpaidTeacherSalaryCount->whereDoesntHave('teacherFeesPayments', function ($q) use ($month) {
                $q->whereMonth('payment_date', $month);
            });
        } else {
            $unpaidTeacherSalaryCount->whereDoesntHave('teacherFeesPayments');
        }
        return $unpaidTeacherSalaryCount->count();
    }

    public function getTotalPaidSalaryAmount($month = null)
    {
        $query = TeacherFeePayment::query();
        if ($month == null) {
            # getcurrent month
            $month = date('m');
        }

        if ($month !== null) {
            $query->whereMonth('payment_date', $month);
        }

        return $query->sum('amount');
    }
}
