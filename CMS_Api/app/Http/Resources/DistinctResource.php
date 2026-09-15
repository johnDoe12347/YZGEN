<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

class DistinctResource extends JsonResource
{
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'name_en' => $this->name_en,
            'name_my' => $this->name_my,

            'order_no' => $this->order_no,
            'is_delete' => $this->is_delete,

            'regions_state_id' => $this->regions_state_id,

            // relation
            'region_state' => $this->whenLoaded('regionState', function () {
                return [
                    'id' => $this->regionState->id,
                    'name_en' => $this->regionState->name_en ?? null,
                    'name_my' => $this->regionState->name_my ?? null,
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