<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;

class Semester extends Model
{
    use HasFactory;
    protected $fillable = ['semester_name', 'start_date', 'end_date', 'session_id'];

    protected $casts = [
    'start_date' => 'date:Y-m-d',
    'end_date'   => 'date:Y-m-d',
    ];
}
