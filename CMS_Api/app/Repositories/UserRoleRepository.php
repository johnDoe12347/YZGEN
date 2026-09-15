<?php

namespace App\Repositories;
use App\Models\UserRoleModel;
use App\Interfaces\IUserRoleRepository;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Auth;

class UserRoleRepository implements IUserRoleRepository
{
    public function getAll()
    {
        $currentUser = Auth::user();
        
        $query = UserRoleModel::with(['user', 'role', 'assignedBy'])
            ->where('is_delete', 0);

        if (!$currentUser || (int)$currentUser->is_system_user !== 1) {
            
            // Filter the results to only include roles assigned to non-system users
            $query->whereHas('user', function($q) {
                $q->where('is_system_user', '!=', 1)
                ->orWhereNull('is_system_user');
            });
        }

        return $query->get();
    }

    public function assignRoleToUser(array $data)
    {
        $exists = UserRoleModel::where('user_id', $data['user_id'])
            ->where('role_id', $data['role_id'])
            ->where('is_delete', 0)
            ->exists();

        if ($exists) {
            return [
                'success' => false,
                'message' => 'This user already has this role assigned.'
            ];
        }

        return UserRoleModel::create($data)->fresh();
    }

    public function removeRoleFromUser($id)
    {
        $userRole = UserRoleModel::where('id', $id)->where('is_delete', 0)->first();
        if($userRole){
            $userRole->is_delete=1;
            $userRole->deleted_at=now();
            $userRole->save();
            return true;
        }
        return false;
    }

    public function getUserRoles($id)
    {
        return UserRoleModel::where('id', $id)->where('is_delete', 0)->first();
    }

    public function updateUserRole($id, array $data)
    {
        $userRole = UserRoleModel::where('id', $id)->where('is_delete', 0)->first();

        if (!$userRole) {
            return null;
        }
        $userId = $data['user_id'] ?? $userRole->user_id;
        $roleId = $data['role_id'] ?? $userRole->role_id;

        $exists = UserRoleModel::where('user_id', $userId)
            ->where('role_id', $roleId)
            ->where('id', '!=', $id)
            ->where('is_delete', 0)
            ->exists();

        if ($exists) {
            return [
                'success' => false,
                'message' => 'This user already has this role assigned.'
            ];
        }

        $userRole->update($data);
        return $userRole->fresh();
    }

    public function menuPermissionRBAC(int $userId)
    {
        $rbacData = DB::table('user_roles as ur')
            ->leftJoin('permission_roles as pr', 'pr.role_id', '=', 'ur.role_id')
            ->join('menus as m', 'm.id', '=', 'pr.menu_id')
            ->join('users as u', 'u.id', '=', 'ur.user_id')
            ->select([
                'm.id as menu_id',
                'm.name_en as menu_label',
                'm.sort_order',
                'm.menu_route as menu_path',
                'm.menu_group as menu_group',

                'pr.enable_create',
                'pr.enable_read',
                'pr.enable_update',
                'pr.enable_delete',

                'u.id as user_id',
                'u.name as user_name',
                'ur.role_id',
            ])
            ->where('ur.user_id', $userId)
            ->where('m.is_left_menu', 1)
            ->where('pr.is_delete', 0)
            ->where('ur.is_delete', 0)
            ->where('m.is_delete', 0)
            ->orderBy('m.menu_group')
            ->orderBy('m.sort_order')
            ->get();
        return $rbacData;
    }
}