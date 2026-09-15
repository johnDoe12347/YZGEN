<?php

namespace App\Models;

use App\Models\User;
use App\Models\Course;
use App\Models\Section;
use App\Models\SchoolClass;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Factories\HasFactory;

class StaffAttendance extends Model
{
    use HasFactory;
    protected $table = 'attendances_staff';

    /**
     * The attributes that are mass assignable.
     *
     * @var array
     */
    protected $fillable = [
        'staff_id',
        'position',
        'session_id',
        'status',
        'remarks',
        'attendanced_date',
        'check_in_latitude',
        'check_in_longitude',
        'check_out_latitude',
        'check_out_longitude',
        'check_in_time',
        'check_out_time',
        'out_status'
        
    ];

    /**
     * Get the student for attendances.
     */
    public function teacher()
    {
        return $this->belongsTo(User::class, 'staff_id');
    }

}
