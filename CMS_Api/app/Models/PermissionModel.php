<?php

namespace App\Models;
use App\Models\BaseModel;
use Illuminate\Database\Eloquent\Factories\HasFactory;

class PermissionModel extends BaseModel
{
    use HasFactory;
    protected $table = 'permissions';
    protected $fillable = [
        'name',
        'slug',
        'menu_id'
    ];
    
    public function psermissionRole()
    {
        return $this->hasMany(PermissionRoleModel::class,'permission_id','id');
    }

    public function menu()
    {
        return $this->belongsTo(MenuModel::class,'menu_id');
    }
}