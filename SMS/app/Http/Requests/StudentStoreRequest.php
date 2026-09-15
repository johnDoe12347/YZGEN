<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

class StudentStoreRequest extends FormRequest
{
    /**
     * Determine if the user is authorized to make this request.
     *
     * @return bool
     */
    public function authorize()
    {
        return auth()->user()->can('create users');
    }

    /**
     * Get the validation rules that apply to the request.
     *
     * @return array
     */
    public function rules()
    {
        return [
            'first_name'        => 'required|string',
            'last_name'         => 'required|string',
            'username'          => 'required|string|max:255|unique:users',
            'gender'            => 'required|string',
            'nationality'       => 'nullable|string',
            'phone'             => 'nullable|string',
            'address'           => 'required|string',
            'nrc'               => 'nullable|string',
            'school_registered_year' => 'required|string',
            'photo'             => 'nullable|file',
            'birthday'          => 'required|date_format:d/m/Y',
            'religion'          => 'nullable|string',
            'blood_type'        => 'nullable|string',
            'password'          => 'required|string|min:8',
            'student_height'    => 'nullable|string',
            'is_stay_hostel'    => 'required|boolean',
            'is_take_ferry'     => 'required|boolean',
            'distinct_id'      => 'nullable|string',
            'region_states_id'          => 'nullable|string',

            // Parents' information
            'father_name'       => 'required|string',
            'father_phone'      => 'required|string',
            'nrc_father'      => 'required|string',
            'mother_name'       => 'required|string',
            'mother_phone'      => 'required|string',
            'nrc_mother'      => 'required|string',
            'parent_address'    => 'nullable|string',
            'father_occupation' => 'nullable|string',
            'mother_occupation' => 'nullable|string',

            // Academic information
            'class_section'     => 'nullable',
            // 'section_id'        => 'nullable',
            'board_reg_no'      => 'string',
            'session_id'        => 'required',
            'id_card_number'    => 'required',
            'township_id' => 'required|exists:townships,id',
            'city_id' => 'nullable|exists:cities,id',
        ];
    }
}
