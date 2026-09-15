<?php

namespace App\Models;

use App\Models\Mark;
use App\Models\StudentParentInfo;
use App\Models\StudentAcademicInfo;
use Spatie\Permission\Traits\HasRoles;
use Illuminate\Notifications\Notifiable;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Foundation\Auth\User as Authenticatable;
use App\Models\TeacherFeePayment;

class User extends Authenticatable
{
    use HasRoles, HasFactory, Notifiable;

    /**
     * The attributes that are mass assignable.
     *
     * @var array
     */
    protected $fillable = [
        'first_name',
        'last_name',
        'email',  
        'username',
        'password',
        'gender',
        'phone',
        'address',
        'address2',
        'zip',
        'city_id',
        'township_id',
        'photo',
        'birthday',
        'religion',
        'blood_type',
        'role',
        'teacher_fees',
        'teacher_level',
        'trc',
        'remarks',
        'student_height',
        'is_stay_hostel',
        'is_take_ferry',
        'distinct_geo',
        'division',
        'school_registered_year',
        'nrc',
        'education',
        'nationality',
        'joined_date',
        'is_active',
        'reason',
        'inactive_date'
    ];

    /**
     * The attributes that should be hidden for arrays.
     *
     * @var array
     */
    protected $hidden = [
        'password',
        'remember_token',
    ];

    /**
     * The attributes that should be cast to native types.
     *
     * @var array
     */
    protected $casts = [
        'email_verified_at' => 'datetime',
        'birthday' => 'date:Y-m-d',
    ];

    /**
     * Get the parent_info.
     */
    public function parent_info()
    {
        return $this->hasOne(StudentParentInfo::class, 'student_id', 'id');
    }

    /**
     * Get the academic_info.
     */
    public function academic_info()
    {
        return $this->hasOne(StudentAcademicInfo::class, 'student_id', 'id');
    }
    public function promotion()
    {
        return $this->hasOne(Promotion::class, 'student_id', 'id');
    }
    public function assignedTeachers()
    {
        return $this->has(AssignedTeacher::class, 'teacher_id', 'id');
    }
    // public function dailyCprs()
    // {
    //     return $this->hasMany(DailyCpr::class, 'coursed_teacher_id', 'id');
    // }

    /**
     * Get the marks.
     */
    public function marks()
    {
        return $this->hasMany(Mark::class, 'student_id', 'id');
    }
    public function city()
    {
        return $this->belongsTo(City::class);
    }

    public function township()
    {
        return $this->belongsTo(Township::class);
    }

    public function distinct()
    {
        return $this->belongsTo(Distinct::class, 'distinct_geo', 'id');
    }

    public function region()
    {
        return $this->belongsTo(RegionState::class, 'division', 'id');
    }

    /**
     * Override the default authentication identifier to use username instead of email.
     */
    public function getAuthIdentifierName()
    {
        return 'username';
    }
    public function schoolFeesPayments()
    {
        return $this->hasMany(SchoolFeesPayment::class, 'student_id');
    }

    public function teacherFeesPayments()
    {
        return $this->hasMany(TeacherFeePayment::class, 'teacher_id');
    }
    // Student model
    public function monthlyCprs()
    {
        return $this->hasMany(MonthlyCpr::class, 'student_id', 'id');
    }
}
