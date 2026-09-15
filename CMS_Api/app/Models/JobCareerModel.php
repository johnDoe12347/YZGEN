<?php

namespace App\Models;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use App\Models\BaseModel;

class JobCareerModel extends BaseModel
{
    use HasFactory;
    protected $table = 'job_careers';
    protected $fillable = [
        'category_id',
        'menu_id',
        'menu_item_id',
        'job_title_en',
        'job_title_my',
        'job_description_en',
        'job_description_my',
        'job_requirement_en',
        'job_requirement_my',
        'job_type',
        'department_id',
        'branch_id',
        'status',
        'salary_status_en',
        'salary_status_my',
        'valid_from',
        'valid_to',
        'job_position',
        'required_skills_en',
        'required_skills_my'
    ];

    public function category()
    {
        return $this->belongsTo(CategoryModel::class, 'category_id');
    }

    public function menu()
    {
        return $this->belongsTo(MenuModel::class, 'menu_id');
    }

    public function menuItem()
    {
        return $this->belongsTo(MenuItemModel::class, 'menu_item_id');  
    }

    public function department()
    {
        return $this->belongsTo(DepartmentModel::class, 'department_id');
    }

    public function branch()
    {
        return $this->belongsTo(BranchModel::class, 'branch_id');
    }

    public function jobApplicants()
    {
        return $this->hasMany(JobApplicantModel::class, 'job_career_id', 'id');
    }

    public function benefits()
    {
        return $this->belongsToMany(BenefitModel::class, 'benefit_job_careers', 'job_career_id', 'benefit_id');
    }
}