<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;
use App\Traits\Auditable;

class DistinctModel extends Model
{
    use Auditable;
    protected $table = 'distincts';

    protected $fillable = [
        'order_no',
        'regions_state_id',
        'name_en',
        'name_my',
        'is_delete',
    ];

    protected static function booted()
    {
        static::creating(function ($model) {

            $model->updated_at = null;
        });
    }

    public function regionState()
    {
        return $this->belongsTo(RegionStateModel::class, 'regions_state_id');
    }

    public function townships()
    {
        return $this->hasMany(TownshipModel::class, 'distinct_id');
    }
    
}