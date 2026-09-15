<?php

namespace App\Models;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use App\Models\BaseModel;

class LoanCalculatorRuleModel extends BaseModel
{
    use HasFactory;
    protected $table="loan_calculator_rules";
    protected $fillable = [
        'rule_type',
        'rules',
        'category_id',
        'menu_id',
        'menu_item_id',
        'is_show_on_home',
    ];

    protected $casts = [
        'rules' => 'array',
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