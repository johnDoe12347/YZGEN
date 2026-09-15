<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;

class FormSubmissionAttchmentUpdateRequest extends FormRequest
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
            'form_submission_id' => 'sometimes|required|exists:form_submissions,id',
            'field_key' => 'sometimes|required|string',

            'file_path' => 'sometimes|file|mimes:pdf,doc,docx,jpg,jpeg,png|max:' . $maxSizeKb,

            'is_verified' => 'sometimes|boolean',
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