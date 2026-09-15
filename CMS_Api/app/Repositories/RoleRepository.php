<?php

namespace App\Repositories;
use App\Models\RoleModel;
use App\Interfaces\IRoleRepository;
use Illuminate\Support\Facades\Auth;

class RoleRepository implements IRoleRepository
{
    public function getAll()
    {
        $currentUser = Auth::user();
        $query = RoleModel::where('is_delete', 0);

        // If the user is NOT a system admin, exclude the role named 'SysAdmin'
        if (!$currentUser || (int)$currentUser->is_system_user !== 1) {
            $query->where('name', '!=', 'SysAdmin');
        }

        return $query->get();
    }

    public function getById($id)
    {
        return RoleModel::where('id',$id)->where('is_delete',0)->first();
    }

    public function dropdownRole()
    {
        return RoleModel::where('is_delete',0)->select('id','name','is_system_role')->get();
    }

    public function create(array $data)
    {
        $role= RoleModel::create($data);
        return $role->fresh();
    }

    public function update($id,array $data)
    {
        $role= RoleModel::where('id',$id)->where('is_delete',0)->first();
        if($role){
            $role->update($data);
            return $role;
        }
        return null;
    }

    public function delete($id)
    {
        $role = RoleModel::where('id', $id)
            ->where('is_delete', 0)
            ->first();

        if (!$role) {
            return [
                'success' => false,
                'message' => 'Role not found.'
            ];
        }

        if ($role->userRoles()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete this Role because it is referenced by User Roles.'
            ];
        }

        if ($role->menuRoles()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete this Role because it is referenced by Menu Roles.'
            ];
        }

        if ($role->permissionRoles()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete this Role because it is referenced by Permission Roles.'
            ];
        }

        RoleModel::where('is_delete', 1)
            ->where(function ($query) use ($role) {

                $query->where('name', $role->name);
            })
            ->forceDelete();

        $role->is_delete = 1;
        $role->deleted_at = now();
        $role->save();

        return [
            'success' => true,
            'message' => 'Role deleted successfully.'
        ];
    }
}