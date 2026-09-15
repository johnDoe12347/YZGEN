<?php

namespace App\Http\Controllers;

use App\Models\SchoolInfo;
use App\Models\Students;
use App\Models\Township;
use Illuminate\Support\Facades\DB;
use App\Traits\SchoolSession;
use Symfony\Component\HttpFoundation\Request;

class TownshipDashboardController extends Controller
{
    use SchoolSession;
    private function studentBaseQuery()
    {
        $loginUser = auth()->user();
        $current_school_session_id = $this->getSchoolCurrentSession();
        $query = Students::where('is_inactive', 0);
        if ($loginUser->role === 'TownshipUserRole') {
            $query->whereHas('schoolInfo', function ($q) use ($loginUser) {
                $q->where('township_id', $loginUser->township_id);
            });
        }
        if ($current_school_session_id) {
            $query->whereHas('promotions', function ($q) use ($current_school_session_id) {
                $q->where('session_id', $current_school_session_id);
            });
        }
        return $query;
    }
    public function index(Request $request)
    {
        $loginUserTownshipId = auth()->user()->township_id;
        if ($loginUserTownshipId) {
            $loginUserTownshipName = Township::where('id', $loginUserTownshipId)->pluck('township_name');
        } else {
            $loginUserTownshipName = 'Unknown Township';
        }
        $data = $this->getStudentData();
        $latestDate = $data['latestDate'];
        $studentData = $data['studentData'];
        $schoolOrganizationCounts1 = $data['schoolOrganizationCounts1'];
        $schoolOrganizationCounts2 = $data['schoolOrganizationCounts2'];
        $schoolOrganizationCounts3 = $data['schoolOrganizationCounts3'];
        $level1Count = $data['level1Count'];
        $level2Count = $data['level2Count'];
        $level3Count = $data['level3Count'];
        return view('township-dashboard', compact('studentData', 'schoolOrganizationCounts1', 'schoolOrganizationCounts2','schoolOrganizationCounts3', 'latestDate', 'level1Count', 'level2Count','level3Count', 'loginUserTownshipName'));
    }

    public function getStudentData()
    {
        $studentData = $this->studentBaseQuery()->count();
        $level1Count = $this->studentBaseQuery()->where('level', 'level-1')->count();
        $level2Count = $this->studentBaseQuery()->where('level', 'level-2')->count();
        $level3Count = $this->studentBaseQuery()->where('level', 'level-3')->count();
        $schoolOrganizationCounts1 = $this->studentBaseQuery()
            ->whereHas('schoolInfo', function ($query) {
                $query->where('school_organization', 'ဦးစီးဌာန');
            })->count();

        $schoolOrganizationCounts2 = $this->studentBaseQuery()
            ->whereHas('schoolInfo', function ($query) {
                $query->where('school_organization', 'တိုင်းဒေသကြီးအစိုးရ');
            })->count();

        $schoolOrganizationCounts3 = $this->studentBaseQuery()
            ->whereHas('schoolInfo', function ($query) {
                $query->where('school_organization', 'ကိုယ်ထူကိုယ်ထ');
            })->count();
        $latestDate = Students::latest('created_at')->value('created_at');
        $data = [
            'studentData' => $studentData,
            'schoolOrganizationCounts1' => $schoolOrganizationCounts1,
            'schoolOrganizationCounts2' => $schoolOrganizationCounts2,
            'schoolOrganizationCounts3' => $schoolOrganizationCounts3,
            'latestDate' => $latestDate,
            'level1Count' => $level1Count,
            'level2Count' => $level2Count,
            'level3Count' => $level3Count
        ];
        return $data;
    }
    public function getStudentsByLevel($level)
    {
        $org1Students = $this->studentBaseQuery()->whereHas('schoolInfo', function ($query) use ($level) {
            $query->where('school_organization', 'ဦးစီးဌာန')->where('level', $level);
        })->count();
        $org2Students = $this->studentBaseQuery()->whereHas('schoolInfo', function ($query) use ($level) {
            $query->where('school_organization', 'တိုင်းဒေသကြီးအစိုးရ')->where('level', $level);
        })->count();
        $org3Students = $this->studentBaseQuery()->whereHas('schoolInfo', function ($query) use ($level) {
            $query->where('school_organization', 'ကိုယ်ထူကိုယ်ထ')->where('level', $level);
        })->count();
        return  response()->json([
            'org1Students' => $org1Students,
            'org2Students' => $org2Students,
            'org3Students' => $org3Students,
        ]);
    }

    public function getMultiChartData()
    {
        $level1Data = $this->getStudentsByLevel('level-1')->getData(true);
        $level2Data = $this->getStudentsByLevel('level-2')->getData(true);
        $level3Data = $this->getStudentsByLevel('level-3')->getData(true);
        return [
            'level1Data' => $level1Data,
            'level2Data' => $level2Data,
            'level3Data' => $level3Data,
        ];
    }

    public function getStudentGenderChartData()
    {
        $maleCount = $this->studentBaseQuery()->where('gender', 'ကျား')->count();
        $femaleCount = $this->studentBaseQuery()->where('gender', 'မ')->count();
        $noviceCount = $this->studentBaseQuery()->where('gender', 'ကိုရင်')->count();
        $nunCount = $this->studentBaseQuery()->where('gender', 'သီလရှင်')->count();
        $data = [
            'maleCount' => $maleCount,
            'femaleCount' => $femaleCount,
            'noviceCount' => $noviceCount,
            'nunCount' => $nunCount,
        ];
        return response()->json($data);
    }
}
