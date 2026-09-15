<?php

namespace App\Repositories;

use App\Interfaces\TeacherFeesPaymentInterface;
use App\Models\TeacherFeePayment;
use App\Models\RoomAssetItem;
use App\Models\User;
use Carbon\Carbon;

class TeacherFeesPaymentRepository implements TeacherFeesPaymentInterface
{
    public function store(array $data)
    {
        if (isset($data['payment_date'])) {
            $data['payment_date'] = Carbon::createFromFormat('d/m/Y', $data['payment_date'])->format('Y-m-d');
        }
        return TeacherFeePayment::create($data);
    }
    public function getAll()
    {
        return TeacherFeePayment::with('teacher')->latest()->paginate(10);
    }
    public function getByTeacherId($teacherId, $month)
    {
        $query = TeacherFeePayment::where('teacher_id', $teacherId);

        if ($month) {
            $query->whereMonth('payment_date', (int) $month);
        }

        return $query->latest()->paginate(10);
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
        $unpaidTeacherSalaryCount = User::where('role', 'teacher');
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
            $month = date('m');
        }
        if ($month !== null) {
            $query->whereMonth('payment_date', $month);
        }
        return $query->sum('amount');
    }

    public function getTotalAssetCosts($month = null)
    {
        $assetcost = RoomAssetItem::join('room_asset_header as h', 'h.id', '=', 'room_asset_items.room_asset_header_id')->selectRaw('SUM(room_asset_items.asset_cost) as total');
        if ($month) {
            $assetcost->whereMonth('room_asset_items.purchased_date', $month);
        }
        return $assetcost->value('total') ?? 0;
    }

    public function getTotalTeacherPayments($month = null)
    {
        $teachercost = TeacherFeePayment::query()->selectRaw('SUM(amount) as total');
        if ($month) {
            $teachercost->whereMonth('payment_date', $month);
        }
        return $teachercost->value('total') ?? 0;
    }

    public function getTotalCost($month = null)
    {
        $teacherPayments = $this->getTotalTeacherPayments($month);
        $assetCosts = $this->getTotalAssetCosts($month);
        $totalcosts = $teacherPayments + $assetCosts;
        return $totalcosts;
    }
}
