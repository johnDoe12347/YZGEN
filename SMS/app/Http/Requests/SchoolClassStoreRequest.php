<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

class SchoolClassStoreRequest extends FormRequest
{
    /**
     * Determine if the user is authorized to make this request.
     *
     * @return bool
     */
    public function authorize()
    {
        return auth()->user()->can('create classes');
    }

    /**
     * Get the validation rules that apply to the request.
     *
     * @return array
     */
    public function rules()
    {
        return [
            'class_name' => 'required',
            'session_id' => 'required|integer|gt:0',
            'class_fees' => 'required|numeric|min:0',
            'class_fees_type' => 'required|string',
            'class_fees_due_day' => 'required|in:15th,end_of_month',
            'ferry_take_fees' => 'nullable|numeric|min:0',
            'hostel_stay_fees' => 'nullable|numeric|min:0',
        ];
    }
}
