<?php

namespace App\Models;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use App\Models\BaseModel;

class BenefitModel extends BaseModel
{
    use HasFactory;
    protected $table="benefits";
    protected $fillable = [
        'title',
        'description',
        'icon_path_url',
    ];

    protected $casts = [
        'title' => 'array',
        'description' => 'array',
    ];

    public function jobCareers()
    {
        return $this->belongsToMany(JobCareerModel::class, 'benefit_job_careers', 'benefit_id', 'job_career_id');
    }
}