<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;

class SchoolAsset extends Model
{
    use HasFactory;

    protected $table = 'school_assets';

    protected $fillable = [
        'asset_name',
        'asset_type',
    ];
}
