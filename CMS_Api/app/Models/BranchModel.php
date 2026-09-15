<?php

namespace App\Models;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use App\Models\BaseModel;

class BranchModel extends BaseModel
{
    protected $table = 'branches';
    use HasFactory;
    protected $fillable = [
        'department_id',
        'type',
        'name_en',
        'name_my',
        'name_ch',
        'address_en',
        'address_my',
        'address_ch',
        'city_id',
        'township_id',
        'region_state_id',
        'distinct_id',
        'phone_numbers',
        'latitude',
        'longitude',
        'opening_hours',
        'status',
        'embed_map_src',
        'shared_map_url'
    ];

    protected $casts = [
    'opening_hours' => 'array',
    ];

    public function department()
    {
        return $this->belongsTo(DepartmentModel::class, 'department_id');
    }

    public function city()
    {
        return $this->belongsTo(CityModel::class, 'city_id');
    }

    public function township()
    {
        return $this->belongsTo(TownshipModel::class, 'township_id');
    }

    public function regionState()
    {
        return $this->belongsTo(RegionStateModel::class, 'region_state_id');
    }

    public function distinct()
    {
        return $this->belongsTo(DistinctModel::class, 'distinct_id');
    }

    public function jobCareers()
    {
        return $this->hasMany(JobCareerModel::class, 'branch_id', 'id');
    }
}