<?php

namespace App\Http\Resources;

use App\Http\Resources\BaseResource;

class CategoryResource extends BaseResource
{
    public function toArray($request)
    {
        $lng = $request->query('lng');
        $short_description = $this->short_description ?? [];
        $base = [
            'id' => $this->id,
            'parent_id' => $this->parent_id,
            'slug' => $this->slug,
            'sort_order' => $this->sort_order,
            'show_more_label' => $this->show_more_label,
        ] ;

        if ($lng) {
            $base['name'] = match ($lng) {
                'my' => $this->name_my ?? $this->name_en ?? null,
                'ch' => $this->name_ch ?? $this->name_en ?? null,
                default => $this->name_en ?? null,
            };

            $base['short_description'] = match ($lng) {
                'my' => $short_description['my'] ?? $short_description['en'] ?? null,
                'ch' => $short_description['ch'] ?? $short_description['en'] ?? null,
                default => $short_description['en'] ?? null,
            };

            return $base;
        }

        return array_merge($base, [
            'name_en' => $this->name_en ?? null,
            'name_my' => $this->name_my ??  null,
            'name_ch' => $this->name_ch ??  null,
            'short_description' => $this->short_description,
            // 'short_description_en' => $short_description['en'] ?? null,
            // 'short_description_my' => $short_description['my'] ??  null,
            // 'short_description_ch' => $short_description['ch'] ??  null,
        ]+ $this->commonFields());
    }
}