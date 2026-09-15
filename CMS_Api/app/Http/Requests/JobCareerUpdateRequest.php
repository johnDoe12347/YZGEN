<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;

class JobCareerUpdateRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    public function rules(): array
    {
        return [
            'category_id'          => 'sometimes|integer|exists:categories,id',
            'menu_id'              => 'sometimes|integer|exists:menus,id',
            'menu_item_id'         => 'sometimes|integer|exists:menu_items,id',
            'job_title_en'         => 'sometimes|required|string|max:255',
            'job_title_my'         => 'sometimes|nullable|string|max:255',
            'job_description_en'   => 'sometimes|required|string',
            'job_description_my'   => 'sometimes|nullable|string',
            'job_requirement_en'   => 'sometimes|required|string',
            'job_requirement_my'   => 'sometimes|nullable|string',
            'job_type'            => 'sometimes|string',
            'department_id'       => 'sometimes|integer|exists:departments,id',
            'branch_id'           => 'sometimes|integer|exists:branches,id',
            'status'              => 'sometimes|string',
            'salary_status_en'       => 'sometimes|nullable|string',
            'salary_status_my'       => 'sometimes|nullable|string',
            'valid_from'          => 'sometimes|date',
            'valid_to'            => 'sometimes|date|after_or_equal:valid_from',
            'job_position'        => 'sometimes|required|string',
            'required_skills_en'  => 'sometimes|required|string',
            'required_skills_my'  => 'sometimes|nullable|string',
            'benefit_ids' => 'sometimes|nullable|array',    
            'benefit_ids.*' => 'exists:benefits,id', 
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