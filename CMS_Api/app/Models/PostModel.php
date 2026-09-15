<?php

namespace App\Models;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use App\Traits\Auditable;

class PostModel extends Model
{
    use Auditable;
    protected $table = 'posts';
    use HasFactory;
    protected $fillable = [
        'author_id',
        'category_id',
        'department_id',
        'title_en',
        'title_my',
        'title_ch',
        'slug',
        'tag',
        'content_en',
        'content_my',
        'content_ch',
        'featured_mobile_image',
        'featured_desktop_image',
        'video_url',
        'youtube_video_url',
        'status',
        'is_public',
        'menu_id',
        'menu_item_id',
        'user_id',
        'created_by',
        'updated_by',
        'deleted_by',
        'is_enable_comment',
        'is_show_on_home',
        'template_no',
        'sort_order',
        'short_description',
        'is_replace_preview'
    ];

    protected $hidden = [
        'created_at',
        'updated_at',
        'deleted_at',
        'is_delete',
        'published_at',
    ];

    protected static function booted()
    {
        static::creating(function ($model) {

            // force updated_at to be NULL on create
            $model->updated_at = null;

            //  set published_at automatically
            if ($model->is_public) {
                $model->published_at = now();
            }
        });
    }

    protected $casts = [
    'is_public' => 'boolean',
    'short_description' => 'array',
    ];

    public function tagRelation()
    {
       return $this->hasOne(TagModel::class, 'post_id', 'id');
    }

    public function category()
    {
        return $this->belongsTo(CategoryModel::class, 'category_id', 'id');
    }

    public function department()
    {
        return $this->belongsTo(DepartmentModel::class, 'department_id', 'id');
    }

    public function comment()
    {
        return $this->hasMany(CommentModel::class,'post_id','id');
    }
}