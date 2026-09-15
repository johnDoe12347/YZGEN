<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;
class FormSchemaCreateRequest extends FormRequest
{
    /**
     * Authorize request
     */
    public function authorize()
    {
        return true;
    }

    /**
     * Validation Rules
     */
    public function rules(): array
    {
        return [
            'product_type' => [
                'required',
                'string',
                'max:255',
                Rule::unique('form_schemas', 'product_type')
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ], 
            'version' => 'required|string|max:50',
            'is_required_login' => 'required|boolean',

            'form_title' => 'required|array',
            'form_title.en' => 'required|string',
            'form_title.my' => 'required|string',
            'form_title.ch' => 'required|string',

            'form_description' => 'nullable|array',

            'category_id' => 'required|exists:categories,id',

            'success_msg' => 'required|array',
            'success_msg.en' => 'required|string',
            'success_msg.my' => 'required|string',
            'success_msg.ch' => 'required|string',
            'page_id' => 'nullable|exists:pages,id',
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