<?php

namespace App\Models;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use App\Models\BaseModel;

class MenuRoleModel extends BaseModel
{
    use HasFactory;

    protected $table = 'menus_roles';

    protected $fillable = [
        'menu_id',
        'role_id'
    ];

    /**
     * Menu Relationship
     */
    public function menu()
    {
        return $this->belongsTo(MenuModel::class, 'menu_id', 'id');
    }

    /**
     * Role Relationship
     */
    public function role()
    {
        return $this->belongsTo(RoleModel::class, 'role_id', 'id');
    }
}