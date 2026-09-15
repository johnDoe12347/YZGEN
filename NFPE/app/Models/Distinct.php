<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Distinct extends Model
{
    protected $table = 'distincts';

    protected $fillable = [
        'distinct_name',
        'order_no',
        'regions_state_id',
    ];

    public function townships()
    {
        return $this->hasMany(Township::class, 'distinct_id');
    }

    
    public function regionState()
    {
        return $this->belongsTo(RegionState::class, 'regions_state_id');
    }
}
