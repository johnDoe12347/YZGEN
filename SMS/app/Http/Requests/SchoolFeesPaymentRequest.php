<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

class SchoolFeesPaymentRequest extends FormRequest
{
    public function authorize()
    {
        return auth()->check();
    }

    public function rules()
    {
        $rules = [
            'amount' => 'required|numeric|min:0',
            'student_id' => 'required|exists:users,id',
            'class_id' => 'required|exists:school_classes,id',
            //'section_id' => 'required|exists:sections,id',
            'payment_date' => 'required|date_format:d/m/Y',
            'payment_method' => 'nullable|string|max:50',
            'reference_no' => 'nullable|string|max:100',
            'remarks' => 'nullable|string',
            'fees_status' => 'required|string',
            'event_image_url' => 'nullable|image|mimes:jpg,jpeg,png|max:2048',
        ];
        // if ($this->isMethod('post')) {
        //     $rules['event_image_url'] = 'nullable|image|mimes:jpeg,png,jpg,gif,svg|max:2048';
        // } else {
        //     $rules['event_image_url'] = 'nullable|string';
        // }
        return $rules;
    }
}
