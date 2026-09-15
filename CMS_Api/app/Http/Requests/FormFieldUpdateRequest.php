<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;

class FormFieldUpdateRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    public function rules(): array
    {
        return [
            'form_schema_id' => 'sometimes|exists:form_schemas,id',

            'field_key' => 'sometimes|string|max:100',

            'field_type' => 'sometimes|required|string',

            'field_section' => 'sometimes|nullable|string|max:100',

            'sort_order' => 'sometimes|nullable|numeric|min:0',

            'is_required' => 'sometimes|nullable|boolean',
            'is_visible' => 'sometimes|nullable|boolean',
            'is_searchable' => 'sometimes|nullable|boolean',

            'field_label' => 'sometimes|array',
            'field_label.en' => 'sometimes|string',
            'field_label.my' => 'sometimes|string',
            'field_label.ch' => 'sometimes|string',

            'field_placeholder' => 'sometimes|nullable|array',
            'field_hint' => 'sometimes|nullable|array',

            'validation_rules' => 'sometimes|nullable|array',
            'field_options' => 'sometimes|nullable|array',
            'conditional_logic' => 'sometimes|nullable|array',

            'default_value' => 'sometimes|nullable|string|max:500',

            'max_file_size_kb' => 'sometimes|nullable|integer|min:0',
            'allowed_extensions' => 'sometimes|nullable|array',
            'allowed_extensions.*' => 'sometimes|string|max:20',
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