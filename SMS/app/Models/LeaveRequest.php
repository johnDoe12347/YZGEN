<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;
use App\Models\User;
use App\Models\SchoolClass;
use App\Models\Section;
use Carbon\Carbon;

class LeaveRequest extends Model
{
    protected $table = 'leave_requests';

    protected $fillable = [
        'student_id',
        'teacher_id',
        'class_id',
        'section_id',
        'session_id',
        'leave_type',
        'leave_day_behavior',
        'from_date',
        'to_date',
        'reason',
        'status',
        'teacher_remark',
        'seen',
    ];

    protected $casts = [
        'from_date' => 'date',
        'to_date' => 'date',
        'seen' => 'boolean',
    ];

    /* =========================
        RELATIONSHIPS
    ========================= */

    public function student()
    {
        return $this->belongsTo(User::class, 'student_id');
    }

    public function teacher()
    {
        return $this->belongsTo(User::class, 'teacher_id');
    }

    public function class()
    {
        return $this->belongsTo(SchoolClass::class, 'class_id');
    }

    public function section()
    {
        return $this->belongsTo(Section::class, 'section_id');
    }

    /* =========================
        TOTAL LEAVE DAYS (FIX)
    ========================= */
    public function getTotalLeaveDaysAttribute()
    {
        if (!$this->from_date || !$this->to_date) {
            return 0;
        }

        return Carbon::parse($this->from_date)
            ->diffInDays(Carbon::parse($this->to_date));
    }
}