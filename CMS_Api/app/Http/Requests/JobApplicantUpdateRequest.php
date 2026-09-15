<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;

class JobApplicantUpdateRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    public function rules(): array
    {
        $maxSizeMb = env('MAX_FILE_SIZE', 5);
        $maxSizeKb = $maxSizeMb * 1024;
        return [
            'applicant_name'      => 'sometimes|required|string|max:255',
            'applicant_email'     => 'sometimes|required|email|max:255',
            'contact_phone'     => 'sometimes|required|string|max:20',
            'subject'             => 'sometimes|required|string|max:255',
            'cover_letter'        => 'sometimes|required|string',
            'job_career_id'       => 'sometimes|required|integer|exists:job_careers,id',
            'status'              => 'sometimes|required|string',
            'internal_notes'      => 'sometimes|nullable|string',
            'attached_file_cv_url'      => "sometimes|required|file|mimes:pdf,doc,docx|max:$maxSizeKb",
            'attached_file_project_url' => "sometimes|nullable|file|mimes:pdf,doc,docx|max:$maxSizeKb",
            'attached_file_other_url'   => "sometimes|nullable|file|mimes:pdf,doc,docx|max:$maxSizeKb"
        ];
    }

    protected function failedValidation(Validator $validator)
    {
        throw new HttpResponseException(response()->json([
            'success' => false,
            'message' => $validator->errors()
        ], 422));
    }
}