<?php

namespace App\Models;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use App\Models\BaseModel;

class BodModel extends BaseModel
{
    use HasFactory;
    protected $table="bods";
    protected $fillable = [
        'member_name',
        'position',
        'profile_url',
        'profile_details',
        'member_messages',
        'joined_at',
        'category_id',
        'menu_id',
        'menu_item_id'
    ];

    protected $casts = [
        'member_name' => 'array',
        'position' =>'array',
        'profile_details' =>'array',
        'member_messages' => 'array',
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

}