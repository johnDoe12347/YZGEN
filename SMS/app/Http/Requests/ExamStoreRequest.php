<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

class ExamStoreRequest extends FormRequest
{
    /**
     * Determine if the user is authorized to make this request.
     *
     * @return bool
     */
    public function authorize()
    {
        return auth()->user()->can('create exams');
    }

    protected function prepareForValidation()
{
    $this->merge([
        'start_date' => strtoupper($this->start_date),
        'end_date'   => strtoupper($this->end_date),
    ]);
}


    /**
     * Get the validation rules that apply to the request.
     *
     * @return array
     */
    public function rules()
    {
        return [
            'exam_name'     => 'required|string',
            'start_date' => 'required|date_format:d-m-Y g:i A',
            'end_date'   => 'required|date_format:d-m-Y g:i A|after:start_date',
            'semester_id'   => 'required|integer|gt:0',
            'class_id'      => 'required|integer|gt:0',
            'course_id'     => 'required|integer|gt:0',
            'session_id'    => 'required|integer|gt:0',
            'chapter_end_type_id' => 'required|integer'
        ];
    }
}
