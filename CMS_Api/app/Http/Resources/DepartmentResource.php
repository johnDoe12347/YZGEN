<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use App\Http\Resources\BaseResource;

class DepartmentResource extends BaseResource
{
    public function toArray(Request $request): array
    {
        $lng = $request->query('lng');
        
        $base = [
            'id' => $this->id,
            'code' => $this->code,
            'extension_phone' => $this->extension_phone,
            'email' => $this->email,
            'is_public_contact'=>$this->is_public_contact
        ] ;

        if($lng) {
            $base['name'] = match ($lng) {
                'my' => $this->name_my ?? $this->name_en ?? null,
                'ch' => $this->name_ch ?? $this->name_en ?? null,
                default => $this->name_en ?? null,
            };

            return $base;
        }

        return array_merge($base, [
            'name_en' => $this->name_en ?? null,
            'name_my' => $this->name_my ??  null,
            'name_ch' => $this->name_ch ??  null,
        ]+ $this->commonFields());
    }
}