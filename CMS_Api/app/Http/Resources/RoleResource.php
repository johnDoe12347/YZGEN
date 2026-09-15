<?php

namespace App\Http\Resources;

use App\Http\Resources\BaseResource;

class RoleResource extends BaseResource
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
            'id' => $this->id,
            'name' => $this->name,
            'guard_name' => $this->guard_name,
            'is_system_role'=>$this->is_system_role,
        ] + $this->commonFields();
    }
}