<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use App\Models\BaseModel;
use Illuminate\Database\Eloquent\SoftDeletes;

class DocumentModel extends BaseModel
{
     use HasFactory, SoftDeletes;

    protected $table = 'documents';

    protected $fillable = [
        'department_id',
        'category_id',
        'title_en',
        'title_my',
        'title_ch',
        'content_en',
        'content_my',
        'content_ch',
        'file_path',
        'file_size',
        'posted_year',
        'status',
        'menu_id',
        'menu_item_id',
        'featured_mobile_image',
        'featured_desktop_image'
    ];

    public function department()
    {
        return $this->belongsTo(DepartmentModel::class,'department_id','id');
    }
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
}