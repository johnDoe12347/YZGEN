<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

class TownshipResource extends JsonResource
{
    /**
     * Transform the resource into an array.
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,

            'name_en' => $this->name_en,
            'name_my' => $this->name_my,
            'distinct_id' => $this->distinct_id,
            'is_delete' => $this->is_delete,

            'distinct' => $this->whenLoaded('distinct', function () {
                return [
                    'id' => $this->distinct->id,
                    'name_en' => $this->distinct->name_en ?? null,
                    'name_my' => $this->distinct->name_my ?? null,
                ];
            }),

            'created_at' => $this->created_at,
            'updated_at' => $this->updated_at,
            'deleted_at' => $this->deleted_at,
            'created_by' => $this->created_by,
            'updated_by' => $this->updated_by,
            'deleted_by' => $this->deleted_by,
        ];
    }
}