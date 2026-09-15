<?php

namespace App\Models;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use App\Models\BaseModel;

class JobApplicantModel extends BaseModel
{
    use HasFactory;
    protected $table = 'job_applicants';
    protected $fillable = [
        'applicant_name',
        'applicant_email',
        'contact_phone',
        'subject',
        'cover_letter',
        'job_career_id',
        'status',
        'internal_notes',
        'attached_file_cv_url',
        'attached_file_project_url',
        'attached_file_other_url'
    ];

    public function jobCareer()
    {
        return $this->belongsTo(JobCareerModel::class, 'job_career_id');
    }
}
