<?php

namespace App\Models;
use Illuminate\Database\Eloquent\Model;
use App\Traits\Auditable;

class RegionStateModel extends Model
{
    use Auditable;
    protected $table = 'regions_states';

    protected $fillable = [
        'name_en',
        'name_my',
        'order_no',
        'is_delete',
    ];

    protected static function booted()
    {
        static::creating(function ($model) {

            $model->updated_at = null;
        });
    }

    public function distincts()
    {
        return $this->hasMany(DistinctModel::class, 'regions_state_id');
    }
}