<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
class JobApplicantCreateRequest extends FormRequest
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
            'applicant_name'      => 'required|string|max:255',
            'applicant_email'     => 'required|email|max:255',
            'contact_phone'     => 'required|string|max:20',
            'subject'             => 'required|string|max:255',
            'cover_letter'        => 'required|string',
            'job_career_id'       => 'required|integer|exists:job_careers,id',
            'status'              => 'required|string',
            'internal_notes'      => 'nullable|string',
            'attached_file_cv_url'      => "required|file|mimes:pdf,doc,docx|max:$maxSizeKb",
            'attached_file_project_url' => "nullable|file|mimes:pdf,doc,docx|max:$maxSizeKb",
            'attached_file_other_url'   => "nullable|file|mimes:pdf,doc,docx|max:$maxSizeKb"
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