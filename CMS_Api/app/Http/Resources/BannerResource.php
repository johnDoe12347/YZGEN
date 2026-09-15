<?php

namespace App\Http\Resources;

use App\Http\Resources\BaseResource;

class BannerResource extends BaseResource
{
    public function toArray($request)
    {
        $lng = $request->query('lng');

        $base = [
            'id' => $this->id,
            'page_id' => $this->page_id,
            'sort_order' => $this->sort_order,
            'status' => $this->status,
            'is_show_on_home' => $this->is_show_on_home,
            'link_uri' => $this->link_uri,
            'template_no' => $this->template_no,
            'is_replace_preview' => $this->is_replace_preview,
        ] ;

        if ($lng) {

            $base['title'] = match ($lng) {
                'my' => $this->title_my ?? $this->title_en,
                'ch' => $this->title_ch ?? $this->title_en,
                default => $this->title_en,
            };

            $base['content'] = match ($lng) {
                'my' => $this->content_my ?? $this->content_en ?? null,
                'ch' => $this->content_ch ?? $this->content_en ?? null,
                default => $this->content_en ?? null,
            };

            $base['pagetitle'] = match ($lng) {
                'my' => $this->page?->title_my ?? $this->page?->title_en ?? null,
                'ch' => $this->page?->title_ch ?? $this->page?->title_en ?? null,
                default => $this->page?->title_en ?? null,
            };

            $base['pagecontent'] = match ($lng) {
                'my' => $this->page?->content_my ?? $this->page?->content_en ?? null,
                'ch' => $this->page?->content_ch ?? $this->page?->content_en ?? null,
                default => $this->page?->content_en ?? null,
            };

            $base['image_desktop_url'] = match ($lng) {
                'my' => $this->fileUrl($this->image_desktop_url_my) ?? $this->fileUrl($this->image_desktop_url_en) ?? null,
                'ch' => $this->fileUrl($this->image_desktop_url_ch) ?? $this->fileUrl($this->image_desktop_url_en) ?? null,
                default => $this->fileUrl($this->image_desktop_url_en) ?? null,
            };

            $base['image_mobile_url'] = match ($lng) {
                'my' => $this->fileUrl($this->image_mobile_url_my) ?? $this->fileUrl($this->image_mobile_url_en) ?? null,
                'ch' => $this->fileUrl($this->image_mobile_url_ch) ?? $this->fileUrl($this->image_mobile_url_en) ?? null,
                default => $this->fileUrl($this->image_mobile_url_en) ?? null,
            };

            $base['image_desktop_size'] = $this->image_desktop_size ?? null;
            $base['image_mobile_size'] = $this->image_mobile_size ?? null;

            $base['short_description'] = match ($lng) {
                'my' => $this->short_description_my ?? $this->short_description_en ?? null,
                'ch' => $this->short_description_ch ?? $this->short_description_en ?? null,
                default => $this->short_description_en ?? null
            };
            return $base;
        }

        return array_merge($base, [
            'title_en' => $this->title_en,
            'title_my' => $this->title_my ?? null,
            'title_ch' => $this->title_ch ?? null,

            'content_en' => $this->content_en ?? null,
            'content_my' => $this->content_my ?? null,
            'content_ch' => $this->content_ch ?? null,

            'pagetitle_en' => $this->page?->title_en ?? null,
            'pagetitle_my' => $this->page?->title_my ?? null,
            'pagetitle_ch' => $this->page?->title_ch ?? null,

            'pagecontent_en' => $this->page?->content_en ?? null,
            'pagecontent_my' => $this->page?->content_my ?? null,
            'pagecontent_ch' => $this->page?->content_ch ?? null,

            'image_desktop_url_en' => $this->fileUrl($this->image_desktop_url_en) ?? null,
            'image_mobile_url_en' => $this->fileUrl($this->image_mobile_url_en) ?? null,
            'image_desktop_url_my' => $this->fileUrl($this->image_desktop_url_my) ??  null,
            'image_mobile_url_my' => $this->fileUrl($this->image_mobile_url_my) ??  null,
            'image_desktop_url_ch' => $this->fileUrl($this->image_desktop_url_ch) ?? null,
            'image_mobile_url_ch' => $this->fileUrl($this->image_mobile_url_ch) ?? null,

            'image_desktop_size' => $this->image_desktop_size ?? null,
            'image_mobile_size' => $this->image_mobile_size ?? null,

            'short_description_en' => $this->short_description_en ?? null,
            'short_description_my' => $this->short_description_my ?? null,
            'short_description_ch' => $this->short_description_ch ?? null,
            'template_no' => $this->template_no ?? 0,
            'menu_item_id' => $this->page?->menu_item_id ?? null,
        ]+ $this->commonFields());
    }

    private function fileUrl($path)
    {
        return $path ? env('API_HOST_URL') . '/' . $path : null;
    }
}