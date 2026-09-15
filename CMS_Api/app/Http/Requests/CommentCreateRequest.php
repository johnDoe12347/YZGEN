<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;

class CommentCreateRequest extends FormRequest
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
            'post_id' => 'required|exists:posts,id',

            'user_id' => 'nullable|exists:users,id',

            'guest_name' => 'required|string|max:255',

            'guest_email' => 'nullable|email|max:255',

            'content' => 'required|string',

            'status' => 'required|string',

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