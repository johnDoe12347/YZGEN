<?php

namespace App\Repositories;
use App\Models\MenuRoleModel;
use App\Interfaces\IMenuRoleRepository;

class MenuRoleRepository implements IMenuRoleRepository
{
    public function getAll()
    {
        return MenuRoleModel::with(['menu', 'role'])->where('is_delete', 0)->get();
    }

    public function getById($id)
    {
        return MenuRoleModel::with(['menu', 'role']) ->where('id', $id)->where('is_delete', 0)->first();
    }

    public function create(array $data)
    {
        return MenuRoleModel::create($data)->fresh();
    }

    public function update($id, array $data)
    {
        $menuRole = MenuRoleModel::where('id', $id)->where('is_delete', 0)->first();

        if (!$menuRole) {
            return false;
        }
        $menuRole->update($data);

        return $menuRole;
    }

    public function delete($id)
    {
        $menuRole = MenuRoleModel::where('id', $id)->where('is_delete', 0)->first();
        
        if($menuRole){
            $menuRole->is_delete = true;
            $menuRole->deleted_at = now();
            $menuRole->save();
             return true;
        }
        return false;
    }

}