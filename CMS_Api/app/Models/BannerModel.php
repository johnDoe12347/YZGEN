<?php

namespace App\Models;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use App\Models\BaseModel;

class BannerModel extends BaseModel
{
    use HasFactory;
    protected $table = 'banners';
    protected $fillable = [
        'title_en',
        'title_my',
        'title_ch',
        'image_desktop_url_en',
        'image_mobile_url_en',
        'image_desktop_url_my',
        'image_mobile_url_my',
        'image_desktop_url_ch',
        'image_mobile_url_ch',
        'image_desktop_size',
        'image_mobile_size',
        'page_id',
        'sort_order',
        'content_en',
        'content_my',
        'content_ch',
        'status',
        'is_show_on_home',
        'link_uri',
        'short_description_en',
        'short_description_my',
        'short_description_ch',
        'template_no',
        'is_replace_preview'
    ];

    public function page()
    {
        return $this->belongsTo(PageModel::class, 'page_id');
    }
}