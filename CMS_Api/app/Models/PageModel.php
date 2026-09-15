<?php

namespace App\Models;
use App\Models\BaseModel;
use Illuminate\Database\Eloquent\Factories\HasFactory;

class PageModel extends BaseModel
{
    use HasFactory;
    protected $table = 'pages';

    protected $fillable = [
        'parent_id',
        'menu_id',
        'menu_item_id',
        'title_en',
        'title_my',
        'title_ch',
        'slug',
        'content_en',
        'content_my',
        'content_ch',
        'route_url',
        'status',
        'is_show_on_home',
        'featured_mobile_image_left',
        'featured_mobile_image_right',
        'featured_desktop_image_left',
        'featured_desktop_image_right',
        'video_url',
        'youtube_video_url',
        'category_id',
        'short_description_en',
        'short_description_my',
        'short_description_ch',
        'template_no',
        'sort_order',
        'is_replace_preview',
        'bg_color'
    ];

    public function menu()
    {
        return $this->belongsTo(MenuModel::class, 'menu_id');
    }

    public function menuItem()
    {
        return $this->belongsTo(MenuItemModel::class, 'menu_item_id');
    }

    public function banner()
    {
        return $this->hasMany(BannerModel::class,'page_id','id');
    }

    public function formSchema()
    {
        return $this->hasMany(FormSchemaModel::class,'page_id','id');
    }

    public function category()
    {
        return $this->belongsTo(CategoryModel::class, 'category_id');
    }

    public function loanCalculatorRules()
    {
        return $this->hasMany(LoanCalculatorRuleModel::class, 'category_id', 'category_id');
    }

    public function faqs()
    {
        return $this->hasMany(FaqModel::class, 'category_id', 'category_id');
    }

    public function bods()
    {
        return $this->hasMany(BodModel::class, 'category_id', 'category_id');
    }

    public function documents()
    {
        return $this->hasMany(DocumentModel::class, 'menu_item_id', 'menu_item_id');
    }

    public function posts()
    {
        return $this->hasMany(PostModel::class, 'category_id', 'category_id');
    }

}