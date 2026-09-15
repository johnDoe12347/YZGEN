<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;

class DocumentCreateRequest extends FormRequest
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
            'department_id' => 'required|exists:departments,id',
            'category_id'   => 'required|exists:categories,id',
            'title_en' => 'required|string',
            'title_my' => 'nullable|string',
            'title_ch' => 'nullable|string',
            'content_en' => 'nullable|string',
            'content_my' => 'nullable|string',
            'content_ch' => 'nullable|string',
            'file_path'          => 'nullable|file|mimes:pdf|max:' . $maxSizeKb,
            'posted_year'   => 'nullable|string|max:50',
            'status' => 'required|string',
            'menu_id'       => 'nullable|integer|exists:menus,id',
            'menu_item_id'  => 'nullable|integer|exists:menu_items,id',
            'featured_mobile_image' => 'nullable|file|mimes:jpeg,png,jpg,gif,svg|max:' . $maxSizeKb,
            'featured_desktop_image' => 'nullable|file|mimes:jpeg,png,jpg,gif,svg|max:' . $maxSizeKb,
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