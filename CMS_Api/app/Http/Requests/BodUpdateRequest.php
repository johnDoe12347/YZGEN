<?php

namespace App\Http\Requests;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class BodUpdateRequest extends FormRequest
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
        $maxSizeMb = env('MAX_FILE_SIZE', 5);
        $maxSizeKb = $maxSizeMb * 1024;
        return [
            'member_name' => 'sometimes|required|array',
            'position' => 'sometimes|required|array',
            'profile_details' => 'sometimes|nullable|array',
            'member_messages' => 'sometimes|nullable|array',
            'profile_url' =>  'sometimes|nullable|mimes:jpg,jpeg,png,webp,svg|max:' .$maxSizeKb,
            'joined_at' => 'sometimes|nullable|date',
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