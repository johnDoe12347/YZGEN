<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use App\Http\Resources\BaseResource;


class FormSubmissionAttachmentResource extends BaseResource
{
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'form_submission_id' => $this->form_submission_id,
            'reference_no' =>$this->formSubmission->reference_no ?? null,
            'full_name' => $this->formSubmission->full_name ?? null,
            'form_title' => $this->formSubmission->formSchema->form_title ?? null,
            'field_key' => $this->field_key,
            'file_path'=>$this->fileUrl($this->file_path) ?? null,
            'original_name' => $this->original_name,
            'mime_type' => $this->mime_type,
            'file_size' => $this->file_size,
            'is_verified' => $this->is_verified,
        ]+ $this->commonFields();
    }

    private function fileUrl($path)
    {
        return $path ? env('API_HOST_URL') . '/' . $path : null;
    }
   
}