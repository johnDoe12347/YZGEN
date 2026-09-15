<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Menu extends Model
{
    protected $fillable = [
        'menu_name',
        'parent_id',
        'menu_order',
        'is_active'
    ];
    public function permissions()
        {
            return $this->hasMany(MenuPermission::class, 'menu_id', 'id');
        }
    public function children()
        {
            return $this->hasMany(Menu::class, 'parent_id')->orderBy('menu_order');
        }
    public function parent()
        {
            return $this->belongsTo(Menu::class, 'parent_id');
        }
    public function hasAccess($role)
        {
            return $this->permissions->contains('role_name', $role);
        }
}
