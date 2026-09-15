<?php

namespace App\Http\Resources;

use App\Http\Resources\BaseResource;

class JobCareerResource extends BaseResource
{
    public function toArray($request)
    { 
        $lng = $request->query('lng');
        $base = [
            'id' => $this->id,
            'category_id' => $this->category_id,
            'menu_id' => $this->menu_id,
            'menu_item_id' => $this->menu_item_id,
            'department_id' => $this->department_id,
            'branch_id' => $this->branch_id,
            'job_type' => $this->job_type,
            'status' => $this->status,
            'valid_from' => $this->valid_from,
            'valid_to' => $this->valid_to,
            'job_position' => $this->job_position,
        ] ;



        if($lng) {
            $base['job_title'] = match ($lng) {
                'my' => $this->job_title_my ?? $this->job_title_en,
                'ch' => $this->job_title_en,
                default => $this->job_title_en,
            };

            $base['job_description'] = match ($lng) {
                'my' => $this->job_description_my ?? $this->job_description_en,
                'ch' => $this->job_description_en,
                default => $this->job_description_en,
            };

            $base['required_skills'] = match ($lng) {
                'my' => $this->required_skills_my ?? $this->required_skills_en,
                'ch' => $this->required_skills_en,
                default => $this->required_skills_en,
            };

            $base['job_requirement'] = match ($lng) {
                'my' => $this->job_requirement_my ?? $this->job_requirement_en,
                'ch' => $this->job_requirement_en,
                default => $this->job_requirement_en,
            };

            $base['salary_status'] = match ($lng) {
                'my' => $this->salary_status_my ?? $this->salary_status_en,
                'ch' => $this->salary_status_en,
                default => $this->salary_status_en,
            };

            if($this->menu){
                $base['menu'] = [
                    'name' => match ($lng) {
                        'my' => $this->menu->name_my ?? $this->menu->name_en ?? null,
                        'ch' => $this->menu->name_ch ?? $this->menu->name_en ?? null,
                        default => $this->menu->name_en ?? null,
                    },
                ];
            }

            if($this->menuItem){
                    $base['menu_item'] = [
                    'title' => match ($lng) {
                        'my' => $this->menuItem->title_my ?? $this->menuItem->title_en ?? null,
                        'ch' => $this->menuItem->title_ch ?? $this->menuItem->title_en ?? null,
                        default => $this->menuItem->title_en ?? null,
                    },
                    'menu_item_group' => match ($lng) {
                        'my' => $this->menuItem->menu_item_group_my ?? $this->menuItem->menu_item_group_en ?? null,
                        'ch' => $this->menuItem->menu_item_group_ch ?? $this->menuItem->menu_item_group_en ?? null,
                        default => $this->menuItem->menu_item_group_en ?? null,
                    },
                ];
            }
            if($this->category){
                $base['category'] = [
                    'name' => match ($lng) {
                        'my' => $this->category->name_my ?? $this->category->name_en ?? null,
                        'ch' => $this->category->name_ch ?? $this->category->name_en ?? null,
                        default => $this->category->name_en ?? null,
                    },
                ];
            }

            if($this->department){
                $base['department'] = [
                    'name' => match ($lng) {
                        'my' => $this->department->name_my ?? $this->department->name_en ?? null,
                        'ch' => $this->department->name_en ?? null,
                        default => $this->department->name_en ?? null,
                    },
                ];
            }

            if($this->branch){
                $base['branch'] = [
                    'name' => match ($lng) {
                        'my' => $this->branch->name_my ?? $this->branch->name_en ?? null,
                        'ch' => $this->branch->name_ch ?? $this->branch->name_en ?? null,
                        default => $this->branch->name_en ?? null,
                    },
                    'city_id' => $this->branch->city_id,
                    'city' => $this->branch->city ? [
                        'name' => match ($lng) {
                            'my' => $this->branch->city->name_my ?? $this->branch->city->name_en ?? null,
                            'ch' => $this->branch->city->name_ch ?? $this->branch->city->name_en ?? null,
                            default => $this->branch->city->name_en ?? null,
                        },
                    ] : null,
                ];
            }

            $base['benefits'] = $this->benefits ? $this->benefits->map(function($benefit) use ($lng) {
                return [
                    'id' => $benefit->id,
                    'title' => match ($lng) {
                        'my' => $benefit->title['my'] ?? $benefit->title['en'] ?? null,
                        default => $benefit->title['en'] ?? null,
                    },
                    'description' => match ($lng) {
                        'my' => $benefit->description['my'] ?? $benefit->description['en'] ?? null,
                        default => $benefit->description['en'] ?? null,
                    },
                    'icon_path_url' => $benefit->icon_path_url ? $this->fileUrl($benefit->icon_path_url) : null,
                ];
            }) : [];

            return $base;
        }
    

        return array_merge($base, [
            'job_title_en' => $this->job_title_en,
            'job_title_my' => $this->job_title_my ?? null,
            'required_skills_en' => $this->required_skills_en,
            'required_skills_my' => $this->required_skills_my ?? null,
            'job_description_en' => $this->job_description_en,
            'job_description_my' => $this->job_description_my ?? null,
            'job_requirement_en' => $this->job_requirement_en,
            'job_requirement_my' => $this->job_requirement_my ?? null,
            'salary_status_en' => $this->salary_status_en,
            'salary_status_my' => $this->salary_status_my ?? null,
            'category' => $this->category ? [
                'name_en' => $this->category->name_en,
                'name_my' => $this->category->name_my ?? null,
                'name_ch' => $this->category->name_ch ?? null,
            ] : null,
            'menu' => $this->menu ? [
                'name_en' => $this->menu->name_en,
                'name_my' => $this->menu->name_my ?? null,
                'name_ch' => $this->menu->name_ch ?? null,
            ] : null,
            'menu_item' => $this->menuItem ? [
                'title_en' => $this->menuItem->title_en,
                'title_my' => $this->menuItem->title_my ?? null,
                'title_ch' => $this->menuItem->title_ch ?? null,
                'menu_item_group_en' => $this->menuItem->menu_item_group_en,
                'menu_item_group_my' => $this->menuItem->menu_item_group_my ?? null,
                'menu_item_group_ch' => $this->menuItem->menu_item_group_ch ?? null,
            ] : null,
            'department' => $this->department ? [
                'name_en' => $this->department->name_en,
                'name_my' => $this->department->name_my ?? null,
                'name_ch' => $this->department->name_ch ?? null,
            ] : null,
            'branch' => $this->branch ? [
                'name_en' => $this->branch->name_en,
                'name_my' => $this->branch->name_my ?? null,
                'name_ch' => $this->branch->name_ch ?? null,
                'city_id' => $this->branch->city_id,
                'city' => $this->branch->city ? [
                    'name_en' => $this->branch->city->name_en,
                    'name_my' => $this->branch->city->name_my ?? null,
                    'name_ch' => $this->branch->city->name_ch ?? null,
                ] : null,
            ] : null,
            'benefits' => $this->benefits ? $this->benefits->map(function($benefit) {
                return [
                    'id' => $benefit->id,
                    'title' => $benefit->title, 
                    'description' => $benefit->description,
                    'icon_path_url' => $benefit->icon_path_url ? $this->fileUrl($benefit->icon_path_url) : null,
                ];
            }) : [],

        ]+ $this->commonFields());
    }
    private function fileUrl($path)
    {
        return $path ? env('API_HOST_URL') . '/' . $path : null;
    }

}