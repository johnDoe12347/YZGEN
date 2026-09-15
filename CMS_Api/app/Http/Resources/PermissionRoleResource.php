<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use App\Http\Resources\BaseResource;

class PermissionRoleResource extends BaseResource
{
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'role_id' => $this->role_id,
            'role_name'=>$this->role->name,
            'menu_id' => $this->menu_id,
            'menu_name' => $this->menu->name_en,
            'enable_create' => $this->enable_create,
            'enable_update' => $this->enable_update,
            'enable_delete' => $this->enable_delete,
            'enable_read'   => $this->enable_read,
        ]+ $this->commonFields();
    }
}