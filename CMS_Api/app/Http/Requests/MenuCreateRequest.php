<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class MenuCreateRequest extends FormRequest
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
            'name_en' => [
                'required',
                'string',
                Rule::unique('menus', 'name_en')
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ],

            'name_my' => [
                'nullable',
                'string',
                Rule::unique('menus', 'name_my')
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ],

            'name_ch' => [
                'nullable',
                'string',
                Rule::unique('menus', 'name_ch')
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ],

            'slug' => [
                'required',
                'string',
                'max:50',
                Rule::unique('menus', 'slug')
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ],

            'menu_route' => 'nullable|string|max:255',
            'icon_class_name' => 'nullable|mimes:jpg,jpeg,png,webp,svg|max:' .$maxSizeKb,

            'status' => 'required|string',

            'sort_order' => 'required|integer',
            'is_left_menu' => 'nullable|boolean',
            'template_no' => 'nullable|integer|min:0',
            'is_show_on_footer' => 'nullable|boolean',
            'footer_sort_order' => 'nullable|integer',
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