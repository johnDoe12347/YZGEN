<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use App\Http\Resources\BaseResource;

class MenuParentChildFooterResource extends BaseResource
{
    public function toArray(Request $request): array
    {
        $lng = $request->query('lng');
        $other_name = $this->other_name ?? [];
        $base = [
            'id' => $this->id,
            'slug' => $this->slug,
            'menu_route' => $this->menu_route,
            'icon_class_name' => $this->icon_class_name,
            'route_parameter' => $this->route_parameter,
            'sort_order' => $this->sort_order,
            'is_show_on_footer' => $this->is_show_on_footer,
            'footer_sort_order' => $this->footer_sort_order,
        ];

        if ($lng) {
            $base['name'] = match ($lng) {
                'my' => $this->name_my ?? $this->name_en ?? null,
                'ch' => $this->name_ch ?? $this->name_en ?? null,
                default => $this->name_en ?? null
            };
        } else {
            $base = array_merge($base, [
                'other_name' => $this->other_name,
                'name_en' => $this->name_en ?? null,
                'name_my' => $this->name_my ??  null,
                'name_ch' => $this->name_ch ??  null,
            ]+ $this->commonFields());
        }

        // $base['menu_items'] = MenuItemResource::collection($this->whenLoaded('menuItems'));
        $base['menu_items'] = $this->whenLoaded('menuItems', function () use ($lng) {
            return $this->menuItems->map(function ($item) use ($lng) {
                return [
                    'id' => $item->id,
                    'parent_id' => $item->parent_id,
                    'route_url' => $item->route_url,
                    'icon_class_name' => $this->fileUrl($item->icon_class_name),
                    'sort_order' => $item->sort_order,
                    'is_show_on_home' => $item->is_show_on_home,
                    'template_no' => $item->template_no,
                    'title' => match ($lng) {
                        'my' => $item->title_my ?? $item->title_en,
                        'ch' => $item->title_ch ?? $item->title_en,
                        default => $item->title_en,
                    },
                    'menu_item_group' => match ($lng) {
                        'my' => $item->menu_item_group_my ?? $item->menu_item_group_en,
                        'ch' => $item->menu_item_group_ch ?? $item->menu_item_group_en,
                        default => $item->menu_item_group_en,
                    },
                    'is_show_on_footer' => $item->is_show_on_footer,
                    'footer_sort_order' => $item->footer_sort_order,
                ];
            });
        });
            
        return $base;
    }

    private function fileUrl($path)
    {
        return $path ? env('API_HOST_URL') . '/' . $path : null;
    }
}