<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class ChapterEndType extends Model
{
    protected $table = 'chapter_end_types';

    protected $fillable = [
        'chapter_end_name',
        'display_order '
    ];
}
