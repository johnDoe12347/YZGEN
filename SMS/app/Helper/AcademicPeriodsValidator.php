<?php

namespace App\Helper;
use App\Models\Semester;
use Carbon\Carbon;  

class AcademicPeriodsValidator
{
    public function IsVaildStartDateEndDateBySchoolSessionId($school_session_id, $start_date, $end_date)
    {
        $semester =Semester::where('session_id',$school_session_id)->get()->first();

        $inputStart = Carbon::parse($start_date);
        $inputEnd   = Carbon::parse($end_date);

        $dbStart    = Carbon::parse($semester->start_date);
        $dbEnd      = Carbon::parse($semester->end_date);

        // Logic: (StartA <= EndB) && (EndA >= StartB)
        $isValid = $inputStart->lessThanOrEqualTo($dbEnd) && $inputEnd->greaterThanOrEqualTo($dbStart);

        if ($isValid) {
            return true;
        } else {
            return false;
        }
    }
}