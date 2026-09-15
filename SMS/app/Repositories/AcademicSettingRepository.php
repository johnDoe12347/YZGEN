<?php

namespace App\Repositories;

use App\Models\AcademicSetting;
use App\Interfaces\AcademicSettingInterface;
use App\Models\Semester;

class AcademicSettingRepository implements AcademicSettingInterface {
    public function getAcademicSetting(){
        return AcademicSetting::find(1);
    }

    public function updateAttendanceType($request) {
        try {
            AcademicSetting::where('id', 1)->update($request);
        } catch (\Exception $e) {
            throw new \Exception('Failed to update attendance type. '.$e->getMessage());
        }
    }

    public function updateFinalMarksSubmissionStatus($request) {
        $status = "off";
        if(isset($request['marks_submission_status'])) {
            $status = "on";
        }
        try {
            AcademicSetting::where('id', 1)->update(['marks_submission_status' => $status]);
        } catch (\Exception $e) {
            throw new \Exception('Failed to update final marks submission status. '.$e->getMessage());
        }
    }

    public function getAcademicPeriod($current_school_session_id) 
    {
        return Semester::where('session_id', $current_school_session_id)
                          ->orderBy('id', 'desc')
                          ->first();
    }

    public function findAcademicPeriodById($id)
    {
        return Semester::findOrFail($id);
    }

    public function updateAcademicPeriod($id, array $data)
    {
        $academicPeriod = Semester::findOrFail($id);

        $academicPeriod->update([
            'semester_name' => $data['semester_name'],
            'start_date'    => $data['start_date'],
            'end_date'      => $data['end_date'],
        ]);

        return $academicPeriod;
    }

}