<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;
use App\Traits\Auditable;

class CityModel extends Model
{
    use Auditable;
    protected $table = 'cities';

    protected $fillable = [
        'name_en',
        'name_my',
        'name_ch',
        'code',
        'township_id',
        'is_delete',
    ];

    protected static function booted()
    {
        static::creating(function ($model) {

            $model->updated_at = null;
        });
    }

    public function township()
    {
        return $this->belongsTo(TownshipModel::class, 'township_id');
    }
}