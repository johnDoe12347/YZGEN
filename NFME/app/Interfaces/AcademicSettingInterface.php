<?php

namespace App\Interfaces;

interface AcademicSettingInterface {
    public function getAcademicSetting();
    
    public function updateAttendanceType($request);

    public function updateFinalMarksSubmissionStatus($request);

    public function getAcademicPeriod($current_school_session_id);

    public function findAcademicPeriodById($id);

    public function updateAcademicPeriod($id, array $data);
}