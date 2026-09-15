<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;

class PermissionRoleUpdateRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

   public function rules(): array
    {
        return [
            'role_id'       => 'sometimes|integer|exists:roles,id',
            'menu_id' => [
                'sometimes',
                'required',
                'integer',
                'exists:menus,id',
            ],
            'enable_create' => 'sometimes|nullable|boolean',
            'enable_update' => 'sometimes|nullable|boolean',
            'enable_delete' => 'sometimes|nullable|boolean',
            'enable_read'   => 'sometimes|nullable|boolean',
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