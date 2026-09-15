<?php

namespace App\Models;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use App\Models\BaseModel;

class MenuModel extends BaseModel
{
    use HasFactory;
    protected $table = 'menus';
    protected $fillable = [
        'name_en',
        'name_my',
        'name_ch',
        'slug',
        'menu_route',        
        'icon_class_name',  
        'status',
        'sort_order',
        'is_left_menu',
        'template_no',
        'is_show_on_footer',
        'other_name',
        'footer_sort_order'
    ];

    protected $casts = [
        'other_name' => 'array'
    ];

    public function menuItems()
    {
        return $this->hasMany(MenuItemModel::class, 'menu_id', 'id');
    }

    public function jobCareers()
    {
        return $this->hasMany(JobCareerModel::class, 'menu_id', 'id');
    }

    public function pages()
    {
        return $this->hasMany(PageModel::class, 'menu_id', 'id');
    }

    public function posts()
    {
        return $this->hasMany(PostModel::class, 'menu_id', 'id');
    }

    public function menuRole()
    {
        return $this->hasMany(MenuRoleModel::class, 'menu_id', 'id');
    }

    public function permission()
    {
        return $this->hasMany(PermissionModel::class, 'menu_id', 'id');
    }

    public function permissionRole()
    {
        return $this->hasMany(PermissionRoleModel::class, 'menu_id', 'id');
    }

    public function document()
    {
        return $this->hasMany(DocumentModel::class,'menu_id','id');
    }
}