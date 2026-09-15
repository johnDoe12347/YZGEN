<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;

class PersonalType extends Model
{
    use HasFactory;

    protected $fillable = [
        'personal_type_name',
        'personal_type_category',
    ];
}
