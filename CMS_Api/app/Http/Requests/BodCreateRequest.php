<?php

namespace App\Http\Requests;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class BodCreateRequest extends FormRequest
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
            'member_name' => 'required|array',
            'position' => 'required|array',
            'profile_details' => 'nullable|array',
            'member_messages' => 'nullable|array',
            'profile_url' => 'nullable|mimes:jpg,jpeg,png,webp,svg|max:' .$maxSizeKb,
            'joined_at' => 'nullable|date',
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