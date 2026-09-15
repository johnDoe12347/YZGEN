<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use App\Http\Resources\BaseResource;

class UserResource extends BaseResource
{
    public function toArray($request)
    {
        return [
            'id' => $this->id,
            'department_id' => $this->department_id,
            'name' => $this->name,
            'email' => $this->email,
            'profile_path' => $this->profile_path,
            'is_system_user' => $this->is_system_user,
            'user_role'     => $this->role?->name ?? 'No Role',
        ] + $this->commonFields();
    }
}