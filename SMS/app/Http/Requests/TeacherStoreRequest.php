<?php

namespace App\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

class TeacherStoreRequest extends FormRequest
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
            'first_name'    => 'required|string',
            'last_name'     => 'required|string',
            'username'         => 'required|string|max:255|unique:users',
            'gender'        => 'required|string',
            'nationality'   => 'required|string',
            'phone'         => 'required|string',
            'address'       => 'required|string',
            'education'     => 'required|string',
            'nrc'           => 'required|string',
            'photo'         => 'nullable|file',
            'password'      => 'required|string|min:8',
            'teacher_fees' => 'required|numeric',
            'teacher_level' => 'required|string',
            'city_id'       => 'nullable|exists:cities,id',
            'township_id'   => 'required|exists:townships,id',
            'distinct_id'   => 'required|string',
            'region_states_id' => 'required|string',
            'trc'           => 'nullable|string',
            'remarks'       => 'nullable|string',
            'role'          =>  'required|string',
            'joined_date'   => 'required|date_format:d/m/Y',
        ];
    }
}
