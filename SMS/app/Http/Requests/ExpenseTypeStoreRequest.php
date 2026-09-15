<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

class ExpenseTypeStoreRequest extends FormRequest
{
    /**
     * Determine if the user is authorized to make this request.
     */
    public function authorize(): bool
    {
        return true;
    }

    /**
     * Get the validation rules that apply to the request.
     */
    public function rules(): array
    {
        return [
            'expense_type_name' => [
                'required',
                'string',
                'max:255',
                'unique:expense_types,expense_type_name,' . $this->route('id'),
            ],
        ];
    }

    /**
     * Custom validation messages.
     */
    public function messages(): array
    {
        return [
            'expense_type_name.required' =>'Expense type name is required.',
            'expense_type_name.string' =>'Expense type name must be a valid text.',
            'expense_type_name.max' =>'Expense type name must not exceed 255 characters.',
            'expense_type_name.unique' =>'This expense type already exists.',
        ];
    }
}

