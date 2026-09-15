<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
class FormSubmissionUpdateRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    public function rules(): array
    {
        return [
            'form_schema_id' => 'sometimes|exists:form_schemas,id',

            'user_id' => 'sometimes|nullable|exists:users,id',

            'full_name' => 'sometimes|string|max:100',
            'phone' => 'sometimes|string|max:20',
            'email' => 'sometimes|nullable|email|max:100',

            'nrc_number' => 'sometimes|required|string|max:50',
            'date_of_birth' => 'sometimes|required|date',

            'gender' => 'sometimes|required|in:male,female,other',

            'dynamic_data' => 'sometimes|nullable|array',

            'status' => 'sometimes|nullable|string',
            'internal_note' => 'sometimes|required|string'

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