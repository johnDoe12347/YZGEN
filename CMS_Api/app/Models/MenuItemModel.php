<?php

namespace App\Models;
use App\Models\BaseModel;
use Illuminate\Database\Eloquent\Factories\HasFactory;

class MenuItemModel extends BaseModel
{
    use HasFactory;
    protected $table = 'menu_items';

    protected $fillable = [
        'menu_id',
        'parent_id',
        'title_en',
        'title_my',
        'title_ch',
        'menu_item_group_en',
        'menu_item_group_my',
        'menu_item_group_ch',
        'route_url',
        'icon_class_name',
        'sort_order',
        'status',
        'is_show_on_home',
        'template_no',
        'is_show_on_footer',
        'other_name',
        'footer_sort_order'
    ];

    protected $casts = [
        'other_name' => 'array'
    ];

    // Menu 
    public function menu()
    {
        return $this->belongsTo(MenuModel::class, 'menu_id');
    }

    public function pages()
    {
        return $this->hasMany(PageModel::class, 'menu_item_id', 'id');
    }

    public function jobCareers()
    {
        return $this->hasMany(JobCareerModel::class, 'menu_item_id', 'id');
    }

    public function posts()
    {
        return $this->hasMany(PostModel::class, 'menu_item_id', 'id');
    }

    public function document()
    {
        return $this->hasMany(DocumentModel::class,'menu_id','id');
    }

}