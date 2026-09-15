<?php

namespace App\Http\Resources;

use App\Http\Resources\BaseResource;

class PostResource extends BaseResource
{
    /**
     * Transform the resource into an array.
     *
     * @param  \Illuminate\Http\Request  $request
     * @return array
     */
    public function toArray($request)
    {
        $lng = $request->query('lng');
        
        $base = [
            'id' => $this->id,
            'author_id' => $this->author_id,
            'category_id' => $this->category_id,
            'department_id' => $this->department_id,
            'status' => $this->status,
            'slug' => $this->slug,
            'tag' => $this->tag,
            'is_public' => $this->is_public,
            'published_at' => $this->published_at,
            'menu_id' => $this->menu_id,
            'menu_item_id' => $this->menu_item_id,
            'user_id' => $this->user_id,
            'is_show_on_home' => $this->is_show_on_home,
            'is_enable_comment' => $this->is_enable_comment,
            'template_no' => $this->template_no ?? 0,
            'sort_order' => $this->sort_order,
            'created_at' => $this->created_at,
            'is_replace_preview' => $this->is_replace_preview,
        ];

        $base['featured_mobile_image'] = $this->fileUrl($this->featured_mobile_image);
        $base['featured_desktop_image'] = $this->fileUrl($this->featured_desktop_image);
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

            $base['categoryname'] = match ($lng) {
                'my' => $this->category ? $this->category->name_my : null,
                'ch' => $this->category ? $this->category->name_ch : null,
                default => $this->category ? $this->category->name_en : null
            };

             $base['short_description'] = match ($lng) {
                'my' => $this->short_description['my'] ?? $this->short_description['en'] ?? null,
                'ch' => $this->short_description['ch'] ?? $this->short_description['en'] ?? null,
                default => $this->short_description['en'] ?? null
            };
            return $base;
        }

        return array_merge($base, [
            'title_en' => $this->title_en ?? null,
            'title_my' => $this->title_my ?? null,
            'title_ch' => $this->title_ch ?? null,

            'content_en' => $this->content_en ?? null,
            'content_my' => $this->content_my ?? null,
            'content_ch' => $this->content_ch ?? null,

            'categoryname_en' => optional($this->category)->name_en ?? null,
            'categoryname_my' => optional($this->category)->name_my ?? null,
            'categoryname_ch' => optional($this->category)->name_ch ?? null,
            'template_no' => $this->template_no ?? 0,
            'short_description' => $this->short_description,
        ]+ $this->commonFields());
    }
    private function fileUrl($path)
    {
        return $path ? env('API_HOST_URL') . '/' . $path : null;
    }

}