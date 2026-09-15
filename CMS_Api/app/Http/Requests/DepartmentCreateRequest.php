<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class DepartmentCreateRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    public function rules(): array
    {
        return [
            'name_en' => [
                'required',
                'string',
                'max:255',
                Rule::unique('departments', 'name_en')
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ], 
            'name_my' => [
                'nullable',
                'string',
                'max:255',
                Rule::unique('departments', 'name_my')
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ], 
            'code' => [
                'required',
                'string',
                'max:255',
                Rule::unique('departments', 'code')
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ], 
            'extension_phone' => 'nullable|string|max:20',
            'email' => 'nullable|email|max:150',
            'is_public_contact' => 'nullable|boolean'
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