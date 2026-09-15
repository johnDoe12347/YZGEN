<?php

namespace App\Models;
use App\Models\BaseModel;
use Illuminate\Database\Eloquent\Factories\HasFactory;

class FormSubmissionAttachmentModel extends BaseModel
{
    use HasFactory;

    protected $table = 'form_submission_attachments';

    protected $fillable = [
        'form_submission_id',
        'field_key',
        'file_path',
        'original_name',
        'mime_type',
        'file_size',
        'is_verified'
    ];

    protected $casts = [
        'is_verified' => 'boolean',
        'file_size' => 'integer',
    ];

    public function formSubmission()
    {
        return $this->belongsTo(FormSubmissionModel::class,'form_submission_id');
    }

     public function formSchema() {
        return $this->belongsTo(FormSchemaModel::class);
    }
}