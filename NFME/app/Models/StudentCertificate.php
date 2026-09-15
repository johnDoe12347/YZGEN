<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;

class StudentCertificate extends Model
{
    use HasFactory;
    protected $fillable = [
        'student_id',
        'promotion_id',
        'completed_level',
        'certificate_no',
        'session_id',
        'issued_at',
        'issued_by',
        'file_path',
        'school_organization_name',
        'school_info_id',
        'regions_state_id',
        'distinct_id',
        'township_id',
        'generated_status',
    ];

}