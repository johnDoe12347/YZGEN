<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use App\Http\Resources\BaseResource;

class FaqResource extends BaseResource
{
    public function toArray(Request $request): array
    {
        $lng = $request->query('lng');

        $question = $this->question ?? [];
        $answer = $this->answer ?? [];

        $base = [
            'id' => $this->id,
            'reference_url' =>$this->reference_url,
            'menu_item_id' => $this->menu_item_id,
            'menu_id' => $this->menu_id,
            'category_id' => $this->category_id,
        ] ;

        if ($lng) {
            $base['question'] = match ($lng) {
                'my' => $question['my'] ?? $question['en'] ?? null,
                'ch' => $question['ch'] ?? $question['en'] ?? null,
                default => $question['en'] ?? null,
            };

            $base['answer'] = match ($lng) {
                'my' => $answer['my'] ?? $answer['en'] ?? null,
                'ch' => $answer['ch'] ?? $answer['en'] ?? null,
                default => $answer['en'] ?? null,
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

            if($this->menu){
                $base['menu'] = [
                    'id' => $this->menu->id,
                    'name' => match ($lng) {
                        'my' => $this->menu->name_my ?? $this->menu->name_en ?? null,
                        'ch' => $this->menu->name_ch ?? $this->menu->name_en ?? null,
                        default => $this->menu->name_en ?? null
                    },
                ];
            }
            
            if($this->menuItem){
                    $base['menu_item'] = [
                    'id' => $this->menuItem->id,
                    'title' => match ($lng) {
                        'my' => $this->menuItem->title_my ?? $this->menuItem->title_en ?? null,
                        'ch' => $this->menuItem->title_ch ?? $this->menuItem->title_en ?? null,
                        default => $this->menuItem->title_en ?? null
                    },
                    'menu_item_group' => match ($lng) {
                        'my' => $this->menuItem->menu_item_group_my ?? $this->menuItem->menu_item_group_en ?? null,
                        'ch' => $this->menuItem->menu_item_group_ch ?? $this->menuItem->menu_item_group_en ?? null,
                        default => $this->menuItem->menu_item_group_en ?? null
                    },
                ];
            }
            return $base;
        }

        $categories = null;
        $menus = null;
        $menuItems = null;
        $pages = null;


        if ($this->category) {
            $categories = [
                'id' => $this->category->id,
                'name_en' => $this->category->name_en ?? null,
                'name_my' => $this->category->name_my ?? $this->category->name_en ?? null,
                'name_ch' => $this->category->name_ch ?? $this->category->name_en ?? null,
            ];
        }

        if ($this->menu) {
            $menus = [
                'id' => $this->menu->id,
                'name_en' => $this->menu->name_en ?? null,
                'name_my' => $this->menu->name_my ?? $this->menu->name_en ?? null,
                'name_ch' => $this->menu->name_ch ?? $this->menu->name_en ?? null,
            ];
        }

        if ($this->menuItem) {
            $menuItems = [
                'id' => $this->menuItem->id,
                'title_en' => $this->menuItem->title_en ?? null,
                'title_my' => $this->menuItem->title_my ?? $this->menuItem->title_en ?? null,
                'title_ch' => $this->menuItem->title_ch ?? $this->menuItem->title_en ?? null,
                'menu_item_group_en' => $this->menuItem->menu_item_group_en ?? null,
                'menu_item_group_my' => $this->menuItem->menu_item_group_my ?? $this->menuItem->menu_item_group_en ?? null,
                'menu_item_group_ch' => $this->menuItem->menu_item_group_ch ?? $this->menuItem->menu_item_group_en ?? null,
            ];
        }

        return array_merge($base, [
            'question' => $this->question,
            'answer' => $this->answer,
            'menu' =>$menus, 
            'menu_item' =>$menuItems,
            'category' => $categories
        ]+ $this->commonFields());
    }

}