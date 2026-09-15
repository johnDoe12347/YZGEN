<?php

namespace App\Repositories;
use App\Interfaces\IPermissionRoleRepository;
use App\Models\PermissionRoleModel;
use Illuminate\Support\Facades\Auth;

class PermissionRoleRepository implements IPermissionRoleRepository
{
    public function getAll()
    {
        $currentUser = Auth::user();
        $query = PermissionRoleModel::with(['role', 'permission', 'menu'])
            ->where('is_delete', 0);

        // If there is no user OR they are not a system admin
        if (!$currentUser || (int)$currentUser->is_system_user !== 1) {
            $query->whereHas('role', function($q) {
                $q->where('name', '!=', 'SysAdmin');
            });
        }

        return $query->get();
    }

    public function getById($id)
    {
        $permission = PermissionRoleModel::where('id', $id)->where('is_delete', 0)->first();
    }

    public function create(array $data)
    {
        // Check if combination already exists
        $exists = PermissionRoleModel::where('role_id', $data['role_id'])
            ->where('menu_id', $data['menu_id'])
            ->where('is_delete', 0)
            ->exists();

        if ($exists) {
            return [
                'success' => false,
                'message' => 'This role already has permissions assigned for this menu.'
            ];
        }

        return PermissionRoleModel::create($data)->fresh();
    }

    public function update($id, array $data)
    {
        $permission = PermissionRoleModel::where('id', $id)->where('is_delete', 0)->first();
        if (!$permission) {
            return false;
        }

        // Check if another record (excluding current) has the same role and menu
        $exists = PermissionRoleModel::where('role_id', $data['role_id'])
            ->where('menu_id', $data['menu_id'])
            ->where('id', '!=', $id) // Exclude current record
            ->where('is_delete', 0)
            ->exists();

        if ($exists) {
            throw new \Exception("Another record already exists for this role and menu.");
        }

        $permission->update($data);
        return $permission;
    }

    public function delete($id)
    {
        $permission = PermissionRoleModel::where('id', $id)->where('is_delete', 0)->first();
        if(!$permission) {
            return false;
        }
        $permission->is_delete = 1;
        $permission->deleted_at = now();
        $permission->save();
        return $permission;
    }
    
}