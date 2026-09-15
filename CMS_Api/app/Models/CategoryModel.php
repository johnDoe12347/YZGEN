<?php

namespace App\Models;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use App\Models\BaseModel;

class CategoryModel extends BaseModel
{
    use HasFactory;
    protected $table = 'categories';
    protected $fillable = [
        'parent_id',
        'name_en',
        'name_my',
        'name_ch',
        'slug',
        'sort_order',
        'short_description',
        'show_more_label'
    ];

    protected $casts = [
        'short_description' => 'array'
    ];

    public function child()
    {
        return $this->hasMany(CategoryModel::class, 'parent_id', 'id')->where('is_delete', 0);
    }

    public function posts()
    {
        return $this->hasMany(PostModel::class, 'category_id', 'id');
    }

    public function tags()
    {
        return $this->hasMany(TagModel::class, 'category_id', 'id');
    }

    public function documents()
    {
        return $this->hasMany(DocumentModel::class, 'category_id', 'id');
    }

    public function formSchemas()
    {
        return $this->hasMany(FormSchemaModel::class, 'category_id', 'id');
    }

    public function jobCareers()
    {
        return $this->hasMany(JobCareerModel::class, 'category_id', 'id');
    }

    public function pages()
    {
        return $this->hasMany(PageModel::class,'category_id', 'id');
    }
    public function faqs()
    {
        return $this->hasMany(FaqModel::class,'category_id', 'id');
    }
    public function bods()
    {
        return $this->hasMany(BodModel::class,'category_id', 'id');
    }
    public function loanCalculatorRules()
    {
        return $this->hasMany(LoanCalculatorRuleModel::class,'category_id', 'id');
    }

}