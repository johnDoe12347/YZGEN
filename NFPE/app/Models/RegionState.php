<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class RegionState extends Model
{
    protected $table = 'regions_states';

    protected $fillable = [
        'region_state_name',
        'order_no',
    ];

    public function distincts()
    {
        return $this->hasMany(Distinct::class, 'regions_state_id');
    }
    public function schoolInfo()
    {
        return $this->belongsTo(SchoolInfo::class, 'regions_state_id');
    }

    
}
