<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use App\Http\Resources\BaseResource;

class PermissionResource extends BaseResource
{
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'name' => $this->name,
            'slug' => $this->slug,
            'menu_id' => $this->menu_id,
            'menu_name' => $this->menu->name_en,
        ] + $this->commonFields();
    }
}