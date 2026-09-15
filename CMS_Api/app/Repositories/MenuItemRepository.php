<?php

namespace App\Repositories;
use App\Interfaces\IMenuItemRepository;
use App\Models\MenuItemModel;

class MenuItemRepository implements IMenuItemRepository
{
    public function getAll()
    {
        return MenuItemModel::where('is_delete', 0)->orderBy('sort_order', 'asc')->get();
    }

    public function dropdownMenuItem()
    {
        return MenuItemModel::where('is_delete',0)->select('id','menu_id','title_en')->get();
    }

    public function getById($id)
    {
        return MenuItemModel::where('id', $id)->where('is_delete', 0)->first();
    }

    public function create(array $data)
    {
        $menuItem = MenuItemModel::create($data);
        return $menuItem->fresh();
    }

    public function update($id, array $data)
    {
        $menuItem = MenuItemModel::where('id', $id)->where('is_delete', 0)->first();

        if (!$menuItem) {
            return null;
        }
        $menuItem->update($data);
        return $menuItem;
    }

    public function delete($id)
    {
        $menuItem = MenuItemModel::where('id', $id)->where('is_delete', 0)->first();
        if(!$menuItem){
            return[
                'success' => false,
                'message' => 'Menu Item not found.'
            ];
        }

        if($menuItem->jobCareers()->where('is_delete', 0)->exists()){
            return [
                'success' => false,
                'message' => 'Cannot delete this Menu Item because it is referenced by Job Careers.'
            ];
        }

        if($menuItem->pages()->where('is_delete', 0)->exists()){
            return [
                'success' => false,
                'message' => 'Cannot delete this Menu Item because it is referenced by pages.'
            ];
        }

        if($menuItem->posts()->where('is_delete', 0)->exists()){
            return [
                'success' => false,
                'message' => 'Cannot delete this Menu Item because it is referenced by posts.'
            ];
        }

        if($menuItem->document()->where('is_delete', 0)->exists()){
            return [
                'success' => false,
                'message' => 'Cannot delete this Menu Item because it is referenced by document.'
            ];
        }

        MenuItemModel::where('sort_order', $menuItem->sort_order)->where('is_delete',1)->forceDelete();
        
            $menuItem->is_delete = true;
            $menuItem->deleted_at = now();
            $menuItem->save();
       
        return [
                'success' => true,
                'message' => 'Menu Item deleted successfully.'
            ];
    }

    public function getMenuItemByLng($lng)
    {
        $menuItems = MenuItemModel::where('is_delete', 0)->where('status','published')->orderBy('sort_order')->get();
        return $menuItems;
    }
    
}