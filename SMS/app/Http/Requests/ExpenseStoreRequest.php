<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

class ExpenseStoreRequest extends FormRequest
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

            // =====================================================
            // EXPENSE HEADER
            // =====================================================

            'expense_header_name' => [
                'required',
                'string',
                'max:255',
            ],

            'expense_header_description' => [
                'nullable',
                'string',
            ],

            'expensed_at' => [
                'required',
                'date_format:d/m/Y',
            ],

            'notes' => [
                'nullable',
                'string',
            ],


            // =====================================================
            // EXPENSE ITEMS
            // =====================================================

            'items' => [
                'required',
                'array',
                'min:1',
            ],


            // =====================================================
            // EXISTING ITEM ID
            // =====================================================

            'items.*.id' => [
                'nullable',
                'integer',
            ],


            // =====================================================
            // EXPENSE TYPE
            // =====================================================

            'items.*.expense_type_id' => [
                'required',
                'integer',
                'exists:expense_types,id',
            ],


            // =====================================================
            // COUNT
            // =====================================================

            'items.*.count' => [
                'required',
                'integer',
                'min:1',
            ],


            // =====================================================
            // COST
            // =====================================================

            'items.*.expense_cost_amount' => [
                'required',
                'numeric',
                'min:0',
            ],


            // =====================================================
            // ITEM NOTES
            // =====================================================

            'items.*.notes' => [
                'nullable',
                'string',
            ],


            // =====================================================
            // NEW ATTACHMENT
            // =====================================================

            'items.*.attached_file_url' => [
                'nullable',
                'file',
                'mimes:pdf,doc,docx,xls,xlsx,jpg,jpeg,png,gif,webp',
                'max:10240',
            ],


            // =====================================================
            // EXISTING ATTACHMENT
            //
            // Used when editing an expense and the user does not
            // upload a replacement file.
            // =====================================================

            'items.*.existing_attached_file_url' => [
                'nullable',
                'string',
                'max:1000',
            ],
        ];
    }


    /**
     * Custom validation messages.
     */
    public function messages(): array
    {
        return [

            // =====================================================
            // EXPENSE HEADER
            // =====================================================

            'expense_header_name.required' =>
                'Expense name is required.',

            'expense_header_name.string' =>
                'Expense name must be a valid text.',

            'expense_header_name.max' =>
                'Expense name must not exceed 255 characters.',


            'expense_header_description.string' =>
                'Expense description must be a valid text.',


            'expensed_at.required' =>
                'Expense date is required.',

            'expensed_at.date_format' =>
                'Expense date must be in dd/mm/yyyy format.',


            'notes.string' =>
                'Notes must be a valid text.',


            // =====================================================
            // ITEMS
            // =====================================================

            'items.required' =>
                'At least one expense item is required.',

            'items.array' =>
                'Expense items must be a valid list.',

            'items.min' =>
                'At least one expense item is required.',


            // =====================================================
            // ITEM ID
            // =====================================================

            'items.*.id.integer' =>
                'Invalid expense item ID.',


            // =====================================================
            // EXPENSE TYPE
            // =====================================================

            'items.*.expense_type_id.required' =>
                'Please select an expense type.',

            'items.*.expense_type_id.integer' =>
                'The expense type must be valid.',

            'items.*.expense_type_id.exists' =>
                'The selected expense type is invalid.',


            // =====================================================
            // COUNT
            // =====================================================

            'items.*.count.required' =>
                'Expense count is required.',

            'items.*.count.integer' =>
                'Expense count must be a whole number.',

            'items.*.count.min' =>
                'Expense count must be at least 1.',


            // =====================================================
            // COST
            // =====================================================

            'items.*.expense_cost_amount.required' =>
                'Expense cost is required.',

            'items.*.expense_cost_amount.numeric' =>
                'Expense cost must be a number.',

            'items.*.expense_cost_amount.min' =>
                'Expense cost cannot be negative.',


            // =====================================================
            // ITEM NOTES
            // =====================================================

            'items.*.notes.string' =>
                'Item notes must be a valid text.',


            // =====================================================
            // ATTACHMENT
            // =====================================================

            'items.*.attached_file_url.file' =>
                'The attachment must be a valid file.',

            'items.*.attached_file_url.mimes' =>
                'Allowed files are PDF, Word, Excel, JPG, PNG, GIF and WEBP.',

            'items.*.attached_file_url.max' =>
                'The attachment must not exceed 10MB.',


            // =====================================================
            // EXISTING ATTACHMENT
            // =====================================================

            'items.*.existing_attached_file_url.string' =>
                'The existing attachment path is invalid.',

            'items.*.existing_attached_file_url.max' =>
                'The existing attachment path is too long.',
        ];
    }
}