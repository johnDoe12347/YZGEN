<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;

class Students extends Model
{
    use HasFactory;

    protected $casts = [
        'dob' => 'date',
    ];

    protected $fillable = [
        'student_name',
        'photo',
        'nrc',
        'level',
        'dob',
        'gender',
        'regions_state_id',
        'distinct_id',
        'township_id',
        'school_info_id',
        'last_attended_school_name',
        'last_attended_school_township',
        'last_attended_school_grade',
        'last_attended_school_year',
        'remark',
        'student_number',
        'session_id',
    ];

    public function regionState()
    {
        return $this->belongsTo(RegionState::class, 'regions_state_id');
    }
    public function parentInfo()
    {
        return $this->hasOne(StudentParentInfo::class, 'student_id', 'id');
    }


    public function distinct()
    {
        return $this->belongsTo(Distinct::class, 'distinct_id');
    }

    public function township()
    {
        return $this->belongsTo(Township::class, 'township_id');
    }

    public function schoolInfo()
    {
        return $this->belongsTo(SchoolInfo::class, 'school_info_id');
    }
    public function promotions()
    {
        return $this->hasMany(Promotion::class, 'student_id', 'id');
    }
    public function attachFiles()
    {
        return $this->hasMany(StudentDocument::class, 'student_id');
    }
    public function certificate()
    {
        return $this->hasOne(StudentCertificate::class, 'student_id', 'id');
    }
}
