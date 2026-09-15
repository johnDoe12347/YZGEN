<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use App\Traits\SchoolSession;
use App\Interfaces\SchoolSessionInterface;
use App\Interfaces\SchoolClassInterface;
use App\Repositories\UserRepository;
use App\Repositories\DailyCprRepository;
use App\Repositories\MonthlyCprRepository;
use App\Repositories\QuarlyCprRepository;
use App\Models\AssessmentCriteria;
use App\Models\Attendance;
use App\Models\ChapterEndType;
use App\Models\PersonalType;
use App\Models\User;
use App\Interfaces\AverageGradeCalculationInterface;
use App\Repositories\AverageGradeCalculationRepository;
use Carbon\Carbon;

class ExportCprController extends Controller
{
    use SchoolSession;

    protected $schoolSessionRepository;
    protected $schoolClassRepository;
    protected $userRepository;
    protected $dailyCprRepo;
    protected $monthlyCprRepo;
    protected $quarlyCprRepo;
    protected $averageGradeCalculationService;

    public function __construct(
        SchoolSessionInterface $schoolSessionRepository,
        SchoolClassInterface $schoolClassRepository,
        UserRepository $userRepository,
        DailyCprRepository $dailyCprRepo,
        MonthlyCprRepository $monthlyCprRepo,
        QuarlyCprRepository $quarlyCprRepo,
        AverageGradeCalculationRepository $averageGradeCalculation
    ) {
        $this->schoolSessionRepository = $schoolSessionRepository;
        $this->schoolClassRepository = $schoolClassRepository;
        $this->userRepository = $userRepository;
        $this->dailyCprRepo = $dailyCprRepo;
        $this->monthlyCprRepo = $monthlyCprRepo;
        $this->quarlyCprRepo = $quarlyCprRepo;
        $this->averageGradeCalculationService = $averageGradeCalculation;
    }

    public function index($id, Request $request)
    {
        $current_session_id = $this->getSchoolCurrentSession();
        //Daily Cpr
        $studentId = $id;
        $dailyFromDate  = $request->query('daily_from_date', now()->toDateString());
        $dailyToDate    = $request->query('daily_to_date', now()->toDateString());
        $dailyCprs    = $this->dailyCprRepo->getFilteredRecordsByStudent($studentId, $dailyFromDate, $dailyToDate);
        $school_classes = $this->schoolClassRepository->getAllBySessionAndStudent($current_session_id, $studentId);
        $assessmentCriteria = AssessmentCriteria::all();
        $dates = $dailyCprs->pluck('recorded_at')->map(fn($d) => date('Y-m-d', strtotime($d)))->unique()->values();
        $subjectTeachers = $dailyCprs->pluck('coursed_teacher_id')->unique()->values();
        $dailyGrades = [];
        foreach ($subjectTeachers as $subjectTeacher) {
            foreach ($dates as $date) {
                $row['date'] = $date;
                foreach ($assessmentCriteria as $criteria) {
                    $cpr = $dailyCprs->first(function ($item) use ($date, $criteria, $subjectTeacher) {
                        return Carbon::parse($item->recorded_at)->toDateString() === $date && $item->assessment_criteria_id == $criteria->id && $item->coursed_teacher_id == $subjectTeacher;
                    });
                    $row[$criteria->criteria_name] = $cpr?->grade ?? '-';
                }
                $dailyGrades[] = $row;
            }
        }
        // --- Monthly CPR ---
        $months = [
            6 => 'June',
            7 => 'July',
            8 => 'August',
            9 => 'September',
            10 => 'October',
            11 => 'November',
            12 => 'December',
            1 => 'January',
            2 => 'February'
        ];
        $month          = $request->query('month');
        $monthlyCprs    = $this->monthlyCprRepo->getMonthlyCprsByStudentId($month, $studentId,);
        // dd($monthlyCprs);
        $criteria       = AssessmentCriteria::orderBy('display_order')->get();
        $monthlyAverageGrades = [];
        // foreach($monthlyCprs as )
        $monthlyGrade = [];
        foreach ($criteria as $crit) {
            $grades = [];
            foreach ($months as $monthNum => $monthName) {
                $cpr = $monthlyCprs->firstWhere(function ($item) use ($crit, $monthNum) {
                    return $item->criteria_id == $crit->id && (int)date('m', strtotime($item->assessment_month)) === $monthNum;
                });
                $grades[$monthName] = $cpr?->grade ?? '-';
            }
            $monthlyGrade[] = [
                'criteria' => $crit->criteria_name,
                'grades' => $grades,
                'average_grade' => $this->majorityGradeFromArray(array_values($grades))
            ];
        }
        // dd($monthlyGrade);
        // --- Quarterly CPR ---
        $chapterEndType = $request->query('chapter_end_type_id');
        $quarlyCprs     = $this->quarlyCprRepo->getQuarlyCprByType($chapterEndType, $current_session_id, $studentId);
        // dd($quarlyCprs);
        $chapterEndTypes = ChapterEndType::orderBy('display_order')->get();
        $attendancePercentages = [];
        $currentYear = date('Y');
        $nextYear = $currentYear + 1;
        // dd($nextYear);
        foreach ($chapterEndTypes as $type) {
            switch ($type->chapter_end_name) {
                case 'Chapter End Test 1':
                    $fromDate = $currentYear . '-06-01';
                    $toDate   = $currentYear . '-07-31';
                    $totalDays = 60;
                    break;
                case 'Midterm Test':
                    $fromDate = $currentYear . '-08-01';
                    $toDate   = $currentYear . '-09-30';
                    $totalDays = 61;
                    break;
                case 'Chapter End Test 2':
                    $fromDate = $currentYear . '-10-01';
                    $toDate   = $currentYear . '-11-30';
                    $totalDays = 61;
                    break;
                case 'Year End Test':
                    $fromDate = $currentYear . '-12-01';
                    $toDate   = $nextYear . '-02-28';
                    $totalDays = 90;
                    break;
                default:
                    $fromDate = null;
                    $toDate   = null;
                    $totalDays = 0;
            }
            if ($fromDate && $toDate) {
                $presentAttendance = Attendance::where('student_id', $studentId)
                    ->where('session_id', $current_session_id)
                    ->whereBetween('attendanced_date', [$fromDate, $toDate])
                    ->where('status', 'present')
                    ->count();

                // dd($presentAttendance);
                $attendancePercentages[$type->id] = $totalDays > 0
                    ? round(($presentAttendance / $totalDays) * 100, 2)
                    : 0;
            } else {
                $attendancePercentages[$type->id] = 0;
            }
        }
        // $presentAttendance = Attendance::where('student_id', $studentId)
        //     ->where('session_id', $current_session_id)
        //     ->whereBetween('attendanced_date', ['2025-06-01', '2025-07-31'])
        //     ->where('status', 'present')
        //     ->count();
        // $total = 60;
        // $calculateAttendance = ($presentAttendance / $total) * 100;
        // dd($calculateAttendance);
        $student = User::findOrFail($studentId);
        return view('exportCpr.index', [
            'school_classes' => $school_classes,
            'student' => $student,
            // Daily
            'daily_cprs' => $dailyGrades,
            'student_id' => $studentId,
            'daily_from_date' => $dailyFromDate,
            'daily_to_date' => $dailyToDate,
            'assessment_criteria' => $assessmentCriteria,

            // Monthly
            'monthly_cprs' => $monthlyCprs,
            'month' => $month,
            'criteria' => $criteria,
            'months' => $months,
            'monthlyGrade' => $monthlyGrade,
            'from_date' => $fromDate,
            'to_date' => $toDate,

            // Quarterly
            'quarly_cprs' => $quarlyCprs,
            'chapter_end_types' => $chapterEndTypes,
            'chapter_end_type_id' => $chapterEndType,
            'attendancePercentages' => $attendancePercentages,
        ]);
    }

    public function printDaily($id, Request $request)
    {
        $studentId = $id;
        $current_session_id = $this->getSchoolCurrentSession();
        $fromDate  = $request->query('from_date');
        $toDate    = $request->query('to_date');
        $school_classes = $this->schoolClassRepository->getAllBySessionAndStudent($current_session_id, $studentId);
        $dailyCprs = $this->dailyCprRepo->getFilteredRecordsByStudent($studentId, $fromDate, $toDate);
        $assessmentCriteria = AssessmentCriteria::all();
        $dates = $dailyCprs->pluck('recorded_at')->map(fn($d) => date('Y-m-d', strtotime($d)))->unique()->values();
        $subjectTeachers = $dailyCprs->pluck('coursed_teacher_id')->unique()->values();
        $dailyGrades = [];
        foreach ($subjectTeachers as $subjectTeacher) {
            foreach ($dates as $date) {
                $row = [];
                $row['date'] = $date;
                foreach ($assessmentCriteria as $criteria) {
                    $cpr = $dailyCprs->first(function ($item) use ($date, $criteria, $subjectTeacher) {
                        return Carbon::parse($item->recorded_at)->toDateString() === $date && $item->assessment_criteria_id == $criteria->id && $item->coursed_teacher_id == $subjectTeacher;
                    });
                    $row[$criteria->criteria_name] = $cpr?->grade ?? '-';
                }
                $dailyGrades[] = $row;
            }
        }
        $student = User::findOrFail($studentId);
        return view('exportCpr.print-daily', compact('student', 'dailyGrades', 'assessmentCriteria', 'fromDate', 'toDate', 'school_classes'));
    }

    public function printMonthly($id, Request $request)
    {
        $months = [
            6 => 'June',
            7 => 'July',
            8 => 'August',
            9 => 'September',
            10 => 'October',
            11 => 'November',
            12 => 'December',
            1 => 'January',
            2 => 'February'
        ];
        $current_session_id = $this->getSchoolCurrentSession();
        $month = $request->query('month');
        $monthlyCprs = $this->monthlyCprRepo->getMonthlyCprsByStudentId($month, $id);
        $criteria = AssessmentCriteria::orderBy('display_order')->get();
        $school_classes = $this->schoolClassRepository->getAllBySessionAndStudent($current_session_id, $id);

        $monthlyGrade = [];
        foreach ($criteria as $crit) {
            $grades = [];
            foreach ($months as $monthNum => $monthName) {
                $cpr = $monthlyCprs->firstWhere(function ($item) use ($crit, $monthNum) {
                    return $item->criteria_id == $crit->id && (int)date('m', strtotime($item->assessment_month)) === $monthNum;
                });
                $grades[$monthName] = $cpr?->grade ?? '-';
            }
            $monthlyGrade[] = [
                'criteria' => $crit->criteria_name,
                'grades' => $grades,
            ];
        }

        $student = User::findOrFail($id);

        return view('exportCpr.print-monthly', compact('student', 'monthlyGrade', 'months', 'school_classes'));
    }

    public function printQuarterly($id, Request $request)
    {
        $current_session_id = $this->getSchoolCurrentSession();
        $chapterEndType = $request->query('chapter_end_type_id');
        $school_classes = $this->schoolClassRepository->getAllBySessionAndStudent($current_session_id, $id);
        $quarlyCprs = $this->quarlyCprRepo->getQuarlyCprByType($chapterEndType, $current_session_id, $id);
        $chapterEndTypes = ChapterEndType::orderBy('display_order')->get();
        $attendancePercentages = [];
        foreach ($chapterEndTypes as $type) {
            switch ($type->chapter_end_name) {
                case 'Chapter End Test 1':
                    $fromDate = '2025-06-01';
                    $toDate   = '2025-07-31';
                    $totalDays = 60;
                    break;
                case 'Midterm Test':
                    $fromDate = '2025-08-01';
                    $toDate   = '2025-09-30';
                    $totalDays = 61;
                    break;
                case 'Chapter End Test 2':
                    $fromDate = '2025-10-01';
                    $toDate   = '2025-11-30';
                    $totalDays = 61;
                    break;
                case 'Year End Test':
                    $fromDate = '2025-12-01';
                    $toDate   = '2026-02-28';
                    $totalDays = 90;
                    break;
                default:
                    $fromDate = null;
                    $toDate   = null;
                    $totalDays = 0;
            }
            if ($fromDate && $toDate) {
                $presentAttendance = Attendance::where('student_id', $id)
                    ->where('session_id', $current_session_id)
                    ->whereBetween('attendanced_date', [$fromDate, $toDate])
                    ->where('status', 'present')
                    ->count();
                $attendancePercentages[$type->id] = $totalDays > 0
                    ? round(($presentAttendance / $totalDays) * 100, 2)
                    : 0;
            } else {
                $attendancePercentages[$type->id] = 0;
            }
        }
        $student = User::findOrFail($id);
        $showMarks = $request->query('show_marks', 0);
        return view('exportCpr.print-quarterly', compact('student', 'quarlyCprs', 'chapterEndTypes', 'chapterEndType', 'school_classes', 'attendancePercentages', 'showMarks'));
    }

    protected function getExamDateRange($examType)
    {

        if ($examType === 'Chapter End Test 1') {
            return ['2025-06-01', '2025-07-31'];
        }

        if ($examType === 'Midterm Test') {
            return ['2025-08-01', '2025-09-30'];
        }

        if ($examType === 'Chapter End Test 2') {
            return ['2025-10-01', '2025-11-30'];
        }

        if ($examType === 'Year End Test') {
            return ['2025-12-01', '2026-02-28'];
        }

        return [null, null];
    }

    /**
     * Return the most frequent grade from an array of grades.
     * If there's a tie, choose the highest grade by priority A > B > C > D.
     */
    private function majorityGradeFromArray(array $grades): string
    {
        // filter out '-' values
        $grades = array_filter($grades, function ($grade) {
            return in_array($grade, ['A', 'B', 'C', 'D']);
        });

        // if no valid grades left, return empty string
        if (empty($grades)) {
            return '';
        }
        $counts = array_count_values($grades);
        $maxCount = max($counts);

        // find candidates that have the max count
        $candidates = array_keys(array_filter($counts, function ($v) use ($maxCount) {
            return $v === $maxCount;
        }));

        // priority order
        $priority = ['A', 'B', 'C', 'D'];

        // pick highest priority among candidates
        foreach ($priority as $p) {
            if (in_array($p, $candidates, true)) {
                return $p;
            }
        }

        // fallback (shouldn't happen)
        return $candidates[0] ?? '';
    }
}
