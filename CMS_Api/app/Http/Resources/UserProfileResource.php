<?php

namespace App\Http\Resources;

use Illuminate\Http\Resources\Json\JsonResource;

class UserProfileResource extends JsonResource
{
    public function toArray($request)
    {
        return [
            'id' => $this["id"],
            'department_id' => $this["department_id"],
            'name' => $this["name"],
            'email' => $this["email"],
            'profile_path' => $this["profile_path"],
            'role' => $this["role"],
            'updated_at' =>$this["updated_at"],
            'created_at' => $this["created_at"],
        ];
    }
}