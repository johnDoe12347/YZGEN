<?php

namespace App\Models;
use App\Models\BaseModel;
use Illuminate\Database\Eloquent\Factories\HasFactory;

class PermissionRoleModel extends BaseModel
{
    use HasFactory;
    protected $table = 'permission_roles';
    protected $fillable = [
        'role_id',
        'menu_id',
        'enable_create',
        'enable_update',
        'enable_read',
        'enable_delete'
    ];
    public function role()
    {
        return $this->belongsTo(RoleModel::class, 'role_id', 'id');
    }
    public function permission()
    {
        return $this->belongsTo(PermissionModel::class, 'permission_id', 'id');
    }

     public function menu()
    {
        return $this->belongsTo(MenuModel::class, 'menu_id', 'id');
    }
}