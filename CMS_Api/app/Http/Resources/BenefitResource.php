<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use App\Http\Resources\BaseResource;

class BenefitResource extends BaseResource
{
    public function toArray(Request $request): array
    {
        $lng = $request->query('lng');

        $title = $this->title ?? [];
        $description = $this->description ?? [];

        $base = [
            'id' => $this->id,
            'icon_path_url' => $this->fileUrl($this->icon_path_url),
        ] ;

        if ($lng) {
            $base['title'] = match ($lng) {
                'my' => $title['my'] ?? $title['en'] ?? null,
                'ch' => $title['ch'] ?? $title['en'] ?? null,
                default => $title['en'] ?? null,
            };

            $base['description'] = match ($lng) {
                'my' => $description['my'] ?? $description['en'] ?? null,
                'ch' => $description['ch'] ?? $description['en'] ?? null,
                default => $description['en'] ?? null,
            };

            return $base;
        }

        return array_merge($base, [
            'title_en' => $title['en'] ?? null,
            'title_my' => $title['my'] ?? null,
            'title_ch' => $title['ch'] ?? null,

            'description_en' => $description['en'] ?? null,
            'description_my' => $description['my'] ?? null,
            'description_ch' => $description['ch'] ?? null,
        ]+ $this->commonFields());
    }

    private function fileUrl($path)
    {
        return $path ? env('API_HOST_URL') . '/' . $path : null;
    }
}