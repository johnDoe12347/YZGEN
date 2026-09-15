<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

class AttendanceStoreRequest extends FormRequest
{
    /**
     * Determine if the user is authorized to make this request.
     *
     * @return bool
     */
    public function authorize()
    {
        return auth()->user()->can('take attendances');
    }

    /**
     * Get the validation rules that apply to the request.
     *
     * @return array
     */
    public function rules()
    {
        return [
            'class_id'              => 'integer',
            'student_id'           => 'required|integer',
            'status'                => 'required|array|min:1',
            'session_id'            => 'required',
            'attendanced_date'     => 'required|date_format:d/m/Y',
            'remarks'              => 'nullable|string|max:255',
        ];
    }
}
