<?php

namespace App\Http\Controllers;

use App\Exports\GrandTotalExcel;
use App\Models\SchoolInfo;
use App\Models\Students;
use Illuminate\Http\Request;
use App\Traits\SchoolSession;
use app\Models\SchoolSession as ModelSchoolSession;
use App\Interfaces\ReportInterface;
use Carbon\Carbon;
use App\Models\RegionState;
use App\Models\Distinct;
use App\Models\Township;
use App\Interfaces\StudentsInterface;
use App\Exports\ReportexportExcel;
use App\Exports\ReportCampExcel;
use App\Exports\InactiveStudentsExport;
use App\Helpers\NumberHelper;
use Maatwebsite\Excel\Facades\Excel;

class ReportController extends Controller
{
    use SchoolSession;
    protected $reportRepository;
    protected $students;

    public function __construct(ReportInterface $reportRepository, StudentsInterface $students)
    {
        $this->reportRepository = $reportRepository;
        $this->students = $students;
    }

    public function studentsReportList(Request $request)
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        $reports = $this->reportRepository->getStudentsReportList($request, $current_school_session_id);

        return view('report.student-report', compact('reports'));
    }
    public function campsReportList(Request $request)
    {
        $schools = $this->reportRepository->getCampsReportList($request);
        // Implement camp report logic here
        return view('report.camp-report', compact('schools'));
    }

    // print for camp report
    public function campPrint(Request $request)
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        $schools = $this->reportRepository->getCampsReportList($request, true);
        $session_year = ModelSchoolSession::where('id', $current_school_session_id)->value('session_name');
        return view('report.camp-print', [
            'schools' => $schools,
            'session_year' => $session_year,
            'from_date' => $request->from_date,
            'to_date' => $request->to_date
        ]);
    }

    //student print
    public function studentPrint(Request $request)
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        $students = $this->reportRepository->getStudentsReportList($request, $current_school_session_id, true);
        $session_year = ModelSchoolSession::where('id', $current_school_session_id)->value('session_name');
        return view('report.student-print', [
            'students' => $students,
            'session_year' => $session_year,
            'from_date' => $request->from_date,
            'to_date' => $request->to_date
        ]);
    }

    public function inactiveStudentList(Request $request)
    {
        $regionsStates = RegionState::all();
        $distincts = Distinct::all();
        $townships = Township::all();
        $current_school_session_id = $this->getSchoolCurrentSession();
        $students = $this->students->getInactiveStudent($request, $current_school_session_id);
        $organizations = SchoolInfo::all()->pluck('school_organization')->unique();
        $levels = Students::select('level')->distinct()->orderBy('level', 'asc')->get()->pluck('level');
        // Map over the items inside the paginator
        $students->getCollection()->transform(function ($student) {
            $student->age = $student->dob ? Carbon::parse($student->dob)->age : null;
            return $student;
        });
        return view('report.inactive-students', compact('students', 'organizations', 'regionsStates', 'distincts', 'townships', 'levels'));
    }

    public function inactiveStudentListPrint(Request $request)
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        $students = $this->students->getInactiveStudent($request, $current_school_session_id, true);
        $session_year = ModelSchoolSession::where('id', $current_school_session_id)->value('session_name');
        return view('report.inactive-student-print', [
            'students' => $students,
            'session_year' => $session_year,
            'from_date' => $request->from_date,
            'to_date' => $request->to_date
        ]);
    }
    public function printInactiveSchools(Request $request)
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        $query = SchoolInfo::where('is_inactive', 1);
        if ($request->school_organization) {
            $query->where('school_organization', $request->school_organization);
        }
        $schools = $query->with(['regionState', 'distinct', 'township'])->paginate(10);
        $session_year = ModelSchoolSession::where('id', $current_school_session_id)->value('session_name');
        return view('report.inactive-school-print', [
            'schools' => $schools,
            'session_year' => $session_year,
        ]);
    }

    public function reportStudentexportExcelFile(Request $request)
    {
        $current_session_id = $this->getSchoolCurrentSession();
        $current_school_session_name = \App\Models\SchoolSession::where('id', $current_session_id)->value('session_name');
        if (app()->getLocale() == 'mm') {
            $session_year = NumberHelper::ConvertNoEngToMm($current_school_session_name);
        } else {
            $session_year = $current_school_session_name;
        }
        $from_date = null;
        $to_date = null;
        if ($request->filled('from_date')) {
            $from_date_carbon = Carbon::createFromFormat('d-m-Y', $request->from_date);
            $from_date = $from_date_carbon->format('d-m-Y');

            if (app()->getLocale() == 'mm') {
                $from_date = NumberHelper::ConvertNoEngToMm($from_date);
            }
        }

        if ($request->filled('to_date')) {
            $to_date_carbon = Carbon::createFromFormat('d-m-Y', $request->to_date);

            $to_date = $to_date_carbon->format('d-m-Y');

            if (app()->getLocale() == 'mm') {
                $to_date = NumberHelper::ConvertNoEngToMm($to_date);
            }
        }

        // get all students (no pagination)
        $students = $this->reportRepository->getStudentsReportList(
            $request,
            $current_session_id,
            true
        );

        return Excel::download(
            new ReportexportExcel($students, $session_year, $from_date, $to_date),
            'students-report.xlsx'
        );
    }

    public function reportCampexportExcelFile(Request $request)
    {
        $current_session_id = $this->getSchoolCurrentSession();
        $current_school_session_name = \App\Models\SchoolSession::where('id', $current_session_id)->value('session_name');
        if (app()->getLocale() == 'mm') {
            $session_year = NumberHelper::ConvertNoEngToMm($current_school_session_name);
        } else {
            $session_year = $current_school_session_name;
        }
        $from_date = null;
        $to_date = null;
        if ($request->filled('from_date')) {
            $from_date_carbon = Carbon::createFromFormat('d-m-Y', $request->from_date);
            $from_date = $from_date_carbon->format('d-m-Y');
            if (app()->getLocale() == 'mm') {
                $from_date = NumberHelper::ConvertNoEngToMm($from_date);
            }
        }
        if ($request->filled('to_date')) {
            $to_date_carbon = Carbon::createFromFormat('d-m-Y', $request->to_date);
            $to_date = $to_date_carbon->format('d-m-Y');
            if (app()->getLocale() == 'mm') {
                $to_date = NumberHelper::ConvertNoEngToMm($to_date);
            }
        }
        // get all camps (no pagination)
        $camps = $this->reportRepository->getCampsReportList($request, $current_session_id, true);
        return Excel::download(
            new ReportCampExcel($camps, $session_year, $from_date, $to_date),
            'camps-report.xlsx'
        );
    }

    public function reportInactivestudentExcel(Request $request)
    {
        $current_session_id = $this->getSchoolCurrentSession();

        $current_school_session_name = \App\Models\SchoolSession::where('id', $current_session_id)->value('session_name');

        if (app()->getLocale() == 'mm') {
            $session_year = NumberHelper::ConvertNoEngToMm($current_school_session_name);
        } else {
            $session_year = $current_school_session_name;
        }

        // get all inactive students (no pagination)
        $students = $this->students->getInactiveStudent($request, $current_session_id, true);

        return Excel::download(
            new InactiveStudentsExport($students, $session_year),
            'inactivestudents-report.xlsx'
        );
    }

    public function grandTotalList(Request $request)
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        $grands = $this->reportRepository->getGrandTotalReport($request, $current_school_session_id);

        return view('report.grandTotalList', compact('grands'));
    }

    public function grandTotalExcel(Request $request)
    {
        $current_session_id = $this->getSchoolCurrentSession();
        $current_school_session_name = \App\Models\SchoolSession::where('id', $current_session_id)
            ->value('session_name');

        // Session year
        $session_year = app()->getLocale() == 'mm'
            ? \App\Helpers\NumberHelper::ConvertNoEngToMm($current_school_session_name)
            : $current_school_session_name;

        // Handle month separately
        $monthValue = $request->month ?? date('Y-m'); // default current month
        [$year, $monthNumber] = explode('-', $monthValue); // Corrected here

        $months = [
            '01' => 'ဇန်နဝါရီ',
            '02' => 'ဖေဖော်ဝါရီ',
            '03' => 'မတ်',
            '04' => 'ဧပြီ',
            '05' => 'မေ',
            '06' => 'ဇွန်',
            '07' => 'ဇူိုင်',
            '08' => 'ဩဂုတ်',
            '09' => 'စက်တင်ဘာ',
            '10' => 'အောက်တိုဘာ',
            '11' => 'နိုဝင်ဘာ',
            '12' => 'ဒီဇင်ဘာ'
        ];

        $month = app()->getLocale() == 'mm'
            ? ($months[$monthNumber] ?? '')
            : date('F', strtotime($monthValue . '-01'));

        // Get the report data
        $grandTotal = $this->reportRepository->getGrandTotalReport($request, $current_session_id, true);

        // Map the collection to only include A–J fields
        $totals = collect($grandTotal)->map(function ($row) {
            return [
                'region_id' => $row->region_id,
                'region_name' => $row->region_name,
                'district_id' => $row->district_id,
                'distinct_name' => $row->distinct_name,
                'township_id' => $row->township_id,
                'township_name' => $row->township_name,
                'camp_id' => $row->camp_id,
                'camp_name' => $row->camp_name,
                'level1_count' => $row->level1_count,
                'level2_count' => $row->level2_count,
                'level3_count' => $row->level3_count,
                'total' => $row->level1_count + $row->level2_count + $row->level3_count,
                'school_organization' => $row->school_organization,
            ];
        });

        return Excel::download(
            new GrandTotalExcel($totals, $session_year, $month, $year),
            'grand-total-report.xlsx'
        );
    }

    public function grandTotalPrint(Request $request)
    {
        $current_session_id = $this->getSchoolCurrentSession();
        $current_school_session_name = \App\Models\SchoolSession::where('id', $current_session_id)
            ->value('session_name');

        // Session year
        $session_year = app()->getLocale() == 'mm'
            ? \App\Helpers\NumberHelper::ConvertNoEngToMm($current_school_session_name)
            : $current_school_session_name;

        // Handle month separately
        $monthValue = $request->month ?? date('Y-m'); // default current month
        [$year, $monthNumber] = explode('-', $monthValue); // Corrected here

        $months = [
            '01' => 'ဇန်နဝါရီ',
            '02' => 'ဖေဖော်ဝါရီ',
            '03' => 'မတ်',
            '04' => 'ဧပြီ',
            '05' => 'မေ',
            '06' => 'ဇွန်',
            '07' => 'ဇူိုင်',
            '08' => 'ဩဂုတ်',
            '09' => 'စက်တင်ဘာ',
            '10' => 'အောက်တိုဘာ',
            '11' => 'နိုဝင်ဘာ',
            '12' => 'ဒီဇင်ဘာ'
        ];

        $month = app()->getLocale() == 'mm'
            ? ($months[$monthNumber] ?? '')
            : date('F', strtotime($monthValue . '-01'));

        $grands = $this->reportRepository->getGrandTotalReport($request, $current_session_id, true);

        return view('report.grandTotalPrint', compact('grands', 'session_year', 'month', 'year'));
    }
}
