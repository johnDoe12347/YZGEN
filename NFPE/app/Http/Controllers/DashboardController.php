<?php

namespace App\Http\Controllers;

use App\Models\SchoolInfo;
use App\Models\Students;
use Illuminate\Support\Facades\DB;
use App\Traits\SchoolSession;

use function Symfony\Component\Translation\t;

class DashboardController extends Controller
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
        if ($loginUser->role === 'DistinctUserRole') {
            $query->whereHas('schoolInfo.regionState', function ($q) use ($loginUser) {
                $q->where('distinct_id', $loginUser->distinct_geo);
            });
        }
        if ($current_school_session_id) {
            $query->whereHas('promotions', function ($q) use ($current_school_session_id) {
                $q->where('session_id', $current_school_session_id);
            });
        }
        return $query;
    }
    public function index()
    {
        $data = $this->getStudentData();
        $latestDate = $data['latestDate'];
        $studentData = $data['studentData'];
        $schoolOrganizationCounts1 = $data['schoolOrganizationCounts1'];
        $schoolOrganizationCounts2 = $data['schoolOrganizationCounts2'];
        $schoolOrganizationCounts3 = $data['schoolOrganizationCounts3'];
        $percentageOrg1 = $data['percentageOrg1'];
        $percentageOrg2 = $data['percentageOrg2'];
        $percentageOrg3 = $data['percentageOrg3'];
        // dd($studentData);
        // $level1Students = $this->getLevel1Students();
        // $level2Students = $this->getLevel2Students();
        // $level1StudentsOrg1 = $level1Students['org1Students'];
        // $level1StudentsOrg2 = $level1Students->original['org2Students'];
        // $level1StudentsOrg3 = $level1Students->original['org3Students'];
        // $level2StudentsOrg1 = $level2Students->original['org1Students'];
        // $level2StudentsOrg2 = $level2Students->original['org2Students'];
        // $level2StudentsOrg3 = $level2Students->original['org3Students'];
        // dd($level1Students, $level2Students);
        // dd($schoolOrganizationCounts);
        // return response()->json(['notices'=>$notices->data]);
        return view('dashboard', compact('studentData', 'schoolOrganizationCounts1', 'schoolOrganizationCounts2', 'schoolOrganizationCounts3', 'percentageOrg1', 'percentageOrg2', 'percentageOrg3', 'latestDate'));
    }

    public function getStudentpercentageForDonutChart()
    {
        $data = $this->getStudentData();
        return $response = [
            'percentageOrg1' => $data['percentageOrg1'],
            'percentageOrg2' => $data['percentageOrg2'],
            'percentageOrg3' => $data['percentageOrg3'],
        ];
    }

    public function getStudentData()
    {
        $studentData = $this->studentBaseQuery()->count();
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
        $percentageOrg1 = $studentData > 0 ? number_format(($schoolOrganizationCounts1 / $studentData) * 100, 2) : 0;
        $percentageOrg2 = $studentData > 0 ? number_format(($schoolOrganizationCounts2 / $studentData) * 100, 2) : 0;
        $percentageOrg3 = $studentData > 0 ? number_format(($schoolOrganizationCounts3 / $studentData) * 100, 2) : 0;
        $latestDate = Students::latest('created_at')->value('created_at');
        $data = [
            'studentData' => $studentData,
            'schoolOrganizationCounts1' => $schoolOrganizationCounts1,
            'schoolOrganizationCounts2' => $schoolOrganizationCounts2,
            'schoolOrganizationCounts3' => $schoolOrganizationCounts3,
            'percentageOrg1' => $percentageOrg1,
            'percentageOrg2' => $percentageOrg2,
            'percentageOrg3' => $percentageOrg3,
            'latestDate' => $latestDate,
        ];
        return $data;
    }
    public function getLevel1Students()
    {
        $org1Students = $this->studentBaseQuery()->whereHas('schoolInfo', function ($query) {
            $query->where('school_organization', 'ဦးစီးဌာန')->where('level', 'level-1');
        })->count();
        $org2Students = $this->studentBaseQuery()->whereHas('schoolInfo', function ($query) {
            $query->where('school_organization', 'တိုင်းဒေသကြီးအစိုးရ')->where('level', 'level-1');
        })->count();
        $org3Students = $this->studentBaseQuery()->whereHas('schoolInfo', function ($query) {
            $query->where('school_organization', 'ကိုယ်ထူကိုယ်ထ')->where('level', 'level-1');
        })->count();
        // // dd($org1Students, $org2Students, $org3Students);
        // $percentageOrg1 = $org1Students > 0 ? round(($org1Students / ($org1Students + $org2Students + $org3Students)) * 100) : 0;
        // $percentageOrg2 = $org2Students > 0 ? round(($org2Students / ($org1Students + $org2Students + $org3Students)) * 100) : 0;
        // $percentageOrg3 = $org3Students > 0 ? round(($org3Students / ($org1Students + $org2Students + $org3Students)) * 100) : 0;
        return  response()->json([
            'org1Students' => $org1Students,
            'org2Students' => $org2Students,
            'org3Students' => $org3Students,
            // 'percentageOrg1' => $percentageOrg1,
            // 'percentageOrg2' => $percentageOrg2,
            // 'percentageOrg3' => $percentageOrg3,
        ]);
    }

    public function getLevel2Students()
    {
        $org1Students = $this->studentBaseQuery()->whereHas('schoolInfo', function ($query) {
            $query->where('school_organization', 'ဦးစီးဌာန')->where('level', 'level-2');
        })->count();
        $org2Students = $this->studentBaseQuery()->whereHas('schoolInfo', function ($query) {
            $query->where('school_organization', 'တိုင်းဒေသကြီးအစိုးရ')->where('level', 'level-2');
        })->count();
        $org3Students = $this->studentBaseQuery()->whereHas('schoolInfo', function ($query) {
            $query->where('school_organization', 'ကိုယ်ထူကိုယ်ထ')->where('level', 'level-2');
        })->count();
        // // dd($org1Students, $org2Students, $org3Students);
        // $percentageOrg1 = $org1Students > 0 ? round(($org1Students / ($org1Students + $org2Students + $org3Students)) * 100) : 0;
        // $percentageOrg2 = $org2Students > 0 ? round(($org2Students / ($org1Students + $org2Students + $org3Students)) * 100) : 0;
        // $percentageOrg3 = $org3Students > 0 ? round(($org3Students / ($org1Students + $org2Students + $org3Students)) * 100) : 0;
        return response()->json([
            'org1Students' => $org1Students,
            'org2Students' => $org2Students,
            'org3Students' => $org3Students,
            // 'percentageOrg1' => $percentageOrg1,
            // 'percentageOrg2' => $percentageOrg2,
            // 'percentageOrg3' => $percentageOrg3,
        ]);
    }

    public function getLevel3Students()
    {
        $org1Students = $this->studentBaseQuery()->whereHas('schoolInfo', function ($query) {
            $query->where('school_organization', 'ဦးစီးဌာန')->where('level', 'level-3');
        })->count();
        $org2Students = $this->studentBaseQuery()->whereHas('schoolInfo', function ($query) {
            $query->where('school_organization', 'တိုင်းဒေသကြီးအစိုးရ')->where('level', 'level-3');
        })->count();
        $org3Students = $this->studentBaseQuery()->whereHas('schoolInfo', function ($query) {
            $query->where('school_organization', 'ကိုယ်ထူကိုယ်ထ')->where('level', 'level-3');
        })->count();
        // // dd($org1Students, $org2Students, $org3Students);
        // $percentageOrg1 = $org1Students > 0 ? round(($org1Students / ($org1Students + $org2Students + $org3Students)) * 100) : 0;
        // $percentageOrg2 = $org2Students > 0 ? round(($org2Students / ($org1Students + $org2Students + $org3Students)) * 100) : 0;
        // $percentageOrg3 = $org3Students > 0 ? round(($org3Students / ($org1Students + $org2Students + $org3Students)) * 100) : 0;
        return response()->json([
            'org1Students' => $org1Students,
            'org2Students' => $org2Students,
            'org3Students' => $org3Students,
            // 'percentageOrg1' => $percentageOrg1,
            // 'percentageOrg2' => $percentageOrg2,
            // 'percentageOrg3' => $percentageOrg3,
        ]);
    }

    public function getMultiChartData()
    {
        $level1Data = $this->getLevel1Students()->getData(true);
        $level2Data = $this->getLevel2Students()->getData(true);
        $level3Data = $this->getLevel3Students()->getData(true);
        return [
            'level1Data' => $level1Data,
            'level2Data' => $level2Data,
            'level3Data' => $level3Data,
        ];
    }

    public function getTownshipsCountByOrganization()
    {
        // $townshipsCount = SchoolInfo::select('township_id', DB::raw('count(*) as total'))
        //     ->groupBy('township_id')
        //     ->get();
        $loginUser = auth()->user();
        //check login user role and filter by distinct or township
        if ($loginUser->role === 'Admin') {
            $townshipsCountOrg1 = SchoolInfo::select(
                'school_organization',
                DB::raw('COUNT(DISTINCT township_id) AS township_count')
            )
                ->where('school_organization', 'ဦးစီးဌာန')
                ->groupBy('school_organization')
                ->get();

            $townshipsCountOrg2 = SchoolInfo::select(
                'school_organization',
                DB::raw('COUNT(DISTINCT township_id) AS township_count')
            )
                ->where('school_organization', 'တိုင်းဒေသကြီးအစိုးရ')
                ->groupBy('school_organization')
                ->get();

            $townshipsCountOrg3 = SchoolInfo::select(
                'school_organization',
                DB::raw('COUNT(DISTINCT township_id) AS township_count')
            )
                ->where('school_organization', 'ကိုယ်ထူကိုယ်ထ')
                ->groupBy('school_organization')
                ->get();
        } elseif ($loginUser->role === 'DistinctUserRole') {
            $townshipsCountOrg1 = SchoolInfo::select(
                'school_organization',
                DB::raw('COUNT(DISTINCT township_id) AS township_count')
            )
                ->where('school_organization', 'ဦးစီးဌာန')
                ->where('distinct_id', $loginUser->distinct_geo)
                ->groupBy('school_organization')
                ->get();

            $townshipsCountOrg2 = SchoolInfo::select(
                'school_organization',
                DB::raw('COUNT(DISTINCT township_id) AS township_count')
            )
                ->where('school_organization', 'တိုင်းဒေသကြီးအစိုးရ')
                ->where('distinct_id', $loginUser->distinct_geo)
                ->groupBy('school_organization')
                ->get();

            $townshipsCountOrg3 = SchoolInfo::select(
                'school_organization',
                DB::raw('COUNT(DISTINCT township_id) AS township_count')
            )
                ->where('school_organization', 'ကိုယ်ထူကိုယ်ထ')
                ->where('distinct_id', $loginUser->distinct_geo)
                ->groupBy('school_organization')
                ->get();
        } else if ($loginUser->role === 'TownshipUserRole') {
            $townshipsCountOrg1 = SchoolInfo::select(
                'school_organization',
                DB::raw('COUNT(DISTINCT township_id) AS township_count')
            )
                ->where('school_organization', 'ဦးစီးဌာန')
                ->where('township_id', $loginUser->township_id)
                ->groupBy('school_organization')
                ->get();

            $townshipsCountOrg2 = SchoolInfo::select(
                'school_organization',
                DB::raw('COUNT(DISTINCT township_id) AS township_count')
            )
                ->where('school_organization', 'တိုင်းဒေသကြီးအစိုးရ')
                ->where('township_id', $loginUser->township_id)
                ->groupBy('school_organization')
                ->get();

            $townshipsCountOrg3 = SchoolInfo::select(
                'school_organization',
                DB::raw('COUNT(DISTINCT township_id) AS township_count')
            )
                ->where('school_organization', 'ကိုယ်ထူကိုယ်ထ')
                ->where('township_id', $loginUser->township_id)
                ->groupBy('school_organization')
                ->get();
        }
        $data = [
            'townshipsCountOrg1' => $townshipsCountOrg1->first()->township_count ?? 0,
            'townshipsCountOrg2' => $townshipsCountOrg2->first()->township_count ?? 0,
            'townshipsCountOrg3' => $townshipsCountOrg3->first()->township_count ?? 0,
            // 'maxCount' => $maxCount,
        ];
        // dd($data);
        return response()->json($data);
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
