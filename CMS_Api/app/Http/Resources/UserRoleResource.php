<?php

namespace App\Http\Resources;
use App\Http\Resources\BaseResource;
class UserRoleResource extends BaseResource
{
    /**
     * Transform the resource into an array.
     *
     * @param  \Illuminate\Http\Request  $request
     * @return array
     */
    public function toArray($request)
    {
        return [
            'id'     => $this->id,
            'user_id' => $this->user_id,
            'role_id' => $this->role_id,
            'assigned_by' => $this->assigned_by,
        ] + $this->commonFields();
    }
}