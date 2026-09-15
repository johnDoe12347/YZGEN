<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class StoreDistinctRequest extends FormRequest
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
            Rule::unique('distincts', 'name_en')
                ->ignore($id)
                ->where(fn ($query) => $query->where('is_delete', 0)->where('regions_state_id', $this->regions_state_id)),
            ],

            'name_my' => [
                'nullable',
                'string',
                'max:255',
                Rule::unique('distincts', 'name_my')
                    ->ignore($id)
                    ->where(fn ($query) => $query->where('is_delete', 0)->where('regions_state_id', $this->regions_state_id)),
            ],

            'order_no' => [
                'required',
                'numeric',
                Rule::unique('distincts', 'order_no')
                    ->ignore($id)
                    ->where(fn ($query) => $query->where('is_delete', 0)->where('regions_state_id', $this->regions_state_id)),
            ],

            'regions_state_id' => [
                'required',
                'integer',
                'exists:regions_states,id',
            ],

            'is_delete' => 'nullable|boolean',
        ];
    }

    public function messages(): array
    {
        return [
            'name_en.required' => 'English name is required.',
            'name_en.unique' => 'English name already exists.',
            'name_my.unique' => 'Myanmar name already exists.',
            'order_no.required' => 'Order number cannot be null.',
            'order_no.integer' => 'Order number must be a number.',
            'order_no.unique' => 'Order number already exists.',
            'regions_state_id.required' => 'Region/State ID cannot be null.',
            'regions_state_id.integer' => 'Region/State ID must be a number.',
            'regions_state_id.exists' => 'Region/State does not exist.',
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