<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;

class Holiday extends Model
{
    use HasFactory;
    protected $fillable = [
        'name',
        'holiday_date',
        'note',
        'is_show_on_notice',
        'session_id'
    ];
  
}
