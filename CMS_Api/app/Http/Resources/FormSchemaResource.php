<?php

namespace App\Http\Resources;

use App\Http\Resources\BaseResource;

class FormSchemaResource extends BaseResource
{
    public function toArray($request)
    {
        $lng = $request->query('lng');
        $form_title = $this->form_title ?? [];
        $form_description = $this->form_description ?? [];
        $success_msg = $this->success_msg ?? [];
        $base = [
            'id' => $this->id,
            'product_type' => $this->product_type,
            'version' => $this->version,
            'is_required_login' => (bool) $this->is_required_login,
            'category_id' => $this->category_id,
            'page_id' => $this->page_id,
        ];

        if($lng) {

            $base['form_title'] = match ($lng) {
                'my' => $form_title['my'] ?? $form_title['en'] ?? null,
                'ch' => $form_title['ch'] ?? $form_title['en'] ?? null,
                default => $form_title['en'] ?? null,
            };

            $base['form_description'] = match ($lng) {
                'my' => $form_description['my'] ?? $form_description['en'] ?? null,
                'ch' => $form_description['ch'] ?? $form_description['en'] ?? null,
                default => $form_description['en'] ?? null,
            };

            $base['success_msg'] = match ($lng) {
                'my' => $success_msg['my'] ?? $success_msg['en'] ?? null,
                'ch' => $success_msg['ch'] ?? $success_msg['en'] ?? null,
                default => $success_msg['en'] ?? null,
            };

            if($this->category){
                $base['category'] = [
                    'id' => $this->category->id,
                    'name' => match ($lng) {
                        'my' => $this->category->name_my ?? $this->category->name_en ?? null,
                        'ch' => $this->category->name_ch ?? $this->category->name_en ?? null,
                        default => $this->category->name_en ?? null
                    },
                ];
            }

            if($this->page){
                $base['page'] = [
                    'id' => $this->page->id,
                    'name' => match ($lng) {
                        'my' => $this->page->title_my ?? $this->page->title_en ?? null,
                        'ch' => $this->page->title_ch ?? $this->page->title_en ?? null,
                        default => $this->page->title_en ?? null
                    },
                ];
            }
            return $base;
        }

        return array_merge($base, [
            'form_title' => $this->form_title,
            'form_description' => $this->form_description,
            'success_msg' => $this->success_msg,
        ]+ $this->commonFields());
    }
}