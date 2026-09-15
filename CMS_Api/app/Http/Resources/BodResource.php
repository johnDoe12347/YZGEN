<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use App\Http\Resources\BaseResource;

class BodResource extends BaseResource
{
    public function toArray(Request $request): array
    {
        $lng = $request->query('lng');

        $base = [
            'id' => $this->id,
            'profile_url' => $this->fileUrl($this->profile_url),
            'joined_at' => $this->joined_at,
        ] ;

        if ($lng) {
            
            $base['member_name'] = match ($lng) {
                'my' => $this->member_name['my'] ?? $this->member_name['en'] ?? null,
                'ch' => $this->member_name['ch'] ?? $this->member_name['en']?? null,
                default => $this->member_name['en'] ?? null,
            };
            $base['position'] = match ($lng) {
                'my' => $this->position['my'] ?? $this->position['en']?? null,
                'ch' => $this->position['ch'] ?? $this->position['en']?? null,
                default => $this->position['en']?? null,
            };
            $base['profile_details'] = match ($lng) {
                'my' => $this->profile_details['my'] ?? $this->profile_details['en']?? null,
                'ch' => $this->profile_details['ch'] ?? $this->profile_details['en']?? null,
                default => $this->profile_details['en']?? null,
            };
            $base['member_messages'] = match ($lng) {
                'my' => $this->member_messages['my'] ?? $this->member_messages['en']?? null,
                'ch' => $this->member_messages['ch'] ?? $this->member_messages['en']?? null,
                default => $this->member_messages['en']?? null,
            };
            if($this->category){
                $base['category'] = [
                    'id' => $this->category->id,
                    'name' => match ($lng) {
                        'my' => $this->category->name_my ?? $this->category->name_en ?? null,
                        'ch' => $this->category->name_ch ?? $this->category->name_en ?? null,
                        default => $this->category->name_en ?? null
                    },
                ];
            }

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

        $categories = null;
        $menus = null;
        $menuItems = null;
        $pages = null;

        if ($this->category) {
            $categories = [
                'id' => $this->category->id,
                'name_en' => $this->category->name_en ?? null,
                'name_my' => $this->category->name_my ?? $this->category->name_en ?? null,
                'name_ch' => $this->category->name_ch ?? $this->category->name_en ?? null,
            ];
        }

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
            'member_name' => $this->member_name,
            'position' => $this->position,
            'profile_details' => $this->profile_details,
            'member_messages' => $this->member_messages,
            'menu' =>$menus, 
            'menu_item' =>$menuItems,
            'category' => $categories
        ]+ $this->commonFields());
    }

     private function fileUrl($path)
    {
        return $path ? env('API_HOST_URL') . '/' . $path : null;
    }

}