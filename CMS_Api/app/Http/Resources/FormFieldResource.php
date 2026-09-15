<?php

namespace App\Http\Resources;

use App\Http\Resources\BaseResource;

class FormFieldResource extends BaseResource
{
    public function toArray($request)
    {
        $lng = $request->query('lng');
        $field_label = $this->field_label ?? [];
        $field_placeholder = $this->field_placeholder ?? [];
        $field_hint = $this->field_hint ?? [];

        $base = [
            'id' => $this->id,
            'form_schema_id' => $this->form_schema_id,
            'field_key' => $this->field_key,
            'field_type' => $this->field_type,
            'field_section' => $this->field_section,
            'sort_order' => $this->sort_order,
            'is_required' => (bool) $this->is_required,
            'is_visible' => (bool) $this->is_visible,
            'is_searchable' => (bool) $this->is_searchable,
            'validation_rules' => $this->validation_rules,
            'field_options' => $this->field_options,
            'conditional_logic' => $this->conditional_logic,
            'default_value' => $this->default_value,
            'max_file_size_kb' => $this->max_file_size_kb,
            'allowed_extensions' => $this->allowed_extensions
        ];
        if($lng) {

            $base['field_label'] = match ($lng) {
                'my' => $field_label['my'] ?? $field_label['en'] ?? null,
                'ch' => $field_label['ch'] ?? $field_label['en'] ?? null,
                default => $field_label['en'] ?? null,
            };
            $base['field_placeholder'] = match ($lng) {
                'my' => $field_placeholder['my'] ?? $field_placeholder['en'] ?? null,
                'ch' => $field_placeholder['ch'] ?? $field_placeholder['en'] ?? null,
                default => $field_placeholder['en'] ?? null,
            };
            $base['field_hint'] = match ($lng) {
                'my' => $field_hint['my'] ?? $field_hint['en'] ?? null,
                'ch' => $field_hint['ch'] ?? $field_hint['en'] ?? null,
                default => $field_hint['en'] ?? null,
            };

            if($this->formschema){
                $base['form_schema'] = [
                    'id' => $this->formschema->id,
                    'form_title' => match ($lng) {
                        'my' => $this->formschema->form_title['my'] ?? $this->formschema->form_title['en'] ?? null,
                        'ch' => $this->formschema->form_title['ch'] ?? $this->formschema->form_title['en'] ?? null,
                        default => $this->formschema->form_title['en'] ?? null
                    },
                    'form_description' => match ($lng) {
                        'my' => $this->formschema->form_description['my'] ?? $this->formschema->form_description['en'] ?? null,
                        'ch' => $this->formschema->form_description['ch'] ?? $this->formschema->form_description['en'] ?? null,
                        default => $this->formschema->form_description['en'] ?? null
                    },
                    'success_msg' => match ($lng) {
                        'my' => $this->formschema->success_msg['my'] ?? $this->formschema->success_msg['en'] ?? null,
                        'ch' => $this->formschema->success_msg['ch'] ?? $this->formschema->success_msg['en'] ?? null,
                        default => $this->formschema->success_msg['en'] ?? null
                    },
                    'category' => $this->formSchema->category ? [
                        'id' => $this->formSchema->category->id,
                        'name' => match ($lng) {
                            'my' => $this->formSchema->category->name_my ?? $this->formSchema->category->name_en ?? null,
                            'ch' => $this->formSchema->category->name_ch ?? $this->formSchema->category->name_en ?? null,
                            default => $this->formSchema->category->name_en ?? null,
                        },
                    ] : null,

                    'page' => $this->formSchema->page ? [
                        'id' => $this->formSchema->page->id,
                        'title' => match ($lng) {
                            'my' => $this->formSchema->page->title_my ?? $this->formSchema->page->title_en ?? null,
                            'ch' => $this->formSchema->page->title_ch ?? $this->formSchema->page->title_en ?? null,
                            default => $this->formSchema->page->title_en ?? null,
                        },
                    ] : null,
                ];
            }
            return $base;
        }

        return array_merge($base, [
            'field_label' => $this->field_label,
            'field_placeholder' => $this->field_placeholder,
            'field_hint' => $this->field_hint,
        ]+ $this->commonFields());
    }
   
}