<?php

namespace App\Http\Resources;

use App\Http\Resources\BaseResource;

class JobApplicantResource extends BaseResource
{
    public function toArray($request)
    {
        return [
            'id' => $this->id,
            'applicant_name' => $this->applicant_name,
            'applicant_email' => $this->applicant_email,
            'contact_phone' => $this->contact_phone,
            'subject' => $this->subject,
            'cover_letter' => $this->cover_letter,
            'job_career_id' => $this->job_career_id,
            'status' => $this->status,
            'internal_notes' => $this->internal_notes,
            'attached_file_cv_url' => $this->fileUrl($this->attached_file_cv_url),
            'attached_file_project_url' => $this->fileUrl($this->attached_file_project_url),
            'attached_file_other_url'   => $this->fileUrl($this->attached_file_other_url),
        ] + $this->commonFields();
    }

    private function fileUrl($path)
    {
        return $path ? env('API_HOST_URL') . '/' . $path : null;
    }
}