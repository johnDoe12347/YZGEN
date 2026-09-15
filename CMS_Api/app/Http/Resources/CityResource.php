<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

class CityResource extends JsonResource
{
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,

            'name_en' => $this->name_en,
            'name_my' => $this->name_my,
            'name_ch' => $this->name_ch,
            'code' => $this->code,
            'township_id' => $this->township_id,
            'is_delete' => $this->is_delete,

            'township' => $this->whenLoaded('township', function () {
                return [
                    'id' => $this->township->id,
                    'name_en' => $this->township->name_en ?? null,
                    'name_my' => $this->township->name_my ?? null,
                    'name_ch' => $this->township->name_ch ?? null,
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