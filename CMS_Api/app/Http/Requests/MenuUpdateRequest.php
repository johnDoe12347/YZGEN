<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class MenuUpdateRequest extends FormRequest
{
    public function authorize()
    {
        return true; // Adjust this based on your authentication logic
    }

    public function rules()
    {
        $maxSizeMb = env('MAX_FILE_SIZE', 5);
        $maxSizeKb = $maxSizeMb * 1024;
        $id = $this->route('id');

        return [
            'name_en' => [
                'sometimes',
                'required',
                'string',
                Rule::unique('menus', 'name_en')
                    ->ignore($this->route('id'))
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ],

            'name_my' => [
                'sometimes',
                'nullable',
                'string',
                Rule::unique('menus', 'name_my')
                    ->ignore($this->route('id'))
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ],

            'name_ch' => [
                'sometimes',
                'nullable',
                'string',
                Rule::unique('menus', 'name_ch')
                    ->ignore($this->route('id'))
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ],

            'slug' => [
                'sometimes',
                'required',
                'string',
                'max:50',
                Rule::unique('menus', 'slug')
                    ->ignore($this->route('id'))
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ],

            'menu_route' => 'sometimes|nullable|string|max:255',
            'icon_class_name' => 'sometimes|nullable|mimes:jpg,jpeg,png,webp,svg|max:' .$maxSizeKb,

            'status' => 'sometimes|string',
            'sort_order' => 'sometimes|required|integer',
            'is_left_menu' => 'sometimes|nullable|boolean',
            'template_no' => 'sometimes|nullable|integer|min:0',
            'is_show_on_footer' => 'sometimes|nullable|boolean',
            'footer_sort_order' => 'sometimes|nullable|integer',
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