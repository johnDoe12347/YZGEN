<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use App\Http\Resources\BaseResource;

class MenuItemResource extends BaseResource
{
    public function toArray(Request $request): array
    {
        $lng = $request->query('lng');
        $other_name = $this->other_name ?? [];
        $base = [
            'id' => $this->id,
            'menu_id' => $this->menu_id, 
            'parent_id' => $this->parent_id,
            'route_url' => $this->route_url,
            'icon_class_name' =>$this->fileUrl($this->icon_class_name),
            'sort_order' => $this->sort_order,
            'status' => $this->status,
            'is_show_on_home' => $this->is_show_on_home,
            'template_no' => $this->template_no,
            'is_show_on_footer' => $this->is_show_on_footer,
            'footer_sort_order' => $this->footer_sort_order,
        ] ;

        if ($lng) {
            $base['title'] = match ($lng) {
                'my' => $this->title_my ?? $this->title_en ?? null,
                'ch' => $this->title_ch ?? $this->title_en ?? null,
                default => $this->title_en ?? null,
            };

            $base['menu_item_group'] = match ($lng) {
                'my' => $this->menu_item_group_my ?? $this->menu_item_group_en ?? null,
                'ch' => $this->menu_item_group_ch ?? $this->menu_item_group_en ?? null,
                default => $this->menu_item_group_en ?? null,
            };

            $base['menu'] = [
                'id' => $this->menu->id,
                'name' => match ($lng) {
                    'my' => $this->menu->name_my ?? $this->menu->name_en ?? null,
                    'ch' => $this->menu->name_ch ?? $this->menu->name_en ?? null,
                    default => $this->menu->name_en ?? null,
                },
            ];

            $base['other_name'] = match ($lng) {
                'my' => $other_name['my'] ?? $other_name['en'] ?? null,
                'ch' => $other_name['ch'] ?? $other_name['en'] ?? null,
                default => $other_name['en'] ?? null,
            };

            return $base;
        }

        return array_merge($base, [
            'other_name' => $this->other_name,
            'title_en' => $this->title_en ?? null,
            'title_my' => $this->title_my ??  null,
            'title_ch' => $this->title_ch ??  null,

            'menu_item_group_en' => $this->menu_item_group_en ?? null,
            'menu_item_group_my' => $this->menu_item_group_my ?? null,
            'menu_item_group_ch' => $this->menu_item_group_ch ?? null,

            'menu' => [
                    'id' => $this->menu->id,
                    'name_en' => $this->menu->name_en ?? null,
                    'name_my' => $this->menu->name_my ?? null,
                    'name_ch' => $this->menu->name_ch ?? null,
            ],
        ]+ $this->commonFields());
    }
    private function fileUrl($path)
    {
        return $path ? env('API_HOST_URL') . '/' . $path : null;
    }
}