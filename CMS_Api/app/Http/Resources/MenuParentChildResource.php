<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use App\Http\Resources\BaseResource;

class MenuParentChildResource extends BaseResource
{
    public function toArray(Request $request): array
    {
        $lng = $request->query('lng');
        $base = [
            'id' => $this->id,
            'slug' => $this->slug,
            'menu_route' => $this->menu_route,
            'icon_class_name' => $this->icon_class_name,
            'route_parameter' => $this->route_parameter,
            'sort_order' => $this->sort_order,
        ];

        if ($lng) {
            $base['name'] = match ($lng) {
                'my' => $this->name_my ?? $this->name_en ?? null,
                'ch' => $this->name_ch ?? $this->name_en ?? null,
                default => $this->name_en ?? null
            };
        } else {
            $base = array_merge($base, [
                'other_name' => $this->other_name,
                'name_en' => $this->name_en ?? null,
                'name_my' => $this->name_my ??  null,
                'name_ch' => $this->name_ch ??  null,
            ] + $this->commonFields());
        }

        // $base['menu_items'] = MenuItemResource::collection($this->whenLoaded('menuItems'));
        $base['menu_items'] = $this->whenLoaded('menuItems', function () use ($lng) {
            return $this->menuItems->map(function ($item) use ($lng) {
                return [
                    'id' => $item->id,
                    'parent_id' => $item->parent_id,
                    'route_url' => $item->route_url,
                    'icon_class_name' => $item->icon_class_name,
                    'sort_order' => $item->sort_order,
                    'is_show_on_home' => $item->is_show_on_home,
                    'template_no' => $item->template_no,
                    'title' => match ($lng) {
                        'my' => $item->title_my ?? $item->title_en,
                        'ch' => $item->title_ch ?? $item->title_en,
                        default => $item->title_en,
                    },
                    'menu_item_group' => match ($lng) {
                        'my' => $item->menu_item_group_my ?? $item->menu_item_group_en,
                        'ch' => $item->menu_item_group_ch ?? $item->menu_item_group_en,
                        default => $item->menu_item_group_en,
                    }
                ];
            });
        });
        $base['job_careers'] = $this->whenLoaded('jobCareers', function () use ($lng) {
            return $this->jobCareers->map(function ($job) use ($lng) {
                return [
                    'id' => $job->id,
                    'categories' => match ($lng) {
                        'my' => $job->category->name_my ?? $job->category->name_en ?? null,
                        'ch' => $job->category->name_ch ?? $job->category->name_en ?? null,
                        default => $job->category->name_en ?? null,
                    },
                    'job_title' => match ($lng) {
                        'my' => $job->job_title_my ?? $job->job_title_en,
                        default => $job->job_title_en,
                    },
                    'salary_range' => match ($lng) {
                        'my' => $job->salary_status_my ?? $job->salary_status_en,
                        default => $job->salary_status_en,
                    },
                    'job_type' => $job->job_type,
                    'job_position' => $job->job_position,
                    'valid_from' => $job->valid_from,
                    'valid_to' => $job->valid_to,
                    'branch' => $job->branch ? [
                        'name' => match ($lng) {
                            'my' => $job->branch->name_my ?? $job->branch->name_en,
                            default => $job->branch->name_en,
                        },
                        'city' => $job->branch->city ? ($lng === 'my' ? $job->branch->city->name_my : $job->branch->city->name_en) : null
                    ] : null,
                ];
            });
        });

        $base['page'] = $this->whenLoaded('pages', function () use ($lng) {
            $page = $this->pages->first();
            if (!$page) {
                return null;
            }
            return [
                'id' => $page->id,
                'menu_id' => $page->menu_id,
                'menu_item_id' => $page->menu_item_id,
                'category_id' => $page->category_id,
                'slug' => $page->slug,            
                'template_no' => $page->template_no,              
                'bg_color' => $page->bg_color,
                'featured_mobile_image_left' =>$this->fileUrl($page->featured_mobile_image_left),
                'featured_mobile_image_right' =>$this->fileUrl($page->featured_mobile_image_right),
                'featured_desktop_image_left' =>$this->fileUrl($page->featured_desktop_image_left),
                'featured_desktop_image_right' =>$this->fileUrl($page->featured_desktop_image_right),
                'title' => match ($lng) {
                    'my' => $page->title_my ?? $page->title_en,
                    'ch' => $page->title_ch ?? $page->title_en,
                    default => $page->title_en,
                },
                'content' => match ($lng) {
                    'my' => $page->content_my ?? $page->content_en,
                    'ch' => $page->content_ch ?? $page->content_en,
                    default => $page->content_en,
                },
                'short_description' => match ($lng) {
                    'my' => $page->short_description_my ?? $page->short_description_en,
                    'ch' => $page->short_description_ch ?? $page->short_description_en,
                    default => $page->short_description_en,
                },
            ];
        });
        return $base;
    }

    private function fileUrl($path)
    {
        return $path ? env('API_HOST_URL') . '/' . $path : null;
    }
}