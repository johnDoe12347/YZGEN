<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class BranchUpdateRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

   public function rules(): array
    {
        return [
            'department_id'   => 'sometimes|integer|exists:departments,id',
            'type'            => 'sometimes|string',

            'name_en' => [
                'sometimes',
                'required',
                'string',
                Rule::unique('branches', 'name_en')
                    ->ignore($this->route('id'))
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ],

            'name_my' => [
                'sometimes',
                'nullable',
                'string',
                Rule::unique('branches', 'name_my')
                    ->ignore($this->route('id'))
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ],

            'name_ch' => [
                'sometimes',
                'nullable',
                'string',
                Rule::unique('branches', 'name_ch')
                    ->ignore($this->route('id'))
                    ->where(fn ($query) => $query->where('is_delete', 0)),
            ],

            'address_en'      => 'sometimes|string|max:255',
            'address_my'      => 'sometimes|nullable|string|max:255',
            'address_ch'      => 'sometimes|nullable|string|max:255',

            'city_id'         => 'sometimes|integer|exists:cities,id',
            'township_id'     => 'sometimes|integer|exists:townships,id',
            'region_state_id' => 'sometimes|integer|exists:regions_states,id',
            'distinct_id'     => 'sometimes|integer|exists:distincts,id',

            'opening_hours'   => 'sometimes|required',

            'latitude'        => 'sometimes|numeric|between:-90,90',
            'longitude'       => 'sometimes|numeric|between:-180,180',

            'status'          => 'sometimes|string',
            'embed_map_src' => 'sometimes|nullable|string',
            'shared_map_url'=> 'sometimes|nullable|string',
            'phone_numbers' => 'sometimes|nullable|string|max:255'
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