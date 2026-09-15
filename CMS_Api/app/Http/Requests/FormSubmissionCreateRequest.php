<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;

class FormSubmissionCreateRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    public function rules(): array
    {
        return [
            'form_schema_id' => 'required|exists:form_schemas,id',

            'user_id' => 'nullable|exists:users,id',

            'full_name' => 'required|string|max:100',
            'phone' => 'required|string|max:20',
            'email' => 'nullable|email|max:100',

            'nrc_number' => 'required|string|max:50',
            'date_of_birth' => 'required|date',

            'gender' => 'required|in:male,female,other',

            'dynamic_data' => 'nullable|array',

            'status' => 'nullable|string',
            'internal_note' => 'nullable|string'

        ];
    }

    /**
     * Custom Error Response
     */
    protected function failedValidation(Validator $validator)
    {
        throw new HttpResponseException(response()->json([
            'success' => false,
            'message' => $validator->errors()
        ], 422));
    }
}