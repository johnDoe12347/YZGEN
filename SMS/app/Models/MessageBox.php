<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;
use App\Models\User;
use App\Models\SchoolClass;
use App\Models\SchoolSession;

class MessageBox extends Model
{
    protected $table = 'message_box';

    public $timestamps = true;

    // disable updated_at auto update
    const UPDATED_AT = null;

    protected $fillable = [
        'sender_id',
        'sender_type',
        'receiver_id',
        'receiver_type',
        'session_id',
        'class_id',
        'subject',
        'message',
        'comments',
        'status',
        'school_fees_payment_img_url',
        'requested_date',
        'requested_status',
        'is_delete',
    ];

    protected $casts = [
        'requested_date' => 'datetime',
    ];

    public function sender()
    {
        return $this->belongsTo(User::class, 'sender_id');
    }

    public function receiver()
    {
        return $this->belongsTo(User::class, 'receiver_id');
    }

    public function schoolClass()
    {
        return $this->belongsTo(SchoolClass::class, 'class_id');
    }

    public function session()
    {
        return $this->belongsTo(SchoolSession::class, 'session_id');
    }

    public function teacher()
    {
        return $this->belongsTo(User::class, 'receiver_id');
    }

    public function isLeaveRequest()
    {
        return $this->receiver_type == 'LeaveRequest';
    }

    public function isGeneral()
    {
        return $this->receiver_type == 'General';
    }

    public function isSpecificTeacher()
    {
        return $this->receiver_type == 'SpecificTeacher';
    }

    public function isSchoolFeesPayment()
    {
        return $this->receiver_type == 'SchoolFeesPayment';
    }
}