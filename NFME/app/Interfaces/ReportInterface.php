<?php

namespace App\Interfaces;

use Illuminate\Http\Request;

interface ReportInterface
{
    /**
     * Get Students Report List
     */
    public function getStudentsReportList(Request $request, $current_school_session_id);

    /**
     * Get Camps Report List
     */
    public function getCampsReportList(Request $request);

    public function getGrandTotalReport(Request $request, $current_school_session_id);
}