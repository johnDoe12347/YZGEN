<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

class StoreMessageBoxRequest extends FormRequest
{
    public function authorize()
    {
        return true;
    }

    public function rules()
    {
        return [

            /*
            |--------------------------------------------------------------------------
            | RECEIVER TYPE
            |--------------------------------------------------------------------------
            */

            'receiver_type' => [
                'required',
                'in:General,SpecificTeacher,SchoolFeesPayment,LeaveRequest'
            ],

            /*
            |--------------------------------------------------------------------------
            | RECEIVER
            |--------------------------------------------------------------------------
            */

            'receiver_id' => [
                'nullable',
                'exists:users,id'
            ],

            /*
            |--------------------------------------------------------------------------
            | CONTENT
            |--------------------------------------------------------------------------
            */

            'subject' => [
                'nullable',
                'string',
                'max:255'
            ],

            'message' => [
                'required',
                'string',
                'min:5'
            ],

            /*
            |--------------------------------------------------------------------------
            | PAYMENT IMAGE
            |--------------------------------------------------------------------------
            */

            'payment_img' => [
                'nullable',
                'image',
                'mimes:jpg,jpeg,png',
                'max:2048'
            ],

            /*
            |--------------------------------------------------------------------------
            | LEAVE REQUEST
            |--------------------------------------------------------------------------
            */

            'requested_date' => [
                'nullable',
                'date'
            ],

            'requested_status' => [
                'nullable',
                'in:HalfDay,FullDay'
            ],
        ];
    }

    /*
    |--------------------------------------------------------------------------
    | CUSTOM MESSAGES
    |--------------------------------------------------------------------------
    */

    public function messages()
    {
        return [

            'receiver_type.required' =>
                'Please select receiver type.',

            'receiver_type.in' =>
                'Invalid receiver type selected.',

            'receiver_id.exists' =>
                'Selected teacher does not exist.',

            'subject.max' =>
                'Subject cannot exceed 255 characters.',

            'message.required' =>
                'Message is required.',

            'message.min' =>
                'Message must be at least 5 characters.',

            'payment_img.image' =>
                'Payment file must be an image.',

            'payment_img.mimes' =>
                'Payment image must be JPG, JPEG or PNG.',

            'payment_img.max' =>
                'Payment image size cannot exceed 2MB.',

            'requested_date.date' =>
                'Requested date is invalid.',

            'requested_status.in' =>
                'Requested status must be HalfDay or FullDay.',
        ];
    }

    /*
    |--------------------------------------------------------------------------
    | CUSTOM VALIDATION
    |--------------------------------------------------------------------------
    */

    public function withValidator($validator)
    {
        $validator->after(function ($validator) {

            /*
            |--------------------------------------------------------------------------
            | SPECIFIC TEACHER
            |--------------------------------------------------------------------------
            */

            if (
                $this->receiver_type == 'SpecificTeacher'
                &&
                empty($this->receiver_id)
            ) {

                $validator->errors()->add(
                    'receiver_id',
                    'Please select a teacher.'
                );
            }

            /*
            |--------------------------------------------------------------------------
            | LEAVE REQUEST
            |--------------------------------------------------------------------------
            */

            if ($this->receiver_type == 'LeaveRequest') {

                if (empty($this->requested_date)) {

                    $validator->errors()->add(
                        'requested_date',
                        'Requested date is required.'
                    );
                }

                if (empty($this->requested_status)) {

                    $validator->errors()->add(
                        'requested_status',
                        'Please select leave type.'
                    );
                }
            }

            /*
            |--------------------------------------------------------------------------
            | SCHOOL FEES PAYMENT
            |--------------------------------------------------------------------------
            */

            if (
                $this->receiver_type == 'SchoolFeesPayment'
                &&
                !$this->hasFile('payment_img')
            ) {

                $validator->errors()->add(
                    'payment_img',
                    'Payment image is required.'
                );
            }

        });
    }
}