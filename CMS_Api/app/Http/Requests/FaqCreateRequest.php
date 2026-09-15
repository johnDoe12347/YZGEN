<?php

namespace App\Http\Requests;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class FaqCreateRequest extends FormRequest
{
    /**
     * Determine if the user is authorized to make this request.
     *
     * @return bool
     */
    public function authorize()
    {
        return true; // Adjust this based on your authentication logic
    }

    /**
     * Get the validation rules that apply to the request.
     *
     * @return array
     */
    public function rules()
    {
        return [
            'question' => 'required|array',
            'question.en' => 'required|string',
            'question.my' => 'nullable|string',
            'question.ch' => 'nullable|string',
            'answer' => 'required|array',
            'answer.en' => 'required|string',
            'answer.my' => 'nullable|string',
            'answer.ch' => 'nullable|string',
            'reference_url' => 'nullable|string',
            'category_id'   => 'nullable|exists:categories,id',
            'menu_id'       => 'nullable|integer|exists:menus,id',
            'menu_item_id'  => 'nullable|integer|exists:menu_items,id'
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