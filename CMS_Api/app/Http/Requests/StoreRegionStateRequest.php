<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class StoreRegionStateRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    public function rules(): array
    {
        $id = $this->route('id');

        return [
            'name_en' => [
                'required',
                'string',
                'max:255',
                Rule::unique('regions_states', 'name_en')
                    ->ignore($id)
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ],

            'name_my' => [
                'nullable',
                'string',
                'max:255',
                Rule::unique('regions_states', 'name_my')
                    ->ignore($id)
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ],

            'order_no' => [
                'required',
                'integer',
                Rule::unique('regions_states', 'order_no')
                    ->ignore($id)
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ],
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