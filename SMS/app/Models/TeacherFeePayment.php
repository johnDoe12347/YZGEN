<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class TeacherFeePayment extends Model
{
    protected $table = 'teacher_lecture_fees_payments';
    protected $fillable = [
        'teacher_id','class_id', 'amount','payment_for', 'payment_date', 'payment_method', 'remarks', 'fees_status','received_img_url',
    ];

    public function teacher()
    {
        return $this->belongsTo(User::class, 'teacher_id');
    }
}
