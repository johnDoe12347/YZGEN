<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class SchoolInfo extends Model
{
    protected $table = 'school_infos';

    protected $fillable = [
        'school_name',
        'contact_phone_no',
        'contact_email',
        'is_approved',
        'regions_state_id',
        'distinct_id',
        'city_id',
        'township_id',
        'address_detail',
        'school_organization'
    ];

    /** Relationship: School belongs to Region/State */
    public function regionState()
    {
        return $this->belongsTo(RegionState::class, 'regions_state_id');
    }

    /** Relationship: School belongs to City */
    public function city()
    {
        return $this->belongsTo(City::class, 'city_id');
    }

    /** Relationship: School belongs to Township */
    public function township()
    {
        return $this->belongsTo(Township::class, 'township_id');
    }
    public function distinct()
    {
        return $this->belongsTo(Distinct::class, 'distinct_id');
    }
}
