<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class StoreCityRequest extends FormRequest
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
            Rule::unique('cities', 'name_en')
                ->ignore($id)
                ->where(fn ($query) => $query->where('is_delete', 0)->where('township_id', $this->township_id)),
            ],

            'name_my' => [
                'nullable',
                'string',
                'max:255',
                Rule::unique('cities', 'name_my')
                    ->ignore($id)
                    ->where(fn ($query) => $query->where('is_delete', 0)->where('township_id', $this->township_id)),
            ],
            'code' => [
                'nullable',
                'string',
                'max:255',
                Rule::unique('cities', 'code')
                    ->ignore($id)
                    ->where(fn ($query) => $query->where('is_delete', 0)->where('township_id', $this->township_id)),
            ],
            'township_id' => 'required|integer|exists:townships,id',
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