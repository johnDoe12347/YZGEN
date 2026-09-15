<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use App\Http\Resources\BaseResource;

class FormSubmissionStatusLogResource extends BaseResource
{
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'form_submission_id' => $this->form_submission_id,
            'reference_no' => $this->formSubmission->reference_no ?? null,
            'full_name' => $this->formSubmission->full_name ?? null,
            'from_status' => $this->from_status,
            'to_status' => $this->to_status,
            'internal_note' => $this->internal_note,
            'changed_by' => $this->changed_by,
            'changed_by_name' => $this->changedByUser->name ?? null,
            'changed_at' => $this->changed_at
        ]+ $this->commonFields();
    }
}