<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class City extends Model
{
    protected $table = 'cities';

    protected $fillable = [
        'city_name',
        'township_id',
    ];
    public function township()
    {
        return $this->belongsTo(Township::class, 'township_id');
    }
    public function regionState()
    {
        return $this->belongsTo(RegionState::class, 'regions_state_id');
    }
    public function distinct()
    {
        return $this->belongsTo(Distinct::class, 'distinct_id');
    }
}
