<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use App\Models\BaseModel;
use Illuminate\Database\Eloquent\SoftDeletes;
use App\Models\UserModel;
use App\Models\PostModel;

class CommentModel extends BaseModel
{
    use HasFactory, SoftDeletes;

    protected $table = 'comments';

    protected $fillable = [
        'post_id',
        'user_id',
        'guest_name',
        'guest_email',
        'content',
        'status',
    ];

    protected $attributes = [
        'status' => 'commented',
        'is_delete' => 0,
    ];


    // Relationship with Post
    public function post()
    {
        return $this->belongsTo(PostModel::class,'post_id');
    }

    // Relationship with User
    public function user()
    {
        return $this->belongsTo(UserModel::class,'user_id');
    }
}