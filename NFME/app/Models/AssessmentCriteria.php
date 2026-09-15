<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class AssessmentCriteria extends Model
{
    protected $table = 'assessment_criteria';

    protected $fillable = [
        'criteria_name',
        'display_order '
    ];
}
