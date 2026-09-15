<?php

namespace App\Http\Requests;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class LoanCalculatorRuleUpdateRequest extends FormRequest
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
            'rule_type' => 'sometimes|required|string',
            'rules'     => 'sometimes|required|array',
            'category_id'   => 'sometimes|nullable|exists:categories,id',
            'menu_id'       => 'sometimes|nullable|integer|exists:menus,id',
            'menu_item_id'  => 'sometimes|nullable|integer|exists:menu_items,id',
            'is_show_on_home' => 'sometimes|nullable|boolean'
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