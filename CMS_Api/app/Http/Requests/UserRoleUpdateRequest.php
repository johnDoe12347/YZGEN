<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;

class UserRoleUpdateRequest extends FormRequest
{
    public function authorize()
    {
        return true; // Allow all users to make this request, adjust as needed
    }

    public function rules()
    {
        return [
            'user_id' => 'sometimes|integer|exists:users,id',
            'role_id' => 'sometimes|integer|exists:roles,id',
            'assigned_by' => 'sometimes|nullable|integer|exists:users,id',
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