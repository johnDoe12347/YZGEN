<?php

namespace App\Repositories;
use App\Interfaces\IPermissionRepository;
use App\Models\PermissionModel;

class PermissionRepository implements IPermissionRepository
{
    public function getAll()
    {
        return PermissionModel::where('is_delete', 0)->get();
    }

    public function getById($id)
    {
        return PermissionModel::where('is_delete', 0)->findOrFail($id);
    }

    public function dropdownPermission()
    {
        return PermissionModel::where('is_delete',0)->select('id','name')->get();
    }

    public function create(array $data)
    {
        return PermissionModel::create($data)->fresh();
    }

    public function update($id, array $data)
    {
        $permission = PermissionModel::where('is_delete', 0)->findOrFail($id);
        if(!$permission) {
            return false;
        }
        $permission->update($data);
        return $permission;
    }

    public function delete($id)
    {
        $permission = PermissionModel::where('is_delete', 0)->findOrFail($id);
        if (!$permission) {
            return [
                'success' => false,
                'message' => 'Permission not found.'
            ];
        }
       
        if ($permission->psermissionRole()->where('is_delete', 0)->exists()) {
            return [
                'success' => false,
                'message' => 'Cannot delete this Permission because it is referenced by Permission Role.'
            ];
        }

        PermissionModel::where('is_delete', 1)
            ->where(function ($query) use ($permission) {
                $query->where('slug', $permission->slug);
            })
            ->forceDelete();

        $permission->is_delete = 1;
        $permission->deleted_at = now();
        $permission->save();
        
        return [
            'success' => true,
            'message' => 'Permission deleted successfully.'
        ];
    }
    
}