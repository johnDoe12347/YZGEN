<?php

namespace App\Http\Resources;

use App\Http\Resources\BaseResource;

class BranchResource extends BaseResource
{
    public function toArray($request): array
    {
        $lng = $request->query('lng');
        $base = [
            'id' => $this->id,
            'department_id' => $this->department_id,
            'type' => $this->type,
            'city_id' => $this->city_id,          
            'township_id' => $this->township_id,          
            'region_state_id' => $this->region_state_id,
            'distinct_id' => $this->distinct_id,
            'phone_numbers' => $this->phone_numbers,
            'latitude' => $this->latitude,
            'longitude' => $this->longitude,
            'opening_hours' => $this->opening_hours,
            'status' => $this->status,
            'embed_map_src'=> $this->embed_map_src,
            'shared_map_url'=>$this->shared_map_url,
        ];

        if($lng) {
            if($this->department){
                $base['department'] = [
                    'id' => $this->department->id,
                    'email' => $this->department->email,
                    'code' => $this->department->code,
                    'extension_phone' => $this->department->extension_phone,
                    'name' => match ($lng) {
                        'my' => $this->department->name_my ?? $this->department->name_en ?? null,
                        'ch' => $this->department->name_ch ?? $this->department->name_en ?? null,
                        default => $this->department->name_en ?? null
                    },
                ];
            }

            $base['name'] = match ($lng) {
                'my' => $this->name_my,
                'ch' => $this->name_ch ?? $this->name_en,
                default => $this->name_en
            };

            $base['address'] = match ($lng) {
                'my' => $this->address_my,
                'ch' => $this->address_ch ?? $this->address_en,
                default => $this->address_en
            };
            
            $base['city_name'] = match ($lng) {
                'my' => $this->city ? $this->city->name_my : null,
                'ch' => $this->city ?  $this->city->name_en : null,
                default => $this->city ? $this->city->name_en : null
            };

            $base['township_name'] = match ($lng) {
                'my' => $this->township ? $this->township->name_my : null,
                'ch' => $this->township ?  $this->township->name_en : null,
                default => $this->township ? $this->township->name_en : null
            };

            $base['region_state_name'] = match ($lng) {
                'my' => $this->regionState ? $this->regionState->name_my : null,
                'ch' => $this->regionState ?  $this->regionState->name_en : null,
                default => $this->regionState ? $this->regionState->name_en : null
            };

            $base['distinct_name'] = match ($lng) {
                'my' => $this->distinct ? $this->distinct->name_my : null,
                'ch' => $this->distinct ?  $this->distinct->name_en : null,
                default => $this->distinct ? $this->distinct->name_en : null
            };

            return $base;
        }

        return array_merge($base, [
            'department_name_en' => $this->department ?? null,
            'department_name_my' => $this->department ?? null,
            'name_en' => $this->name_en,
            'name_my' => $this->name_my,
            'name_ch' => $this->name_ch,
            'address_en' => $this->address_en,
            'address_my' => $this->address_my,
            'address_ch' => $this->address_ch,
            'city_name_en' => $this->city ?? null,
            'city_name_my' => $this->city ?? null,
            'township_name_en' => $this->township ?? null,
            'township_name_my' => $this->township ?? null,
            'region_state_name_en' => $this->regionState ?? null,
            'region_state_name_my' => $this->regionState ?? null,
            'distinct_name_en' => $this->distinct ?? null,
            'distinct_name_my' => $this->distinct ?? null
        ]+ $this->commonFields());
    }
}