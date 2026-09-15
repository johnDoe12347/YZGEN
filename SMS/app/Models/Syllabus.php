<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;

class Syllabus extends Model
{
    use HasFactory;
    protected $fillable = [
        'syllabus_name',
        'syllabus_file_path',
        'class_id',
        'course_id',
        'session_id'
    ];
    public function schoolClass()
    {
        return $this->belongsTo(SchoolClass::class, 'class_id');
    }
    public function course()
    {
        return $this->belongsTo(Course::class, 'course_id');
    }
}
