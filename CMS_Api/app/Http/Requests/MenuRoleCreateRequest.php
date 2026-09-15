<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class MenuRoleCreateRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    public function rules(): array
    {
        return [
            'menu_id' => [
                'required',
                'integer',
                'exists:menus,id',
            ],

            'role_id' => [
                'required',
                'integer',
                'exists:roles,id',
                Rule::unique('menus_roles', 'role_id')
                    ->where(fn ($query) => $query
                        ->where('menu_id', $this->menu_id)
                        ->where('is_delete', 0)
                    ),
            ]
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