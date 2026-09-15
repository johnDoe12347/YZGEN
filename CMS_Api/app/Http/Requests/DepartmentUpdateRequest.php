<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class DepartmentUpdateRequest extends FormRequest
{
    public function authorize()
    {
        return true; // Adjust this based on your authentication logic
    }

    public function rules()
    {
        $id = $this->route('id');

        return [
            'name_en' => [
                'sometimes',
                'required',
                'string',
                'max:255',
                Rule::unique('departments', 'name_en')
                    ->ignore($this->route('id'))
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ], 
            'name_my' => [
                'sometimes',
                'nullable',
                'string',
                'max:255',
                Rule::unique('departments', 'name_my')
                    ->ignore($this->route('id'))
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ], 
            'code' => [
                'sometimes',
                'required',
                'string',
                'max:255',
                Rule::unique('departments', 'code')
                    ->ignore($this->route('id'))
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ], 
            'extension_phone' => 'sometimes|nullable|string|max:20',
            'email' => 'sometimes|nullable|email|max:150',
            'is_public_contact' => 'sometimes|nullable|boolean'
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