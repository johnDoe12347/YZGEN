<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class SchoolFeesPayment extends Model
{
    protected $table = 'school_fees_payments';
    protected $fillable = [
    'class_id',
    'section_id',
    'student_id',
    'amount',
    'payment_date',
    'payment_method',
    'reference_no',
    'remarks',
    'fees_status',
    'event_image_url',
    'session_id',
    'ferry_take_fees',
    'hostel_stay_fees',
];


    public function student()
    {
        return $this->belongsTo(User::class, 'student_id');
    }
    public function session()
    {
        return $this->belongsTo(SchoolSession::class, 'session_id');
    }
    public function class()
    {
        return $this->belongsTo(SchoolClass::class, 'class_id');
    }

    public function section()
    {
        return $this->belongsTo(Section::class, 'section_id');
    }

    public function promotion()
    {
        return $this->hasOne(Promotion::class, 'student_id', 'student_id');
    }

}
