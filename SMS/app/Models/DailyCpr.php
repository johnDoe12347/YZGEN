<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;

class DailyCpr extends Model
{
    use HasFactory;

    protected $table = 'daily_cprs';

    protected $fillable = [
        'student_id',
        'class_id',
        'assessment_criteria_id',
        'status',
        'grade',
        'notes',
        'recorded_at',
        'coursed_teacher_id',
        'reviewed_teacher_id',
    ];

    // Relationships
    public function assessmentCriteria()
    {
        return $this->belongsTo(AssessmentCriteria::class);
    }

    public function student()
    {
        return $this->belongsTo(User::class);
    }

    public function teacher()
    {
        return $this->belongsTo(User::class, 'coursed_teacher_id');
    }

    public function class()
    {
        return $this->belongsTo(SchoolClass::class, 'class_id');
    }
}
