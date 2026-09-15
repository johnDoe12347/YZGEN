<?php

namespace App\Repositories;
use App\Models\FormSubmissionStatusLogModel;
use App\Interfaces\IFormSubmissionStatusLogRepository;

class FormSubmissionStatusLogRepository implements IFormSubmissionStatusLogRepository
{
    public function create(array $data)
    {
        return FormSubmissionStatusLogModel::create($data)->fresh();
    }

    public function index()
    {
        return FormSubmissionStatusLogModel::where('is_delete',0)->with('formSubmission')->get();
    }
}