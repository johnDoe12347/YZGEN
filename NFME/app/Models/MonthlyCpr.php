<?php
namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class MonthlyCpr extends Model
{
    protected $table = 'monthly_cprs';

    protected $fillable = [
        'student_id',
        'class_id',
        'assessment_month',
        'criteria_id',
        'grade',
        'average_grade',
        'notes',
    ];

    public function student()
    {
        return $this->belongsTo(User::class, 'student_id');
    }

    public function class()
    {
        return $this->belongsTo(SchoolClass::class, 'class_id');
    }

    public function criteria()
    {
        return $this->belongsTo(AssessmentCriteria::class, 'criteria_id');
    }
}
