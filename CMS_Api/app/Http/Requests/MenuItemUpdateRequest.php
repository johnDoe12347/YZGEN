<?php

namespace App\Http\Requests;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;
class MenuItemUpdateRequest extends FormRequest
{
    public function authorize()
    {
        return true; // Adjust this based on your authentication logic
    }

    public function rules()
    {
        $id = $this->route('id');
        $maxSizeMb = env('MAX_FILE_SIZE', 5);
        $maxSizeKb = $maxSizeMb * 1024;
        return [
            'menu_id' => 'sometimes|integer|exists:menus,id',
            'parent_id' => 'sometimes|nullable|integer|exists:menu_items,id',

            'title_en' => 'sometimes|string',
            'title_my' => 'sometimes|nullable|string',
            'title_ch' => 'sometimes|nullable|string',

            'menu_item_group_en' => 'sometimes|string',
            'menu_item_group_my' => 'sometimes|nullable|string',
            'menu_item_group_ch' => 'sometimes|nullable|string',

            'route_url' => 'sometimes|nullable|string|max:255',
            'icon_class_name' => 'sometimes|nullable|mimes:jpg,jpeg,png,webp,svg|max:' .$maxSizeKb,

            'sort_order' => 'sometimes|required|numeric',

            'status' => 'sometimes|string',
            'is_show_on_home' => 'sometimes|nullable|boolean',
            'template_no' => 'sometimes|nullable|integer|min:0',
            'is_show_on_footer' => 'sometimes|nullable|boolean',
            'footer_sort_order' => 'sometimes|nullable|numeric',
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