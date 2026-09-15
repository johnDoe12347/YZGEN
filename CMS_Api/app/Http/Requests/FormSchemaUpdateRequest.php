<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class FormSchemaUpdateRequest extends FormRequest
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
        $id = $this->route('id'); 

        return [
            'product_type' => [
                'required',
                'string',
                Rule::unique('form_schemas', 'product_type')
                    ->ignore($id)
                    ->where(function ($query) {
                        return $query->where('is_delete', 0);
                    }),
            ],

            'version' => 'sometimes|required|string|max:50',
            'is_required_login' => 'sometimes|required|boolean',

            'form_title' => 'sometimes|required|array',
            'form_title.en' => 'sometimes|required|string',
            'form_title.my' => 'sometimes|required|string',
            'form_title.ch' => 'sometimes|required|string',

            'form_description' => 'sometimes|nullable|array',
            'form_description.en' => 'sometimes|nullable|string',
            'form_description.my' => 'sometimes|nullable|string',
            'form_description.ch' => 'sometimes|nullable|string',

            'category_id' => 'sometimes|required|exists:categories,id',

            'success_msg' => 'sometimes|required|array',
            'success_msg.en' => 'sometimes|required|string',
            'success_msg.my' => 'sometimes|required|string',
            'success_msg.ch' => 'sometimes|required|string',
            'page_id' => 'sometimes|nullable|exists:pages,id',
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