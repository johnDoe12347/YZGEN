<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;

class CommentUpdateRequest extends FormRequest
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
            'post_id' => 'sometimes|exists:posts,id',

            'user_id' => 'nullable|exists:users,id',

            'guest_name' => 'nullable|string|max:255',

            'guest_email' => 'nullable|email|max:255',

            'content' => 'sometimes|string',

            'status' => 'sometimes|string',
        ];
    }

    /**
     * Custom Messages
     */
    public function messages()
    {
        return [
            'post_id.exists' => 'Selected post does not exist.',

            'user_id.exists' => 'Selected user does not exist.',

            'guest_email.email' => 'Guest email must be valid.',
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