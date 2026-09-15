<?php

namespace App\Models;

use App\Models\GradingSystem;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Factories\HasFactory;

class GradingRule extends Model
{
    use HasFactory;

    protected $fillable = [
        'id','class_id','course_id','session_id','min_mark','max_mark','grade','created_at','updated_at'
    ];
    
    public function schoolClass() {
        return $this->belongsTo(SchoolClass::class, 'class_id');
    }
    public function courses() {
        return $this->belongsTo(Course::class, 'course_id');
    }

}