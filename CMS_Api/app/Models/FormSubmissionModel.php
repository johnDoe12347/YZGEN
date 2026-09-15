<?php

namespace App\Models;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use App\Models\BaseModel;
use Illuminate\Database\Eloquent\SoftDeletes;

class FormSubmissionModel extends BaseModel
{
    use HasFactory, SoftDeletes;

    protected $table = 'form_submissions';

    protected $fillable = [
        'form_schema_id',
        'user_id',
        'reference_no',
        'full_name',
        'phone',
        'email',
        'nrc_number',
        'date_of_birth',
        'gender',
        'dynamic_data',
        'status',
        'ip_address',
        'submitted_at',
        'reviewed_by'
    ];

    protected $casts = [
        'dynamic_data' => 'array',
        'submitted_at' => 'datetime',
        'date_of_birth' => 'date',
    ];

    public function formSchema()
    {
        return $this->belongsTo(FormSchemaModel::class, 'form_schema_id');
    }

    public function user()
    {
        return $this->belongsTo(UserModel::class, 'user_id');
    }

    public function reviewer()
    {
        return $this->belongsTo(UserModel::class, 'reviewed_by');
    }

    public function formSubmissionAttachment()
    {
        return $this->hasMany(FormSubmissionAttachmentModel::class,'form_submission_id' ,'id');
    }
}