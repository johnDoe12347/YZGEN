<?php

namespace App\Models;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use App\Models\BaseModel;

class UserRoleModel extends BaseModel
{
    protected $table ='user_roles';

    use HasFactory;

    protected $fillable = [
        'user_id',
        'role_id',
        'assigned_by',
    ];

    public function role()
    {
        return $this->belongsTo(RoleModel::class, 'role_id', 'id');
    }

    public function user()
    {
        return $this->belongsTo(UserModel::class, 'user_id', 'id');
    }

    public function assignedBy()
    {
        return $this->belongsTo(UserModel::class, 'assigned_by', 'id');
    }
}