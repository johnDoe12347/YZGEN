<?php

namespace App\Http\Resources;

use App\Http\Resources\BaseResource;

class MenuRoleResource extends BaseResource
{
    /**
     * Transform the resource into an array.
     *
     * @param  \Illuminate\Http\Request  $request
     * @return array
     */
    public function toArray($request)
    {
        $base = [
            'id' => $this->id,

            'menu_id' => $this->menu_id,
            'role_id' => $this->role_id,

            'is_delete' => $this->is_delete,
        ] + $this->commonFields();

        $base['menus'] = $this->menu ? [
            'id' => $this->menu->id,
            'title_en' => $this->menu->name_en ?? null,
            'title_my' => $this->menu->name_my ?? null,
            'title_ch' => $this->menu->name_ch ?? null,
        ] : null;

        $base['role'] = $this->role ? [
            'id' => $this->role->id,
            'name' => $this->role->name ?? null,
            'slug' => $this->role->slug ?? null,
        ] : null;

        return $base;
    }
}