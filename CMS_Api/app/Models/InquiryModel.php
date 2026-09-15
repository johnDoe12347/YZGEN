<?php

namespace App\Models;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use App\Models\BaseModel;
use Illuminate\Database\Eloquent\SoftDeletes;

class InquiryModel extends BaseModel
{
     use HasFactory, SoftDeletes;

    protected $table = 'inquiries';

    protected $fillable = [
        'contact_name',
        'contact_email',
        'phone',
        'subject',
        'message',
        'department_id',
        'status',
        'internal_notes',
        'ip_address'
    ];

    /**
     * Relationship with Department
     */
    public function department()
    {
        return $this->belongsTo(DepartmentModel::class);
    }
}