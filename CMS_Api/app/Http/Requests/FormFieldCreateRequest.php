<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;

class FormFieldCreateRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    public function rules(): array
    {
        return [
            'form_schema_id' => 'required|exists:form_schemas,id',

            'field_key' => 'required|string|max:100',

            'field_type' => 'required|string',

            'field_section' => 'nullable|string|max:100',

            'sort_order' => 'nullable|numeric|min:0',

            'is_required' => 'nullable|boolean',
            'is_visible' => 'nullable|boolean',
            'is_searchable' => 'nullable|boolean',

            'field_label' => 'required|array',
            'field_label.en' => 'required|string',
            'field_label.my' => 'required|string',
            'field_label.ch' => 'required|string',

            'field_placeholder' => 'nullable|array',
            'field_hint' => 'nullable|array',

            'validation_rules' => 'nullable|array',
            'field_options' => 'nullable|array',
            'conditional_logic' => 'nullable|array',

            'default_value' => 'nullable|string|max:500',

            'max_file_size_kb' => 'nullable|integer|min:0',
            'allowed_extensions' => 'nullable|array',
            'allowed_extensions.*' => 'string|max:20',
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