<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class BranchCreateRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    public function rules(): array
    {
        return [
            'department_id'   => 'nullable|integer|exists:departments,id',
            'type'            => 'required|string',
            'name_en' => [
                'required',
                'string',
                Rule::unique('branches', 'name_en')
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ],

            'name_my' => [
                'nullable',
                'string',
                Rule::unique('branches', 'name_my')
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ],

            'name_ch' => [
                'nullable',
                'string',
                Rule::unique('branches', 'name_ch')
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ],

            'address_en'      => 'required|string|max:255',
            'address_my'      => 'nullable|string|max:255',
            'address_ch'      => 'nullable|string|max:255',
            'city_id'         => 'required|integer|exists:cities,id',
            'township_id'     => 'required|integer|exists:townships,id',
            'region_state_id' => 'required|integer|exists:regions_states,id',
            'distinct_id'     => 'required|integer|exists:distincts,id',
            'phone_numbers'   => 'nullable|string|max:255',
            'opening_hours'   => 'required',
            'latitude'        => 'required|numeric|between:-90,90',
            'longitude'       => 'required|numeric|between:-180,180',
            'status'        => 'required|string',
            'embed_map_src' => 'nullable|string',
            'shared_map_url'=> 'nullable|string'
            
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