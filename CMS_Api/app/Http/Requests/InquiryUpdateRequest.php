<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;

class InquiryUpdateRequest extends FormRequest
{
    /**
     * Authorize request
     */
    public function authorize()
    {
        return true;
    }

    /**
     * Validation Rules
     */
    public function rules()
    {
        return [
            'contact_name'  => 'sometimes|required|string|max:255',
            'contact_email' => 'sometimes|required|email|max:255',
            'phone'         => 'nullable|string|max:50',
            'subject'       => 'sometimes|required|string|max:255',
            'message'       => 'sometimes|required|string',
            'department_id' => 'nullable|integer|exists:departments,id',
            'status'        => 'sometimes|string',
            'internal_notes'=> 'nullable|string',
        ];
    }

    /**
     * Custom Error Messages
     */
    public function messages()
    {
        return [
            'contact_name.required'  => 'Contact name is required.',
            'contact_email.required' => 'Contact email is required.',
            'contact_email.email'    => 'Invalid email format.',
            'subject.required'       => 'Subject is required.',
            'message.required'       => 'Message is required.',
            'status.in'              => 'Invalid status value.',
            'department_id.exists'   => 'Department does not exist.',
        ];
    }

    /**
     * Failed Validation Response
     */
    protected function failedValidation(Validator $validator)
    {
        throw new HttpResponseException(response()->json([
            'success' => false,
            'message' => $validator->errors()
        ], 422));
    }
}