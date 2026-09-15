<?php

namespace App\Http\Requests;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class CategoryUpdateRequest extends FormRequest
{ 
    public function authorize()
    {
        return true;
    }

    public function rules()
    {
        $id = $this->route('id');

        return [
            'parent_id' => 'sometimes|nullable|exists:categories,id',

            'name_en' => 'sometimes|string',
            'name_my' => 'sometimes|nullable|string',
            'name_ch' => 'sometimes|nullable|string',

            'slug' => [
                'sometimes',
                'required',
                'string',
                'max:50',
                Rule::unique('categories', 'slug')
                    ->ignore($this->route('id'))
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ], 
            'sort_order' => [
                'sometimes',
                'required',
                'integer',
                Rule::unique('categories', 'sort_order')
                    ->ignore($this->route('id'))
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ],
            'short_description' =>'sometimes|required|array',
            'short_description.en' => 'sometimes|required|string',
            'short_description.my' => 'sometimes|nullable|string',
            'short_description.ch' => 'sometimes|nullable|string',
            'show_more_label' => 'sometimes|nullable|string'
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