<?php

namespace App\Models;
use Illuminate\Database\Eloquent\Model;
use App\Traits\Auditable;

class TownshipModel extends Model
{
    use Auditable;
    protected $table = 'townships';

    protected $fillable = [
        'name_en',
        'name_my',
        'distinct_id',
        'is_delete',
    ];

    protected static function booted()
    {
        static::creating(function ($model) {

            $model->updated_at = null;
        });
    }

    public function distinct()
    {
        return $this->belongsTo(DistinctModel::class, 'distinct_id');
    }

    public function cities()
    {
        return $this->hasMany(CityModel::class, 'township_id');
    }
}