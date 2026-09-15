<?php

namespace App\Models;
use App\Models\BaseModel;
use Illuminate\Database\Eloquent\Factories\HasFactory;

class TagModel extends BaseModel
{ 
    protected $table = 'tags';
    use HasFactory;
    protected $fillable = [
        'tag',
        'post_id',
        'category_id',
    ];

    public function post()
    {
        return $this->belongsTo(PostModel::class, 'post_id');
    }

    public function category()
    {
        return $this->belongsTo(CategoryModel::class, 'category_id');
    }
}