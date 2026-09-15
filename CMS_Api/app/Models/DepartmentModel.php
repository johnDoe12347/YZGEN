<?php

namespace App\Models;

use App\Models\BaseModel;
use Illuminate\Database\Eloquent\Factories\HasFactory;

class DepartmentModel extends BaseModel
{
    protected $table = 'departments';
    use HasFactory;
    protected $fillable = [
        'name_en',
        'name_my',
        'code',
        'extension_phone',
        'email',
        'is_public_contact'
    ];

    public function users()
    {
        return $this->hasMany(UserModel::class, 'department_id', 'id');
    }

    public function posts()
    {
        return $this->hasMany(PostModel::class, 'department_id', 'id');
    }

    public function inquiries()
    {
        return $this->hasMany(InquiryModel::class, 'department_id', 'id');
    }

    public function jobCareers()
    {
        return $this->hasMany(JobCareerModel::class, 'department_id', 'id');
    }
 
    public function branches()
    {
        return $this->hasMany(BranchModel::class, 'department_id', 'id');
    }

    public function documents()
    {
        return $this->hasMany(DocumentModel::class, 'department_id', 'id');
    }
}