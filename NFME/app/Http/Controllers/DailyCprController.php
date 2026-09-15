<?php

namespace App\Http\Controllers;

use App\Models\PersonalType;
use App\Models\User;
use App\Models\SchoolClass;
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

class DailyCprController extends Controller
{
    use SchoolSession;

    protected $dailyCprRepo;
    protected $schoolSessionRepository;
    protected $schoolClassRepository;
    protected $userRepository;
    // private $loginTeacherId =0;
    public function __construct(
        DailyCprRepository $dailyCprRepo,
        UserRepository $userRepository,
        SchoolSessionInterface $schoolSessionRepository,
        SchoolClassInterface $schoolClassRepository
    ) {
        $this->dailyCprRepo = $dailyCprRepo;
        $this->schoolSessionRepository = $schoolSessionRepository;
        $this->schoolClassRepository = $schoolClassRepository;
        $this->userRepository = $userRepository;
        // $this->$loginTeacherId = Auth::user()->id;
    }

    public function create(Request $request)
    {
        $classId = $request->get('class_id');
        $studentId = $request->get('student_id');
        $recorded_date = $request->get('recorded_date', now()->toDateString());
        $current_school_session_id = $this->getSchoolCurrentSession();
        $school_classes = $this->schoolClassRepository->getAllBySession($current_school_session_id);
        $assessment_criteria = AssessmentCriteria::all();
        $recorded_date_to = $recorded_date_from = $recorded_date;
        $students_with_cprs = $this->dailyCprRepo->getFilteredRecords($classId, $recorded_date_from, $recorded_date_to);
        // bind inserted data records
        $filtered = [];
        foreach ($students_with_cprs as $cpr) {
            $studentId = $cpr->student_id;
            $typeId = $cpr->assessment_criteria_id;
            $filtered[$studentId][$typeId][] = $cpr;
        }
        $students = $this->userRepository->getAttendanceStudents($current_school_session_id, $classId);

        return view('dailyCpr.create', [
            'school_classes' => $school_classes,
            'assessment_criteria' => $assessment_criteria,
            'students' => $students,
            'class_id' => $request->class_id,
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


        return view('dailyCpr.mobile', [
            'school_classes' => $school_classes,
            'assessment_criteria' => $assessment_criteria,
            'students' => $students,
            'class_id' => $request->class_id,
            'recorded_at' => $recorded_date,
            'students_with_cprs' => $filtered,
            'students_dropdown' => $students_dropdown,
            'studentByStudentId' => $studentByStudentId
        ]);
    }


    public function store(Request $request)
    {
        $class_id = $request->input('class_id');
        $recorded_date = $request->input('recorded_date');
        $notes = $request->input('notes', []);

        $rows = [];
        foreach ($request->student_cpr as $studentId => $criteria) {
            foreach ($criteria as $personalTypeId => $grade) {
                if (!empty($grade)) {
                    $rows[] = [
                        'student_id' => $studentId,
                        'class_id' => $class_id,
                        'assessment_criteria_id' => $personalTypeId,
                        'grade' => $grade,
                        'notes' => $notes[$studentId][$personalTypeId] ?? null,
                        'recorded_at' => $recorded_date,
                        'coursed_teacher_id' => Auth::user()->id ?? 1,
                        'reviewed_teacher_id' => 0,
                        'status' => 'SUBMITTED',
                    ];
                }
            }
        }

        // Save using repository
        $this->dailyCprRepo->create($rows);

        return redirect()->route('daily-cpr.index')->with('success', 'Daily CPR saved successfully!');
    }


    public function index(Request $request)
    {
        $loginTeacherId = Auth::user()->id;
        $classId = $request->get('class_id');
        $recorded_date_from = $request->get('recorded_date_from', now()->toDateString());
        $recorded_date_to = $request->get('recorded_date_to', now()->toDateString());
        $current_session_id = $this->getSchoolCurrentSession();
        $school_classes = $this->schoolClassRepository->getAllBySession($current_session_id);
        $records = $this->dailyCprRepo->getFilteredRecords($classId, $recorded_date_from, $recorded_date_to);

        return view('dailyCpr.index', compact('records', 'school_classes', 'classId', 'recorded_date_from', 'recorded_date_to'));
    }
    public function review(Request $request)
    {
        $loginTeacherId = Auth::user()->id;
        $classIdOwnByTeacher = AssignedTeacher::where('teacher_id', $loginTeacherId)->where('is_main_on_class_subject', 1)->value('class_id'); // directly gets the value of class_id;
        $recorded_date_from = $request->get('recorded_date_from');
        $recorded_date_to = $request->get('recorded_date_to');
        $current_session_id = $this->getSchoolCurrentSession();
        $school_classes = $this->schoolClassRepository->getAllBySession($current_session_id);
        $records = $this->dailyCprRepo->getFilteredRecords($classIdOwnByTeacher, $recorded_date_from, $recorded_date_to);
        // $isStillConfirm = $records->where('status', '=', 'SUBMITTED')->isEmpty();
        // dd($isStillConfirm);
        return view('dailyCpr.review', compact('records', 'school_classes', 'recorded_date_from', 'recorded_date_to'));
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
}
