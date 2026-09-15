<?php

namespace App\Http\Requests;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class UserUpdateRequest extends FormRequest
{
    public function authorize()
    {
        return true;
    }

    public function rules()
    {
        return [
            'name' => 'sometimes|string|max:255',

            'email' => [
                'sometimes',
                'required',
                'email', 
                'max:255',
                Rule::unique('users', 'email')
                    ->ignore($this->route('id')) 
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ],


            'department_id' => 'sometimes|nullable|integer|exists:departments,id',
            'is_system_user' => 'sometimes|nullable|boolean'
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