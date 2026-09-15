<?php

namespace App\Http\Requests;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Http\Exceptions\HttpResponseException;

class BenefitUpdateRequest extends FormRequest
{
    /**
     * Determine if the user is authorized to make this request.
     *
     * @return bool
     */
    public function authorize()
    {
        return true; // Adjust this based on your authentication logic
    }

    /**
     * Get the validation rules that apply to the request.
     *
     * @return array
     */
    public function rules()
    {
        $maxSizeMb = env('MAX_FILE_SIZE', 5);
        $maxSizeKb = $maxSizeMb * 1024;
        return[
            'title' =>'sometimes|required|array',
            'title.en' => 'sometimes|required|string|max:255',
            'title.my' => 'sometimes|nullable|string|max:255',
            'title.ch' => 'sometimes|nullable|string|max:255',
            'description' => 'sometimes|required|array',
            'description.en' => 'sometimes|required|string',
            'description.my' => 'sometimes|nullable|string',
            'description.ch' => 'sometimes|nullable|string',
            'icon_path_url' =>'sometimes|required|mimes:jpg,jpeg,png,webp,svg|max:' .$maxSizeKb,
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