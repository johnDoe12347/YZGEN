<?php

namespace App\Http\Resources;

use App\Http\Resources\BaseResource;

class DocumentResource extends BaseResource
{
    public function toArray($request)
    {
         $lng = $request->query('lng');
        $base =[
            'id'    =>$this->id,
            'department_id' =>$this->department_id,
            'category_id' =>$this->category_id,
            'menu_id' => $this->menu_id,
            'menu_item_id' => $this->menu_item_id,
            'file_path'=>$this->fileUrl($this->file_path) ?? null,
            'featured_mobile_image'=>$this->fileUrl($this->featured_mobile_image) ?? null,
            'featured_desktop_image'=>$this->fileUrl($this->featured_desktop_image) ?? null,
            'file_size'=>$this->file_size,
            'posted_year'=>$this->posted_year,
            'status' =>$this->status,
        ] ;


        if($lng) {
            $base['title'] = match ($lng) {
                'my' => $this->title_my ?? $this->title_en ?? null,
                'ch' => $this->title_ch ?? $this->title_en ?? null,
                default => $this->title_en ?? null,
            };

            $base['content'] = match ($lng) {
                'my' => $this->content_my ?? $this->content_en ?? null,
                'ch' => $this->content_ch ?? $this->content_en ?? null,
                default => $this->content_en ?? null,
            };

            $base['departmentname'] = match ($lng) {
                'my' => $this->department ? $this->department->name_my : null,
                'ch' => $this->department ? $this->department->name_en : null,
                default => $this->department ? $this->department->name_en : null
            };

            $base['categoryname'] = match ($lng) {
                'my' => $this->category ? $this->category->name_my : null,
                'ch' => $this->category ? $this->category->name_ch : null,
                default => $this->category ? $this->category->name_en : null
            };

            if($this->menu){
                $base['menu'] = [
                    'id' => $this->menu->id,
                    'name' => match ($lng) {
                        'my' => $this->menu->name_my ?? $this->menu->name_en ?? null,
                        'ch' => $this->menu->name_ch ?? $this->menu->name_en ?? null,
                        default => $this->menu->name_en ?? null
                    },
                ];
            }
            
            if($this->menuItem){
                    $base['menu_item'] = [
                    'id' => $this->menuItem->id,
                    'title' => match ($lng) {
                        'my' => $this->menuItem->title_my ?? $this->menuItem->title_en ?? null,
                        'ch' => $this->menuItem->title_ch ?? $this->menuItem->title_en ?? null,
                        default => $this->menuItem->title_en ?? null
                    },
                    'menu_item_group' => match ($lng) {
                        'my' => $this->menuItem->menu_item_group_my ?? $this->menuItem->menu_item_group_en ?? null,
                        'ch' => $this->menuItem->menu_item_group_ch ?? $this->menuItem->menu_item_group_en ?? null,
                        default => $this->menuItem->menu_item_group_en ?? null
                    },
                ];
            }

            return $base;
        }

        $menus = null;
        $menuItems = null;

        if ($this->menu) {
            $menus = [
                'id' => $this->menu->id,
                'name_en' => $this->menu->name_en ?? null,
                'name_my' => $this->menu->name_my ?? $this->menu->name_en ?? null,
                'name_ch' => $this->menu->name_ch ?? $this->menu->name_en ?? null,
            ];
        }

        if ($this->menuItem) {
            $menuItems = [
                'id' => $this->menuItem->id,
                'title_en' => $this->menuItem->title_en ?? null,
                'title_my' => $this->menuItem->title_my ?? $this->menuItem->title_en ?? null,
                'title_ch' => $this->menuItem->title_ch ?? $this->menuItem->title_en ?? null,
                'menu_item_group_en' => $this->menuItem->menu_item_group_en ?? null,
                'menu_item_group_my' => $this->menuItem->menu_item_group_my ?? $this->menuItem->menu_item_group_en ?? null,
                'menu_item_group_ch' => $this->menuItem->menu_item_group_ch ?? $this->menuItem->menu_item_group_en ?? null,
            ];
        }

         return array_merge($base, [
            'title_en' => $this->title_en ?? null,
            'title_my' => $this->title_my ?? null,
            'title_ch' => $this->title_ch ?? null,
            'content_en' => $this->content_en ?? null,
            'content_my' => $this->content_my ?? null,
            'content_ch' => $this->content_ch ?? null,
            'departmentname_en' =>$this->department ?? null,
            'departmentname_my' =>$this->department ?? null,
            'departmentname_ch' =>$this->department ?? null,
            'categoryname_en' =>$this->category ?? null,
            'categoryname_my' =>$this->category ?? null,
            'categoryname_ch' =>$this->category ?? null,
            'menu' =>$menus, 
            'menu_item' =>$menuItems,

         ]+ $this->commonFields());

    }

    private function fileUrl($path)
    {
        return $path ? env('API_HOST_URL') . '/' . $path : null;
    }
}