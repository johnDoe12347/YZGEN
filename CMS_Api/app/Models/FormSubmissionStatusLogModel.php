<?php

namespace App\Models;
use App\Models\BaseModel;

class FormSubmissionStatusLogModel extends BaseModel
{
    protected $table = 'form_submission_status_logs';

    protected $fillable = [
        'form_submission_id',
        'from_status',
        'to_status',
        'internal_note',
        'changed_by',
        'changed_at'
    ];

    public function formSubmission()
    {
        return $this->belongsTo(FormSubmissionModel::class, 'form_submission_id');
    }

    public function changedByUser()
    {
        return $this->belongsTo(UserModel::class, 'changed_by');
    }

}