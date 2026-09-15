<?php

namespace App\Http\Resources;

use App\Http\Resources\BaseResource;

class CategoryParentChildResource extends BaseResource
{
    public function toArray($request)
    {
        $lang = $request->query('lng');

        $base = [
            'id' => $this->id,
            'parent_id' => $this->parent_id,
            'slug' => $this->slug,
            'sort_order' => $this->sort_order
        ]+ $this->commonFields();

        if ($lang) {
            $base['name'] = match ($lang) {
                'my' => $this->name_my ?? $this->name_en ?? null,
                'ch' => $this->name_ch ?? $this->name_en ?? null,
                default => $this->name_en ?? null,
            };
        } else {
            $base['name_en'] = $this->name_en ?? null;
            $base['name_my'] = $this->name_my ?? null;
            $base['name_ch'] = $this->name_ch ?? null;
        }

        // only add child if exists
        if ($this->relationLoaded('child') && $this->child->isNotEmpty()) {
            $base['child'] = CategoryParentChildResource::collection($this->child);
        }

        return $base;
    }
}
