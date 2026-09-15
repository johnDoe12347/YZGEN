<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class MenuItemCreateRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    public function rules(): array
    {
        $maxSizeMb = env('MAX_FILE_SIZE', 5);
        $maxSizeKb = $maxSizeMb * 1024;
        return [
            'menu_id' => 'required|integer|exists:menus,id',
            'parent_id' => 'nullable|integer|exists:menu_items,id',

            'title_en' => 'required|string',
            'title_my' => 'nullable|string',
            'title_ch' => 'nullable|string',

            'menu_item_group_en' => 'required|string',
            'menu_item_group_my' => 'nullable|string',
            'menu_item_group_ch' => 'nullable|string',

            'route_url' => 'nullable|string|max:255',
            'icon_class_name' => 'sometimes|nullable|mimes:jpg,jpeg,png,webp,svg|max:' . $maxSizeKb,

            'sort_order' => 'required|numeric',

            'is_delete' => 'nullable|boolean',
            'deleted_at' => 'nullable|date',
            'status'        => 'required|string',
            'is_show_on_home' => 'nullable|boolean',
            'template_no' => 'nullable|integer|min:0',
            'is_show_on_footer' => 'nullable|boolean',
            'footer_sort_order' => 'nullable|numeric',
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