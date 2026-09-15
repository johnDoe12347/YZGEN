<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class QuarlyCpr extends Model
{
    protected $fillable = [
        'class_id',
        'student_id',
        'chapter_end_type_id',
        'course_id',
        'grade',
        'overall_grade_average',
        'notes',
        'teacher_id',
        'class_teacher_signature',
        'session_id',
        'guardian_name',
        'total_attendance_percentage',
        'headmaster_signature',
        'marks'
    ];

    public function student()
    {
        return $this->belongsTo(User::class, 'student_id');
    }

    public function class()
    {
        return $this->belongsTo(SchoolClass::class, 'class_id');
    }

    public function course()
    {
        return $this->belongsTo(Course::class, 'course_id');
    }

    public function chapterEndType()
    {
        return $this->belongsTo(ChapterEndType::class, 'chapter_end_type_id');
    }
}
