<?php

namespace App\Models;
use App\Models\BaseModel;
use Illuminate\Database\Eloquent\Factories\HasFactory;

class RoleModel extends BaseModel
{
    protected $table = 'roles';
    use HasFactory;
    protected $fillable = [
        'name',
        'guard_name',
        'is_system_role'
    ];

    public function userRoles()
    {
        return $this->hasMany(UserRoleModel::class, 'role_id', 'id');
    }

    public function menuRoles()
    {
        return $this->hasMany(MenuRoleModel::class, 'role_id', 'id');
    }

    public function permissionRoles()
    {
        return $this->hasMany(PermissionRoleModel::class, 'role_id', 'id');
    }
}