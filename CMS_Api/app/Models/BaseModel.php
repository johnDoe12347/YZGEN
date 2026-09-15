<?php

namespace App\Models;
use Illuminate\Database\Eloquent\Model;
use App\Traits\Auditable;

class BaseModel extends Model
{
    use Auditable;
    protected $hidden = [
        'created_at',
        'updated_at',
        'deleted_at',
        'is_delete',
        'created_by',
        'updated_by',
        'deleted_by'
    ];

    protected static function booted()
    {
        static::creating(function ($model) {
            $model->updated_at = null;
        });
    }
}