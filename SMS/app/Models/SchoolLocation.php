<?php

namespace App\Models;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Factories\HasFactory;

class SchoolLocation extends Model
{
    use HasFactory;
    protected $table = 'school_locations';

    /**
     * The attributes that are mass assignable.
     *
     * @var array
     */
    protected $fillable = [
        'school_name',
        'school_open_time',
        'school_close_time',
        'latitude',
        'longitude',
        'allowed_radius',
        'late_after',
        'early_out_before',
    ];

}
