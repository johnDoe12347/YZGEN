<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class MenuRoleUpdateRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    public function rules(): array
    {
        $id = $this->route('id'); 

        return [
            'menu_id' => [
                'sometimes',
                'required',
                'integer',
                'exists:menus,id',
            ],

            'role_id' => [
                'sometimes',
                'required',
                'integer',
                'exists:roles,id',
                Rule::unique('menus_roles', 'role_id')
                    ->where(fn ($query) => $query
                        ->where('menu_id', $this->menu_id)
                        ->where('is_delete', 0)
                    )
                    ->ignore($id),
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