<?php

namespace App\Models;

use App\Models\Course;
use App\Models\Section;
use App\Models\Syllabus;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Factories\HasFactory;

class SchoolClass extends Model
{
    use HasFactory;
    protected $table = 'school_classes';
    protected $fillable = ['class_name', 'session_id', 'class_fees', 'class_fees_type', 'class_fees_due_day','ferry_take_fees','hostel_stay_fees','display_order'];

    /**
     * Get the sections for the class.
     */
    public function sections()
    {
        return $this->hasMany(Section::class, 'class_id', 'id');
    }

    /**
     * Get the courses for the class.
     */
    public function courses()
    {
        return $this->hasMany(Course::class, 'class_id', 'id');
    }

    /**
     * Get the syllabi for the class.
     */
    public function syllabi()
    {
        return $this->hasMany(Syllabus::class, 'class_id', 'id');
    }
    public function dailyCprs()
    {
        return $this->hasMany(DailyCpr::class, 'class_id', 'id');
    }

    // allows whereHas('assignedTeachers') to filter classes by teacher 
    public function assignedTeachers()
    {
        return $this->hasMany(AssignedTeacher::class, 'class_id', 'id'); // class_id in AssignedTeacher refers to id in SchoolClass
    }
}
