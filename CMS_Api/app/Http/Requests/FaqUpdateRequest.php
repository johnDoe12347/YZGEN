<?php

namespace App\Http\Requests;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class FaqUpdateRequest extends FormRequest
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
            'question' => 'sometimes|required|array',
            'question.en' => 'sometimes|required|string',
            'question.my' => 'sometimes|nullable|string',
            'question.ch' => 'sometimes|nullable|string',
            'answer' => 'sometimes|required|array',
            'answer.en' => 'sometimes|required|string',
            'answer.my' => 'sometimes|nullable|string',
            'answer.ch' => 'sometimes|nullable|string',
            'reference_url' => 'sometimes|nullable|string',
            'category_id'   => 'sometimes|nullable|exists:categories,id',
            'menu_id'       => 'sometimes|nullable|integer|exists:menus,id',
            'menu_item_id'  => 'sometimes|nullable|integer|exists:menu_items,id'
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