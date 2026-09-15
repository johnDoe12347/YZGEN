<?php

namespace App\Http\Requests;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class CategoryCreateRequest extends FormRequest
{
    public function authorize()
    {
        return true;
    }

    public function rules()
    {
        return [
            'parent_id' => 'nullable|exists:categories,id',
            'name_en' => 'required|string',
            'name_my' => 'nullable|string',
            'name_ch' => 'nullable|string',
            'slug' => [
                'required',
                'string',
                'max:50',
                Rule::unique('categories', 'slug')
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ], 
            'sort_order' => [
                'required',
                'integer',
                Rule::unique('categories', 'sort_order')
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ],
            'short_description' =>'required|array',
            'short_description.en' => 'required|string',
            'short_description.my' => 'nullable|string',
            'short_description.ch' => 'nullable|string',
            'show_more_label' => 'nullable|string'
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