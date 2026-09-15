<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use App\Http\Resources\BaseResource;

class MenuResource extends BaseResource
{
    public function toArray(Request $request): array
    {
        $lng = $request->query('lng');
        $other_name = $this->other_name ?? [];
        $base =[
            'id' => $this->id,
            'slug' => $this->slug,
            'menu_route' => $this->menu_route,
            'icon_class_name' =>$this->fileUrl($this->icon_class_name),
            'status' => $this->status,
            'sort_order' => $this->sort_order,
            'is_left_menu' => $this->is_left_menu,
            'template_no' => $this->template_no,
            'is_show_on_footer' => $this->is_show_on_footer,
            'footer_sort_order' => $this->footer_sort_order,
        ] ;

        if ($lng) {
            $base['name'] = match ($lng) {
                'my' => $this->name_my ?? $this->name_en ?? null,
                'ch' => $this->name_ch ?? $this->name_en ?? null,
                default => $this->name_en ?? null
            };

            $base['other_name'] = match ($lng) {
                'my' => $other_name['my'] ?? $other_name['en'] ?? null,
                'ch' => $other_name['ch'] ?? $other_name['en'] ?? null,
                default => $other_name['en'] ?? null,
            };

            return $base;
        }

        return array_merge($base, [
            'other_name' => $this->other_name,
            'name_en' => $this->name_en ?? null,
            'name_my' => $this->name_my ??  null,
            'name_ch' => $this->name_ch ??  null
        ]+ $this->commonFields());
    }

    private function fileUrl($path)
    {
        return $path ? env('API_HOST_URL') . '/' . $path : null;
    }
}