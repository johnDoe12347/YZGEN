<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;
use Illuminate\Validation\Rule;

class StoreTownshipRequest extends FormRequest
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
            Rule::unique('townships', 'name_en')
                ->ignore($id)
                ->where(fn ($query) => $query->where('is_delete', 0)->where('distinct_id', $this->distinct_id)),
            ],

            'name_my' => [
                'nullable',
                'string',
                'max:255',
                Rule::unique('townships', 'name_my')
                    ->ignore($id)
                    ->where(fn ($query) => $query->where('is_delete', 0)->where('distinct_id', $this->distinct_id)),
            ],

            'distinct_id' => 'required|integer|exists:distincts,id',

            'is_delete' => 'nullable|boolean',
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