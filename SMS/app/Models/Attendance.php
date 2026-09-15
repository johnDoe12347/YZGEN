<?php

namespace App\Models;

use App\Models\User;
use App\Models\Course;
use App\Models\Section;
use App\Models\SchoolClass;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Factories\HasFactory;

class Attendance extends Model
{
    use HasFactory;
    protected $table = 'attendances';

    /**
     * The attributes that are mass assignable.
     *
     * @var array
     */
    protected $fillable = [
        'student_id',
        'class_id',
        'session_id',
        'status',
        'remarks',
        'attendanced_date',
        'section_id',
    ];

    /**
     * Get the student for attendances.
     */
    public function student()
    {
        return $this->belongsTo(User::class, 'student_id');
    }
    public function class()
    {
        return $this->belongsTo(SchoolClass::class, 'class_id');
    }

    public function getFilteredAttendancesByTeacher($teacher_id, $session_id, $class_id = null, $date = null)
    {
        $query = Attendance::query()
            ->join('assigned_teachers as at', function($join) use ($teacher_id) {
                $join->on('attendances.class_id', '=', 'at.class_id')
                    ->where('at.teacher_id', $teacher_id)
                    ->where('at.is_main_on_class_subject', 1);
            })
            ->where('attendances.session_id', $session_id);

        if ($class_id) {
            $query->where('attendances.class_id', $class_id);
        }

        if ($date) {
            $query->whereDate('attendances.attendanced_date', $date);
        }

        return $query->select('attendances.*')->get();
    }
}
