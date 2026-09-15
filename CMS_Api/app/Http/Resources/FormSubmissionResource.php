<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use App\Http\Resources\BaseResource;

class FormSubmissionResource extends BaseResource
{
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'form_schema_id' => $this->form_schema_id,
            'user_id' => $this->user_id,
            'reference_no' => $this->reference_no,
            'full_name' => $this->full_name,
            'phone' => $this->phone,
            'email' => $this->email,
            'nrc_number' => $this->nrc_number,
            'date_of_birth' => $this->date_of_birth,
            'gender' => $this->gender,
            'dynamic_data' => $this->dynamic_data,
            'status' => $this->status,
            'ip_address' => $this->ip_address,
            'submitted_at' => $this->submitted_at,
            'reviewed_by' => $this->reviewed_by
        ]+ $this->commonFields();
    }
}