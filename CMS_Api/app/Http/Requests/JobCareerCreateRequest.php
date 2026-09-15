<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;

class JobCareerCreateRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    public function rules(): array
    {
        return [
            'category_id'          => 'nullable|integer|exists:categories,id',
            'menu_id'              => 'nullable|integer|exists:menus,id',
            'menu_item_id'         => 'nullable|integer|exists:menu_items,id',
            'job_title_en'         => 'required|string|max:255',
            'job_title_my'         => 'nullable|string|max:255',
            'job_description_en'   => 'required|string',
            'job_description_my'   => 'nullable|string',
            'job_requirement_en'   => 'required|string',
            'job_requirement_my'   => 'nullable|string',
            'job_type'            => 'required|string',
            'department_id'       => 'nullable|integer|exists:departments,id',
            'branch_id'           => 'nullable|integer|exists:branches,id',
            'status'              => 'required|string',
            'salary_status_en'       => 'nullable|string',
            'salary_status_my'       => 'nullable|string',
            'valid_from'          => 'required|date',
            'valid_to'            => 'required|date|after_or_equal:valid_from',
            'job_position'        => 'required|string',
            'required_skills_en'  => 'required|string',
            'required_skills_my'  => 'nullable|string',
            'benefit_ids' => 'nullable|array',       // Must be an array
            'benefit_ids.*' => 'exists:benefits,id', // Every selected ID must exist in your benefits table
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