<?php

namespace App\Models;

use App\Models\User;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Factories\HasFactory;

class StudentParentInfo extends Model
{
    use HasFactory;

    /**
     * The attributes that are mass assignable.
     *
     * @var array
     */
    protected $fillable = [
        'student_id',
        'father_name',
        // 'father_phone',
        // 'nrc_father',
        'mother_name',
        // 'mother_phone',
        // 'nrc_mother',
        'parent_address',
        // 'parent_address2',
        // 'mother_occupation',
        // 'father_occupation'
    ];

    /**
     * Get the sections for the blog post.
     */
    public function student()
    {
        return $this->belongsTo(Students::class, 'student_id', 'id');
    }
}
