<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use Illuminate\Support\Facades\Auth;
use Illuminate\Support\Facades\Validator;
use App\Traits\SchoolSession;
use App\Interfaces\SchoolSessionInterface;
use App\Interfaces\SchoolClassInterface;
use App\Models\AssessmentCriteria;
use App\Models\AssignedTeacher;
use App\Models\DailyCpr;
use App\Repositories\UserRepository;
use App\Repositories\DailyCprRepository;
use App\Helper\AcademicPeriodsValidator;

class DailyCprController extends Controller
{
    use SchoolSession;
    protected $dailyCprRepo;
    protected $schoolSessionRepository;
    protected $schoolClassRepository;
    protected $userRepository;
    protected $academicPeriodsValidator;

    public function __construct(
        DailyCprRepository $dailyCprRepo,
        UserRepository $userRepository,
        SchoolSessionInterface $schoolSessionRepository,
        SchoolClassInterface $schoolClassRepository,
        AcademicPeriodsValidator $academicPeriodsValidator
    ) {
        $this->dailyCprRepo = $dailyCprRepo;
        $this->schoolSessionRepository = $schoolSessionRepository;
        $this->schoolClassRepository = $schoolClassRepository;
        $this->userRepository = $userRepository;
        $this->academicPeriodsValidator = $academicPeriodsValidator;
    }

    public function create(Request $request)
    {
        $user = auth()->user();
        $classId = $request->get('class_id');
        $recorded_date = $request->get('recorded_date', now()->toDateString());
        $current_session_id = $this->getSchoolCurrentSession();

        if ($user->role === 'Teacher') {
            $school_classes = $this->schoolClassRepository->getClassesByTeacher($user->id, $current_session_id);
        } else {
            $school_classes = $this->schoolClassRepository->getAllBySession($current_session_id);
        }

        $assessment_criteria = AssessmentCriteria::all();
        $students = $this->userRepository->getAttendanceStudents($current_session_id, $classId);
        $students_with_cprs = $this->dailyCprRepo->getFilteredRecords($classId, $recorded_date, $recorded_date);

        // Bind existing CPR records
        $filtered = [];
        foreach ($students_with_cprs as $cpr) {
            $filtered[$cpr->student_id][$cpr->assessment_criteria_id] = $cpr;
        }

        return view('dailyCpr.create', [
            'school_classes' => $school_classes,
            'assessment_criteria' => $assessment_criteria,
            'students' => $students,
            'class_id' => $classId,
            'recorded_at' => $recorded_date,
            'students_with_cprs' => $filtered,
        ]);
    }

    public function mobileCreate(Request $request)
    {
        $classId = $request->get('class_id');
        $studentId = $request->get('student_id');
        $current_session_id = $this->getSchoolCurrentSession();
        $recorded_date = $request->get('recorded_date', now()->toDateString());
        $current_school_session_id = $this->getSchoolCurrentSession();
        $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
        $students_dropdown = $this->userRepository->getStudentsByStudentId($current_session_id, $classId);
        $assessment_criteria = AssessmentCriteria::all();
        $recorded_date_to = $recorded_date_from = $recorded_date;
        $students_with_cprs = $this->dailyCprRepo->getFilteredRecords($classId, $recorded_date_from, $recorded_date_to);
        $studentByStudentId = $this->userRepository->getStudentsByStudentId($current_session_id, $classId, $studentId);
        // bind inserted data records
        $filtered = [];
        foreach ($students_with_cprs as $cpr) {
            $studentId = $cpr->student_id;
            $typeId = $cpr->assessment_criteria_id;
            $filtered[$studentId][$typeId][] = $cpr;
        }
        $students = null;
        if ($request->filled('class_id')) {
            if ($request->filled('student_id')) {
                $students = $this->userRepository->getStudentsByStudentId($current_school_session_id, $classId, $studentId);
            } else {
                $students = $this->userRepository->getAttendanceStudents($current_school_session_id, $classId);
            }
        }
        $data = [
            'school_classes' => $school_classes,
            'assessment_criteria' => $assessment_criteria,
            'students' => $students,
            'class_id' => $request->class_id,
            'recorded_at' => $recorded_date,
            'students_with_cprs' => $filtered,
            'students_dropdown' => $students_dropdown,
            'studentByStudentId' => $studentByStudentId
        ];
        return view('dailyCpr.mobile', $data);
    }

    public function store(Request $request)
    {
        try {
            $session_id = $this->getSchoolCurrentSession();
            $class_id = $request->input('class_id');
            $recorded_date = $request->input('recorded_date');

            try {
                $recorded_date = \Carbon\Carbon::createFromFormat('d/m/Y', $recorded_date)->format('Y-m-d');
            } catch (\Exception $e) {
                return response()->json(['error' => 'Invalid date format: ' . $recorded_date], 422);
            }
            $notes = $request->input('notes', []);

            //checking the academic period validity based on the session id and recorded_date
            $isValidAcademicPeriod = $this->academicPeriodsValidator
                ->IsVaildStartDateEndDateBySchoolSessionId($session_id, $recorded_date, $recorded_date);

            if (!$isValidAcademicPeriod) {
                return response()->json([
                    'error' => "Daily 5C's date is outside the academic period."
                ], 422);
            }

            $rows = [];
            foreach ($request->student_cpr as $studentId => $criteria) {
                foreach ($criteria as $assessmentId => $grade) {
                    if (!empty($grade)) {
                        $rows[] = [
                            'student_id' => $studentId,
                            'class_id' => $class_id,
                            'assessment_criteria_id' => $assessmentId,
                            'grade' => $grade,
                            'notes' => $notes[$studentId][$assessmentId] ?? null,
                            'recorded_at' => $recorded_date,
                            'coursed_teacher_id' => Auth::user()->id ?? 1,
                            'reviewed_teacher_id' => 0,
                            'status' => 'SUBMITTED',
                        ];
                    }
                }
            }
            $this->dailyCprRepo->create($rows);
            return response()->json(['message' => 'Daily CPR saved successfully!'], 200);
        } catch (\Throwable $e) {
            return response()->json([
                'error' => 'Failed to save Daily CPR: ' . $e->getMessage()
            ], 500);
        }
    }



    public function index(Request $request)
    {
        $user = auth()->user();
        $classId = $request->get('class_id');
        $recorded_date_from = $request->get('recorded_date_from', now()->format('d/m/Y'));
        $recorded_date_to = $request->get('recorded_date_to', now()->format('d/m/Y'));
        try {
            $recorded_date_from = \Carbon\Carbon::createFromFormat('d/m/Y', $recorded_date_from)->format('Y-m-d');
        } catch (\Exception $e) {
            $recorded_date_from = now()->toDateString();
        }

        try {
            $recorded_date_to = \Carbon\Carbon::createFromFormat('d/m/Y', $recorded_date_to)->format('Y-m-d');
        } catch (\Exception $e) {
            $recorded_date_to = now()->toDateString();
        }

        $current_session_id = $this->getSchoolCurrentSession();

        if ($user->role === 'Teacher') {
            $school_classes = $this->schoolClassRepository->getClassesByTeacher($user->id, $current_session_id);
            $records = $this->dailyCprRepo->getFilteredRecords($classId, $recorded_date_from, $recorded_date_to, $user->id);
        } else {
            $school_classes = $this->schoolClassRepository->getAllBySession($current_session_id);
            $records = $this->dailyCprRepo->getFilteredRecords($classId, $recorded_date_from, $recorded_date_to);
        }
        $criteria = AssessmentCriteria::orderBy('display_order')->get();
        $records = $this->dailyCprRepo->getFilteredRecords($classId, $recorded_date_from, $recorded_date_to);
        return view('dailyCpr.index', compact('records', 'school_classes', 'classId', 'recorded_date_from', 'recorded_date_to', 'criteria'));
    }

    public function review(Request $request)
    {
        $loginTeacherId = Auth::user()->id;
        $classIdOwnByTeacher = AssignedTeacher::where('teacher_id', $loginTeacherId)
            ->where('is_main_on_class_subject', 1)
            ->value('class_id');

        $recorded_date_from = $request->get('recorded_date_from', now()->format('d/m/Y'));
        $recorded_date_to = $request->get('recorded_date_to', now()->format('d/m/Y'));
        try {
            $recorded_date_from_db = \Carbon\Carbon::createFromFormat('d/m/Y', $recorded_date_from)->format('Y-m-d');
        } catch (\Exception $e) {
            $recorded_date_from_db = now()->toDateString();
        }
        try {
            $recorded_date_to_db = \Carbon\Carbon::createFromFormat('d/m/Y', $recorded_date_to)->format('Y-m-d');
        } catch (\Exception $e) {
            $recorded_date_to_db = now()->toDateString();
        }
        $current_session_id = $this->getSchoolCurrentSession();
        $school_classes = $this->schoolClassRepository->getAllBySession($current_session_id);

        $records = $this->dailyCprRepo->getFilteredRecords($classIdOwnByTeacher, $recorded_date_from_db, $recorded_date_to_db);

        return view('dailyCpr.review', compact(
            'records',
            'school_classes',
            'recorded_date_from',
            'recorded_date_to'
        ));
    }


    public function confirmAllReview(Request $request)
    {
        $ids = $request->input('ids', []);
        if (empty($ids) || !is_array($ids)) {
            return response()->json(['error' => 'Invalid or empty CPR data.'], 400);
        }
        $loginTeacherId = Auth::user()->id;
        foreach ($ids as $id) {
            $this->dailyCprRepo->reviewByOne($id, $loginTeacherId);
        }
        return response()->json([
            'message' => 'All CPR records confirmed successfully!'
        ]);
    }

    public function confirmReviewByOne($id)
    {
        $loginTeacherId = Auth::user()->id;
        $this->dailyCprRepo->reviewByOne($id, $loginTeacherId);
        return redirect()->route('daily-cpr.review')->with('success', 'Daily CPR confirm reviewed successfully.');
    }

    public function edit($id)
    {
        $dailyCpr = $this->dailyCprRepo->findById($id);
        $assessmentCriteria = AssessmentCriteria::all();
        return view('dailyCpr.edit', compact('dailyCpr', 'assessmentCriteria'));
    }

    public function update(Request $request, $id)
    {
        $validator = Validator::make($request->all(), [
            'grade' => 'required',
            'notes' => 'nullable|string',
            'assessment_criteria_id' => 'nullable',
        ]);

        if ($validator->fails()) {
            return redirect()->back()->withErrors($validator)->withInput();
        }

        try {
            $this->dailyCprRepo->update($id, $request->only(['assessment_criteria_id', 'grade', 'notes']));
            return redirect()->route('daily-cpr.index')->with('success', 'Daily CPR updated successfully.');
        } catch (\Exception $e) {
            return back()->with('error', 'Failed to update CPR: ' . $e->getMessage());
        }
    }

    public function destroy($id)
    {
        try {
            $this->dailyCprRepo->deleteById($id);
            return redirect()->route('daily-cpr.index')->with('success', 'Daily CPR deleted successfully.');
        } catch (\Exception $e) {
            return back()->with('error', 'Failed to delete CPR: ' . $e->getMessage());
        }
    }

    public function updateGrade(Request $request)
    {
        try {
            // Get POST data
            $data = $request->all();
            // Find record and update grade
            $record = DailyCpr::find($request->id);
            $record->grade = $request->grade;
            $record->save();
            return response()->json(['success' => true]);
        } catch (\Exception $e) {
            // Return error for debugging
            return response()->json([
                'success' => false,
                'message' => $e->getMessage()
            ], 500);
        }
    }
    public function print(Request $request)
    {
        $date = $request->date;
        $class_id = $request->class_id;

        $records = DailyCPR::with(['student', 'class'])
            ->whereDate('recorded_at', $date)
            ->where('class_id', $class_id)
            ->orderBy('class_id')
            ->orderBy('student_id')
            ->get();

        $criteria = AssessmentCriteria::orderBy('display_order')->get();

        // Group by class
        $groupedByClass = $records->groupBy('class_id');

        return view('dailyCpr.print', compact(
            'groupedByClass',
            'criteria',
            'date'
        ));
    }
}
