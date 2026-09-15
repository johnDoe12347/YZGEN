<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

class TeacherFeesPaymentRequest extends FormRequest
{
    public function authorize()
    {
        return auth()->check();
    }

    public function rules()
    {
        $rules = [
            'teacher_id' => 'required|exists:users,id',
            'class_id' => 'nullable|exists:school_classes,id',
            'amount' => 'required|numeric|min:0',
            'payment_for' => 'required|string|max:255',
            'payment_date' => 'required|date_format:d/m/Y',
            'payment_method' => 'nullable|string|max:255',
            'remarks' => 'nullable|string',
            'fees_status' => 'required|string|max:255',
            'received_img_url' => 'nullable|image|mimes:jpg,jpeg,png|max:2048',
        ];

        return $rules;
    }
}