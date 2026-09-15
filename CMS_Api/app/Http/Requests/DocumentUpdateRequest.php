<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;

class DocumentUpdateRequest extends FormRequest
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
    public function rules()
    {
        $maxSizeMb = env('MAX_FILE_SIZE', 5);
        $maxSizeKb = $maxSizeMb * 1024;
        return [
            'department_id' => 'sometimes|exists:departments,id',
            'category_id'   => 'sometimes|exists:categories,id',

            'title_en' => 'sometimes|string',
            'title_my' => 'sometimes|nullable|string',
            'title_ch' => 'sometimes|nullable|string',

            'content_en' => 'sometimes|nullable|string',
            'content_my' => 'sometimes|nullable|string',
            'content_ch' => 'sometimes|nullable|string',

            'file_path' => 'sometimes|file|mimes:pdf|max:' . $maxSizeKb,

            'posted_year' => 'sometimes|nullable|string|max:50',

            'status' => 'sometimes|string',
            'menu_id'       => 'sometimes|nullable|integer|exists:menus,id',
            'menu_item_id'  => 'sometimes|nullable|integer|exists:menu_items,id',
            'featured_mobile_image' => 'sometimes|nullable|file|mimes:jpeg,png,jpg,gif,svg|max:' . $maxSizeKb,
            'featured_desktop_image' => 'sometimes|nullable|file|mimes:jpeg,png,jpg,gif,svg|max:' . $maxSizeKb,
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