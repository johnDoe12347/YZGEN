<?php

namespace App\Models;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use App\Models\BaseModel;

class FaqModel extends BaseModel
{
    use HasFactory;
    protected $table="faqs";
    protected $fillable = [
        'question',
        'answer',
        'reference_url',
        'category_id',
        'menu_id',
        'menu_item_id'
    ];

    protected $casts = [
        'question' => 'array',
        'answer' => 'array',
    ];

    public function category()
    {
        return $this->belongsTo(CategoryModel::class,'category_id','id');
    }

    public function menu()
    {
        return $this->belongsTo(MenuModel::class, 'menu_id');
    }

    public function menuItem()
    {
        return $this->belongsTo(MenuItemModel::class, 'menu_item_id');
    }

    public function page()
    {
        return $this->belongsTo(PageModel::class, 'page_id');
    }
}