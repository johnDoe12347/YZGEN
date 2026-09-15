<?php

namespace App\Http\Resources;
use App\Http\Resources\BaseResource;

class PageResource extends BaseResource
{
    public function toArray($request): array
    {

        $lng = $request->query('lng');
        $base = [
            'id' => $this->id,
            'menu_id' => $this->menu_id,
            'menu_item_id' => $this->menu_item_id,
            'category_id' => $this->category_id,
            'slug' => $this->slug,
            'route_url' => $this->route_url,
            'status' => $this->status,
            'is_show_on_home' => $this->is_show_on_home,
            'template_no' => $this->template_no,
            'loan_calculator_rules' => $this->loanCalculatorRules,
            'faq_id' => $this->faq_id,
            'bod_id' => $this->bod_id,
            'sort_order' => $this->sort_order,
            'is_replace_preview' => $this->is_replace_preview,
            'created_at' => $this->created_at,
            'bg_color'=>$this->bg_color
        ];

        $base['featured_mobile_image_left'] = $this->fileUrl($this->featured_mobile_image_left);
        $base['featured_mobile_image_right'] = $this->fileUrl($this->featured_mobile_image_right);
        $base['featured_desktop_image_left'] = $this->fileUrl($this->featured_desktop_image_left);
        $base['featured_desktop_image_right'] = $this->fileUrl($this->featured_desktop_image_right);
        $base['video_url'] = $this->fileUrl($this->video_url);
        $base['youtube_video_url'] =  $this->youtube_video_url;

        if ($lng) {
            $base['title'] = match ($lng) {
                'my' => $this->title_my ?? $this->title_en ?? null,
                'ch' => $this->title_ch ?? $this->title_en ?? null,
                default => $this->title_en ?? null
            };

            $base['content'] = match ($lng) {
                'my' => $this->content_my ?? $this->content_en ?? null,
                'ch' => $this->content_ch ?? $this->content_en ?? null,
                default => $this->content_en ?? null
            };

            $base['short_description'] = match ($lng) {
                'my' => $this->short_description_my ?? $this->short_description_en ?? null,
                'ch' => $this->short_description_ch ?? $this->short_description_en ?? null,
                default => $this->short_description_en ?? null
            };


            if($this->menu){
                $base['menu'] = [
                    'id' => $this->menu->id,
                    'template_no' => $this->menu->template_no,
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
                    'template_no' => $this->menuItem->template_no,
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

            if($this->category){
                $base['category'] = [
                    'id' => $this->category->id,
                    'name' => match ($lng) {
                        'my' => $this->category->name_my ?? $this->category->name_en ?? null,
                        'ch' => $this->category->name_ch ?? $this->category->name_en ?? null,
                        default => $this->category->name_en ?? null
                    },
                    'show_more_label' => $this->category->show_more_label,
                    'short_description' => match ($lng) {
                        'my' => $this->category->short_description['my'] ?? $this->category->short_description['en'] ?? null,
                        'ch' => $this->category->short_description['ch'] ?? $this->category->short_description['en'] ?? null,
                        default => $this->category->short_description['en'] ?? null
                    },
                ];
            }

           if ($this->banner) {
                $base['banners'] = $this->banner->map(function ($banner) use ($lng) {
                    return [
                        'id' => $banner->id,
                        'page_id' => $banner->page_id ?? null,
                        'name' => match ($lng) {
                            'my' => $banner->title_my ?? $banner->title_en ?? null,
                            'ch' => $banner->title_ch ?? $banner->title_en ?? null,
                            default => $banner->title_en ?? null
                        },
                        'image_desktop_url' => $this->fileUrl(match ($lng) {
                            'my' => $banner->image_desktop_url_my ?? $banner->image_desktop_url_en ?? null,
                            'ch' => $banner->image_desktop_url_ch ?? $banner->image_desktop_url_en ?? null,
                            default => $banner->image_desktop_url_en ?? null
                        }),
                        'image_mobile_url' => $this->fileUrl(match ($lng) {
                            'my' => $banner->image_mobile_url_my ?? $banner->image_mobile_url_en ?? null,
                            'ch' => $banner->image_mobile_url_ch ?? $banner->image_mobile_url_en ?? null,
                            default => $banner->image_mobile_url_en ?? null
                        }),
                        'content' => match ($lng) {
                            'my' => $banner->content_my ?? $banner->content_en ?? null,
                            'ch' => $banner->content_ch ?? $banner->content_en ?? null,
                            default => $banner->content_en ?? null
                        },
                        'is_show_on_home' => $banner->is_show_on_home,
                        'template_no' => $banner->template_no ?? 0,
                        'link_uri' => $banner->link_uri,
                        'short_description' => match ($lng) {
                            'my' => $banner->short_description_my ?? $banner->short_description_en ?? null,
                            'ch' => $banner->short_description_ch ?? $banner->short_description_en ?? null,
                            default => $banner->short_description_en ?? null
                        },
                    ];
                });
            }

            if ($this->faqs) {
                $base['faqs'] = $this->faqs->map(function ($faq) use ($lng) {
                    return [
                        'id' => $faq->id,
                        'question' => match ($lng) {
                            'my' => $faq->question['my'] ?? $faq->question['en'] ?? null,
                            'ch' => $faq->question['ch'] ?? $faq->question['en'] ?? null,
                            default => $faq->question['en'] ?? null
                        },
                        'answer' => match ($lng) {
                            'my' => $faq->answer['my'] ?? $faq->answer['en'] ?? null,
                            'ch' => $faq->answer['ch'] ?? $faq->answer['en'] ?? null,
                            default => $faq->answer['en'] ?? null
                        },
                        'category_id' => $faq->category_id ?? null,
                        'menu_id' => $faq->menu_id ?? null,
                        'menu_item_id' => $faq->menu_item_id ?? null,
                        'reference_url' => $faq->reference_url ?? null
                        
                    ];
                });
            }

            if($this->bods){
                $base['bods'] = $this->bods->map(function($bod) use ($lng) {
                    return[
                        'id' =>$bod->id,
                        'member_name' => match ($lng) {
                            'my' => $bod->member_name['my'] ?? $bod->member_name['en'] ?? null,
                            'ch' => $bod->member_name['ch'] ?? $bod->member_name['en'] ?? null,
                            default => $bod->member_name['en'] ?? null
                        },
                        'position' => match ($lng) {
                            'my' => $bod->position['my'] ?? $bod->position['en'] ?? null,
                            'ch' => $bod->position['ch'] ?? $bod->position['en'] ?? null,
                            default => $bod->position['en'] ?? null
                        },
                        'profile_details' => match ($lng) {
                            'my' => $bod->profile_details['my'] ?? $bod->profile_details['en'] ?? null,
                            'ch' => $bod->profile_details['ch'] ?? $bod->profile_details['en'] ?? null,
                            default => $bod->profile_details['en'] ?? null
                        },
                        'member_messages' => match ($lng) {
                            'my' => $bod->member_messages['my'] ?? $bod->member_messages['en'] ?? null,
                            'ch' => $bod->member_messages['ch'] ?? $bod->member_messages['en'] ?? null,
                            default => $bod->member_messages['en'] ?? null
                        },
                        'joined_at' => $bod->joined_at,
                        'category_id' => $bod->category_id,
                        'menu_id' => $bod->menu_id,
                        'menu_item_id' => $bod->menu_item_id,
                        'profile_url' => $this->fileUrl($bod->profile_url),
                    ];
                });
            }

             if($this->documents){
                $base['documents'] = $this->documents->map(function($document) use ($lng) {
                    return[
                        'id' =>$document->id,
                        'title' => match ($lng) {
                            'my' => $document->title_my ?? $document->title_en ?? null,
                            'ch' => $document->title_ch ?? $document->title_en ?? null,
                            default => $document->title_en ?? null
                        },
                        'content' => match ($lng) {
                            'my' => $document->content_my ?? $document->content_en ?? null,
                            'ch' => $document->content_ch ?? $document->content_en ?? null,
                            default => $document->content_en ?? null
                        },
                        'file_path' => $this->fileUrl($document->file_path),
                        'featured_mobile_image' => $this->fileUrl($document->featured_mobile_image),
                        'featured_desktop_image' => $this->fileUrl($document->featured_desktop_image),
                        'file_size' => $document->file_size,
                        'posted_year' => $document->posted_year,
                        'status' => $document->status,
                        'menu_id' => $document->menu_id,
                        'menu_item_id' => $document->menu_item_id,
                    ];
                });
            }

             if($this->posts){
                $base['posts'] = $this->posts->map(function($post) use ($lng) {
                    return[
                        'id' =>$post->id,
                        'title' => match ($lng) {
                            'my' => $post->title_my ?? $post->title_en ?? null,
                            'ch' => $post->title_ch ?? $post->title_en ?? null,
                            default => $post->title_en ?? null
                        },
                        'short_description' => match ($lng) {
                        'my' => $post->short_description['my'] ?? $post->short_description['en'] ?? null,
                        'ch' => $post->short_description['ch'] ?? $post->short_description['en'] ?? null,
                        default => $post->short_description['en'] ?? null
                        },
                        'content' => match ($lng) {
                            'my' => $post->content_my ?? $post->content_en ?? null,
                            'ch' => $post->content_ch ?? $post->content_en ?? null,
                            default => $post->content_en ?? null
                        },
                        'slug' => $post->slug,
                        'tag' => $post->tag,
                        'featured_mobile_image' => $this->fileUrl($post->featured_mobile_image),
                        'featured_desktop_image' =>$this->fileUrl($post->featured_desktop_image),
                        'video_url' => $this->fileUrl($post->video_url),
                        'youtube_video_url' => $post->youtube_video_url,
                        'menu_id' => $post->menu_id,
                        'menu_item_id' => $post->menu_item_id,
                        'template_no' => $post->template_no,
                        'sort_order' => $post->sort_order,
                        'created_at' => $post->created_at,
                        'is_enable_comment' => $post->is_enable_comment,
                        'category' => $post->category ? [
                            'id' => $post->category->id,
                            'name' => match ($lng) {
                                'my' => $post->category->name_my ?? $post->category->name_en ?? null,
                                'ch' => $post->category->name_ch ?? $post->category->name_en ?? null,
                                default => $post->category->name_en ?? null
                            },
                            'show_more_label' => $post->category->show_more_label,
                            'short_description' => match ($lng) {
                                'my' => $post->category->short_description['my'] ?? $post->category->short_description['en'] ?? null,
                                'ch' => $post->category->short_description['ch'] ?? $post->category->short_description['en'] ?? null,
                                default => $post->category->short_description['en'] ?? null
                            },
                        ] : null,
                    ];
                });
            }
            return $base;
        }

        $menus = null;
        $menuItems = null;
        $category = null;

        if ($this->menu) {
            $menus = [
                'id' => $this->menu->id,
                'template_no' => $this->menu->template_no,
                'name_en' => $this->menu->name_en ?? null,
                'name_my' => $this->menu->name_my ?? $this->menu->name_en ?? null,
                'name_ch' => $this->menu->name_ch ?? $this->menu->name_en ?? null,
            ];
        }

        if ($this->menuItem) {
            $menuItems = [
                'id' => $this->menuItem->id,
                'template_no' => $this->menuItem->template_no,
                'title_en' => $this->menuItem->title_en ?? null,
                'title_my' => $this->menuItem->title_my ?? $this->menuItem->title_en ?? null,
                'title_ch' => $this->menuItem->title_ch ?? $this->menuItem->title_en ?? null,
                'menu_item_group_en' => $this->menuItem->menu_item_group_en ?? null,
                'menu_item_group_my' => $this->menuItem->menu_item_group_my ?? $this->menuItem->menu_item_group_en ?? null,
                'menu_item_group_ch' => $this->menuItem->menu_item_group_ch ?? $this->menuItem->menu_item_group_en ?? null,
            ];
        }

        if ($this->category) {
            $category = [
                'id' => $this->category->id,
                'name_en' => $this->category->name_en ?? null,
                'name_my' => $this->category->name_my ?? $this->category->name_en ?? null,
                'name_ch' => $this->category->name_ch ?? $this->category->name_en ?? null,
            ];
        }


        return array_merge($base, [
            'title_en' => $this->title_en ?? null,
            'title_my' => $this->title_my ??  null,
            'title_ch' => $this->title_ch ??  null,
            'content_en' => $this->content_en ?? null,
            'content_my' => $this->content_my ?? null,
            'content_ch' => $this->content_ch ?? null,
            'menu' =>$menus, 
            'menu_item' =>$menuItems,
            'category' => $category,
            'short_description_en' => $this->short_description_en ?? null,
            'short_description_my' => $this->short_description_my ?? null,
            'short_description_ch' => $this->short_description_ch ?? null,
            'template_no' => $this->template_no ?? 0,
            
            'banners' => $this->banner ? $this->banner->map(function ($banner) {
                return [
                    'id' => $banner->id,
                    'page_id' => $banner->page_id ?? null,
                    'name_en' => $banner->title_en ?? null,
                    'name_my' => $banner->title_my ??  null,
                    'name_ch' => $banner->title_ch ??  null,
                    'image_desktop_url_en' => $banner->image_desktop_url_en ?? null,
                    'image_desktop_url_my' => $banner->image_desktop_url_my ??  null,
                    'image_desktop_url_ch' => $banner->image_desktop_url_ch ??  null,
                    'image_mobile_url_en' => $banner->image_mobile_url_en ?? null,
                    'image_mobile_url_my' => $banner->image_mobile_url_my ??  null,
                    'image_mobile_url_ch' => $banner->image_mobile_url_ch ??  null,
                    'content_en' => $banner->content_en ?? null,
                    'content_my' => $banner->content_my ??  null,
                    'content_ch' => $banner->content_ch ??  null,
                    'is_show_on_home' => $banner->is_show_on_home,
                    'link_uri' => $banner->link_uri,
                    'short_description_en' => $banner->short_description_en ?? null,
                    'short_description_my' => $banner->short_description_my  ?? null,
                    'short_description_ch' => $banner->short_description_ch  ?? null,
                ];
            }) : null,
        ]+ $this->commonFields());
    }

    private function fileUrl($path)
    {
        return $path ? env('API_HOST_URL') . '/' . $path : null;
    }
}