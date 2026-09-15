<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Township extends Model
{
    protected $table = 'townships';

    protected $fillable = [
        'township_name',
        'distinct_id',
    ];


    public function regionState()
    {
        return $this->belongsTo(RegionState::class, 'regions_state_id');
    }
    public function distinct()
    {
        return $this->belongsTo(Distinct::class, 'distinct_id');
    }
}
