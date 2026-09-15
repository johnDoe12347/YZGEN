<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use App\Traits\SchoolSession;
use App\Interfaces\SchoolSessionInterface;
use App\Interfaces\UserInterface;
use App\Repositories\UserRepository;
use App\Interfaces\SchoolClassInterface;
use App\Models\AssessmentCriteria;
use App\Repositories\MonthlyCprRepository;
use Carbon\Carbon;

class MonthlyCprController extends Controller
{
    use SchoolSession;

    protected $userRepository;
    protected $schoolClassRepository;
    protected $schoolSessionRepository;

    public function __construct(
        UserRepository $userRepository,
        SchoolClassInterface $schoolClassRepository,
        SchoolSessionInterface $schoolSessionRepository,
    ) {
        $this->userRepository = $userRepository;
        $this->schoolClassRepository = $schoolClassRepository;
        $this->schoolSessionRepository = $schoolSessionRepository;
    }

    // public function create(Request $request)
    // {
    //     $class_id = $request->query('class_id');
    //     $month    = $request->query('month');
    //     $current_school_session_id = $this->getSchoolCurrentSession();
    //     $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
    //     $criteria = AssessmentCriteria::orderBy('display_order')->get();
    //     $cprRepository = new MonthlyCprRepository();
    //     $studentsWithCprs = $cprRepository->getByClassAndMonth($class_id, $month);
    //     $students = $this->userRepository->getAttendanceStudents($current_school_session_id, $request->class_id);
    //     if (!empty($month && !empty($class_id))) {
    //         $daily5Crecords = $cprRepository->getDaily5CByClassAndMonth($class_id, $month);
    //         dd($daily5Crecords);
    //     }
    //     return view('monthlyCpr.create', [
    //         'school_classes' => $school_classes,
    //         'criteria' => $criteria,
    //         'students_with_cprs' => $studentsWithCprs,
    //         'students' => $students,
    //         'class_id' => $class_id,
    //         'month' => $month,
    //     ]);
    // }
    // Put this inside your controller class

    /**
     * Return the most frequent grade from an array of grades.
     * If there's a tie, choose the highest grade by priority A > B > C > D.
     */
    private function majorityGradeFromArray(array $grades): string
    {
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

    public function create(Request $request)
    {
        $class_id = $request->query('class_id');
        $month    = $request->query('month');
        $current_school_session_id = $this->getSchoolCurrentSession();
        $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
        $criteria = AssessmentCriteria::orderBy('display_order')->get();
        $cprRepository = new MonthlyCprRepository();
        $studentWithMonthlyCpr = $cprRepository->getByClassAndMonth($class_id, $month);
        $students = $this->userRepository->getAttendanceStudents($current_school_session_id, $request->class_id);
        $studentAveragesDaily = [];
        $studentAveragesMonthly = [];
        $studentAverages = [];
        if (!empty($month) && !empty($class_id)) {
            $daily5Crecords = $cprRepository->getDaily5CByClassAndMonth($class_id, $month);
            $studentCriterionGradesDaily = [];
            $studentCriterionGradesMonthly = [];
            // Group grades by student & criteria
            if (!empty($studentWithMonthlyCpr)) {
                foreach ($studentWithMonthlyCpr as $studentId => $criteriaList) {
                    foreach ($criteriaList as $c) {
                        $criterionId = $c->criteria_id;
                        $studentCriterionGradesMonthly[$studentId][$criterionId][] = $c->grade;
                    }
                }
            }
            // Group grades by student & criteria from daily records
            if (!empty($daily5Crecords)) {
                foreach ($daily5Crecords as $studentId => $records) {
                    foreach ($records as $rec) {
                        $criterionId = $rec->assessment_criteria_id;
                        $studentCriterionGradesDaily[$studentId][$criterionId][] = $rec->grade;
                    }
                }
            }
            // Compute majority grade for all students/criteria
            if (!empty($studentWithMonthlyCpr)) {
                foreach ($studentCriterionGradesMonthly as $studentId => $byCriteria) {
                    foreach ($byCriteria as $criteriaId => $grades) {
                        $studentAveragesMonthly[$studentId][$criteriaId] = $this->majorityGradeFromArray($grades);
                    }
                }
            }
            if (!empty($studentCriterionGradesDaily)) {
                foreach ($studentCriterionGradesDaily as $studentId => $byCriteria) {
                    foreach ($byCriteria as $criteriaId => $grades) {
                        $studentAveragesDaily[$studentId][$criteriaId] = $this->majorityGradeFromArray($grades);
                    }
                }
            }
        }

        $studentAverages = $studentAveragesMonthly + $studentAveragesDaily;
        return view('monthlyCpr.create', [
            'school_classes' => $school_classes,
            'criteria' => $criteria,
            'students_with_cprs' => $studentWithMonthlyCpr,
            'students' => $students,
            'class_id' => $class_id,
            'month' => $month,
            'student_averages' => $studentAverages,
        ]);
    }

    public function mobileCreate(Request $request)
    {
        $classId  = $request->get('class_id');
        $month    = $request->get('month');
        $studentId = $request->get('student_id'); // optional filter by student
        $currentSessionId = $this->getSchoolCurrentSession();

        $school_classes = $this->schoolClassRepository->getAllBySession($currentSessionId);
        $criteria       = AssessmentCriteria::orderBy('display_order')->get();

        $cprRepository = new MonthlyCprRepository();

        // Get monthly CPR records for given class/month
        $studentsWithCprs = $cprRepository->getByClassAndMonth($classId, $month);

        // Dropdown list for students
        $students_dropdown = $this->userRepository->getStudentsByStudentId($currentSessionId, $classId);

        // Default: no students
        $students = null;
        $studentByStudentId = null;

        if ($request->filled('class_id')) {
            if ($request->filled('student_id')) {
                $students = $this->userRepository->getStudentsByStudentId($currentSessionId, $classId, $studentId);
                $studentByStudentId = $students;
            } else {
                $students = $this->userRepository->getAttendanceStudents($currentSessionId, $classId);
                $studentByStudentId = $students;
            }
        }

        // Calculate majority grades (same as desktop)
        $studentAverages = [];

        if (!empty($month) && !empty($classId)) {
            $daily5Crecords = $cprRepository->getDaily5CByClassAndMonth($classId, $month);
            $studentCriterionGrades = [];
            // Group grades by student & criteria
            if (!empty($studentsWithCprs)) {
                foreach ($studentsWithCprs as $studentId => $criteriaList) {
                    foreach ($criteriaList as $c) {
                        $criterionId = $c->criteria_id;
                        $studentCriterionGrades[$studentId][$criterionId][] = $c->grade;
                    }
                }
            }

            // Group grades by student & criteria from daily records
            if (!empty($daily5Crecords)) {
                foreach ($daily5Crecords as $studentId => $records) {
                    foreach ($records as $rec) {
                        $criterionId = $rec->assessment_criteria_id;
                        $studentCriterionGrades[$studentId][$criterionId][] = $rec->grade;
                    }
                }
            }

            // Compute majority grade for all students/criteria
            foreach ($studentCriterionGrades as $studentId => $byCriteria) {
                foreach ($byCriteria as $criteriaId => $grades) {
                    $studentAverages[$studentId][$criteriaId] = $this->majorityGradeFromArray($grades);
                }
            }
        }

        return view('monthlyCpr.mobile', [
            'school_classes'     => $school_classes,
            'criteria'           => $criteria,
            'students_with_cprs' => $studentsWithCprs,
            'students'           => $students,
            'class_id'           => $classId,
            'month'              => $month,
            'student_averages'   => $studentAverages,
            'students_dropdown'  => $students_dropdown,
            'studentByStudentId' => $studentByStudentId,
        ]);
    }


    public function store(Request $request, MonthlyCprRepository $cprRepo)
    {
        $class_id = $request->input('class_id');
        $notes = $request->input('notes', []);
        $month = $request->input('month'); //06
        if (empty($month)) {
            return back()->withErrors(['month' => 'Month is required']);
        }
        $currentYear = date('Y');
        // Months that should go to next year
        $nextYearMonths = ['01', '02', '03', '04', '05'];
        if (in_array($month, $nextYearMonths)) {
            $year = $currentYear + 1; // next year
        } else {
            $year = $currentYear; // current year
        }
        $formattedMonth = $year . '-' . $month . '-' . '01';
        $rows = [];
        // $assessmentMonth = Carbon::create($year, $formattedMonth, 1)->format('Y-m-d'); // convert YYYY-MM to a DATE
        foreach ($request->student_cpr as $studentId => $criteria) {
            foreach ($criteria as $criteriaId => $grade) {
                if (!empty($grade)) {
                    $rows[] = [
                        'student_id' => $studentId,
                        'class_id' => $class_id,
                        'assessment_month' => $formattedMonth,
                        'criteria_id' => $criteriaId,
                        'grade' => $grade,
                        'notes' => $notes[$studentId][$criteriaId] ?? null,
                    ];
                }
            }
        }

        $cprRepo->create($rows);

        return redirect()->route('monthly-cpr.index')->with('success', 'CPR saved successfully!');
    }

    public function index(Request $request, MonthlyCprRepository $cprRepo)
    {
        $current_school_session_id = $this->getSchoolCurrentSession();
        $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);

        $classId = $request->query('class_id');
        $month   = $request->query('month');
        $search  = $request->query('search');

        $cprs = $cprRepo->getMonthlyCprsByClassAndMonth($classId, $month, $search);

        return view('monthlyCpr.index', [
            'cprs' => $cprs,
            'school_classes' => $school_classes,
            'class_id' => $classId,
            'month' => $month,
            'search' => $search,
        ]);
    }

    public function edit($id, MonthlyCprRepository $cprRepo)
    {
        $cpr = $cprRepo->findById($id);
        $criteria = AssessmentCriteria::orderBy('display_order')->get();

        return view('monthlyCpr.edit', [
            'cpr' => $cpr,
            'criteria' => $criteria,
        ]);
    }

    public function update(Request $request, $id, MonthlyCprRepository $cprRepo)
    {
        $request->validate([
            'grade' => 'required|string|max:2',
            'notes' => 'nullable|string|max:255',
        ]);

        $cprRepo->update($id, [
            'grade' => $request->input('grade'),
            'notes' => $request->input('notes'),
        ]);

        return redirect()->route('monthly-cpr.index')
            ->with('success', 'CPR updated successfully!');
    }

    public function destroy($id, MonthlyCprRepository $cprRepo)
    {
        $cprRepo->delete($id);

        return redirect()->route('monthly-cpr.index')
            ->with('success', 'CPR deleted successfully!');
    }
    function getMarkFromGrade($grade)
    {
        if ($grade = 'A') {
            return 80;
        } elseif ($grade = 'B') {
            return 60;
        } elseif ($grade = 'C') {
            return 40;
        } else {
            return 30;
        }
    }
}
